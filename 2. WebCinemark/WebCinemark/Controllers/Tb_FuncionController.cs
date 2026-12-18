using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System.Drawing;
using WebCinemark.Models;

namespace WebCinemark.Controllers
{
    public class Tb_FuncionController : Controller
    {
        private readonly CinemarkContext _context;

        public Tb_FuncionController(CinemarkContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            const int porPagina = 10;

            var consulta = ConsultaFunciones(buscar);
            var totalRegistros = await consulta.CountAsync();
            var totalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(totalRegistros / (double)porPagina));

            pagina = Math.Clamp(pagina, 1, totalPaginas);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = pagina;
            ViewBag.TotalPaginas = totalPaginas;

            var funciones = await consulta
                .OrderBy(f => f.FechaFuncion)
                .ThenBy(f => f.HoraInicio)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return View(funciones);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var funcion = await _context.Funcions
                .Include(f => f.CodigoPeliculaNavigation)
                .Include(f => f.CodigoTipoProyeccionNavigation)
                .Include(f => f.Sala)
                    .ThenInclude(s => s.CodigoSedeNavigation)
                .FirstOrDefaultAsync(f => f.CodigoFuncion == id);

            if (funcion == null)
                return NotFound();

            return View(funcion);
        }

        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();
            return View(new Funcion { Estado = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CodigoTipoProyeccion,CodigoSede,CodigoSala,CodigoPelicula,FechaFuncion,HoraInicio,HoraFin,Estado")]
            Funcion funcion)
        {
            bool salaPerteneceASede = await _context.Salas.AnyAsync(s =>
                s.CodigoSede == funcion.CodigoSede &&
                s.CodigoSala == funcion.CodigoSala);

            if (!salaPerteneceASede)
            {
                ModelState.AddModelError(
                    nameof(funcion.CodigoSala),
                    "La sala seleccionada no pertenece a la sede elegida.");
            }

            if (funcion.HoraFin <= funcion.HoraInicio)
            {
                ModelState.AddModelError(
                    nameof(funcion.HoraFin),
                    "La hora de fin debe ser posterior a la hora de inicio.");
            }

            if (salaPerteneceASede &&
                funcion.HoraFin > funcion.HoraInicio &&
                await ExisteCruceHorarioAsync(funcion))
            {
                ModelState.AddModelError(
                    nameof(funcion.HoraInicio),
                    "Ya existe una función en esa fecha, sede y sala que se cruza con ese horario.");
            }

            if (ModelState.IsValid)
            {
                funcion.CodigoFuncion =
                    (await _context.Funcions.MaxAsync(f => (int?)f.CodigoFuncion) ?? 0) + 1;

                _context.Funcions.Add(funcion);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await CargarListasAsync(
                funcion.CodigoPelicula,
                funcion.CodigoTipoProyeccion,
                funcion.CodigoSede,
                funcion.CodigoSala);

            return View(funcion);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var funcion = await _context.Funcions.FindAsync(id);

            if (funcion == null)
                return NotFound();

            await CargarListasAsync(
                funcion.CodigoPelicula,
                funcion.CodigoTipoProyeccion,
                funcion.CodigoSede,
                funcion.CodigoSala);

            return View(funcion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("CodigoFuncion,CodigoTipoProyeccion,CodigoSede,CodigoSala,CodigoPelicula,FechaFuncion,HoraInicio,HoraFin,Estado")]
            Funcion funcion)
        {
            if (id != funcion.CodigoFuncion)
                return NotFound();

            bool salaPerteneceASede = await _context.Salas.AnyAsync(s =>
                s.CodigoSede == funcion.CodigoSede &&
                s.CodigoSala == funcion.CodigoSala);

            if (!salaPerteneceASede)
            {
                ModelState.AddModelError(
                    nameof(funcion.CodigoSala),
                    "La sala seleccionada no pertenece a la sede elegida.");
            }

            if (funcion.HoraFin <= funcion.HoraInicio)
            {
                ModelState.AddModelError(
                    nameof(funcion.HoraFin),
                    "La hora de fin debe ser posterior a la hora de inicio.");
            }

            if (salaPerteneceASede &&
                funcion.HoraFin > funcion.HoraInicio &&
                await ExisteCruceHorarioAsync(funcion, funcion.CodigoFuncion))
            {
                ModelState.AddModelError(
                    nameof(funcion.HoraInicio),
                    "Ya existe otra función en esa fecha, sede y sala que se cruza con ese horario.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(funcion);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionExists(funcion.CodigoFuncion))
                        return NotFound();

                    throw;
                }
            }

            await CargarListasAsync(
                funcion.CodigoPelicula,
                funcion.CodigoTipoProyeccion,
                funcion.CodigoSede,
                funcion.CodigoSala);

            return View(funcion);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(string? buscar)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Marcos");

            var funciones = await ConsultaFunciones(buscar)
                .OrderBy(f => f.FechaFuncion)
                .ThenBy(f => f.HoraInicio)
                .ToListAsync();

            using var paquete = new ExcelPackage();
            var hoja = paquete.Workbook.Worksheets.Add("Funciones");

            hoja.View.ShowGridLines = false;

            hoja.Cells["A1:H1"].Merge = true;
            hoja.Cells["A1"].Value = "CINEMARK | REPORTE DE FUNCIONES";
            hoja.Cells["A1:H1"].Style.Font.Bold = true;
            hoja.Cells["A1:H1"].Style.Font.Size = 16;
            hoja.Cells["A1:H1"].Style.Font.Color.SetColor(Color.White);
            hoja.Cells["A1:H1"].Style.Fill.PatternType =
                OfficeOpenXml.Style.ExcelFillStyle.Solid;
            hoja.Cells["A1:H1"].Style.Fill.BackgroundColor.SetColor(
                Color.FromArgb(35, 35, 35));
            hoja.Row(1).Height = 30;

            hoja.Cells["A2:H2"].Merge = true;
            hoja.Cells["A2"].Value =
                $"Fecha de exportación: {DateTime.Now:dd/MM/yyyy HH:mm} | Registros: {funciones.Count}";
            hoja.Cells["A2:H2"].Style.Font.Italic = true;
            hoja.Cells["A2:H2"].Style.Font.Color.SetColor(Color.DimGray);

            string[] encabezados =
            {
                "Película", "Proyección", "Sede", "Sala",
                "Fecha", "Hora de inicio", "Hora de fin", "Estado"
            };

            for (int columna = 0; columna < encabezados.Length; columna++)
                hoja.Cells[4, columna + 1].Value = encabezados[columna];

            int fila = 5;

            foreach (var funcion in funciones)
            {
                hoja.Cells[fila, 1].Value =
                    funcion.CodigoPeliculaNavigation?.NomPelicula;
                hoja.Cells[fila, 2].Value =
                    funcion.CodigoTipoProyeccionNavigation?.NombreTipo;
                hoja.Cells[fila, 3].Value =
                    funcion.Sala?.CodigoSedeNavigation?.NomSede;
                hoja.Cells[fila, 4].Value =
                    Convert.ToString(funcion.CodigoSala);
                hoja.Cells[fila, 5].Value =
                    FormatearFecha(funcion.FechaFuncion);
                hoja.Cells[fila, 6].Value =
                    FormatearHora(funcion.HoraInicio);
                hoja.Cells[fila, 7].Value =
                    FormatearHora(funcion.HoraFin);
                hoja.Cells[fila, 8].Value =
                    funcion.Estado ? "Activa" : "Inactiva";

                fila++;
            }

            if (funciones.Count > 0)
            {
                var rango = hoja.Cells[4, 1, fila - 1, encabezados.Length];
                var tabla = hoja.Tables.Add(rango, "TablaFunciones");
                tabla.TableStyle = TableStyles.Medium2;
            }
            else
            {
                hoja.Cells["A4:H4"].AutoFilter = true;
            }

            hoja.View.FreezePanes(5, 1);

            hoja.Column(1).Width = 36;
            hoja.Column(2).Width = 20;
            hoja.Column(3).Width = 30;
            hoja.Column(4).Width = 14;
            hoja.Column(5).Width = 16;
            hoja.Column(6).Width = 18;
            hoja.Column(7).Width = 18;
            hoja.Column(8).Width = 14;

            hoja.PrinterSettings.Orientation =
                OfficeOpenXml.eOrientation.Landscape;
            hoja.PrinterSettings.FitToPage = true;
            hoja.PrinterSettings.FitToWidth = 1;

            var archivo = paquete.GetAsByteArray();

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Funciones_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        private IQueryable<Funcion> ConsultaFunciones(string? buscar)
        {
            var consulta = _context.Funcions
                .AsNoTracking()
                .Include(f => f.CodigoPeliculaNavigation)
                .Include(f => f.CodigoTipoProyeccionNavigation)
                .Include(f => f.Sala)
                    .ThenInclude(s => s.CodigoSedeNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();

                consulta = consulta.Where(f =>
                    (f.CodigoPeliculaNavigation != null &&
                     f.CodigoPeliculaNavigation.NomPelicula.Contains(texto)) ||
                    (f.CodigoTipoProyeccionNavigation != null &&
                     f.CodigoTipoProyeccionNavigation.NombreTipo.Contains(texto)) ||
                    (f.Sala != null &&
                     f.Sala.CodigoSedeNavigation != null &&
                     f.Sala.CodigoSedeNavigation.NomSede.Contains(texto)));
            }

            return consulta;
        }

        private static string FormatearFecha(object? fecha)
        {
            return fecha switch
            {
                DateOnly valor => valor.ToString("dd/MM/yyyy"),
                DateTime valor => valor.ToString("dd/MM/yyyy"),
                _ => Convert.ToString(fecha) ?? ""
            };
        }

        private static string FormatearHora(object? hora)
        {
            return hora switch
            {
                TimeOnly valor => valor.ToString("HH:mm"),
                TimeSpan valor => valor.ToString(@"hh\:mm"),
                DateTime valor => valor.ToString("HH:mm"),
                _ => Convert.ToString(hora) ?? ""
            };
        }

        private async Task<bool> ExisteCruceHorarioAsync(
            Funcion funcion,
            int? codigoFuncionExcluir = null)
        {
            var consulta = _context.Funcions.Where(f =>
                f.FechaFuncion == funcion.FechaFuncion &&
                f.CodigoSede == funcion.CodigoSede &&
                f.CodigoSala == funcion.CodigoSala &&
                f.HoraInicio < funcion.HoraFin &&
                f.HoraFin > funcion.HoraInicio);

            if (codigoFuncionExcluir.HasValue)
            {
                consulta = consulta.Where(f =>
                    f.CodigoFuncion != codigoFuncionExcluir.Value);
            }

            return await consulta.AnyAsync();
        }

        private async Task CargarListasAsync(
            int? peliculaSeleccionada = null,
            string? proyeccionSeleccionada = null,
            int? sedeSeleccionada = null,
            int? salaSeleccionada = null)
        {
            var peliculas = await _context.Peliculas
                .OrderBy(p => p.NomPelicula)
                .ToListAsync();

            ViewData["CodigoPelicula"] = new SelectList(
                peliculas.Select(p => new
                {
                    p.CodigoPelicula,
                    Descripcion = p.NomPelicula
                }),
                "CodigoPelicula",
                "Descripcion",
                peliculaSeleccionada);

            var proyecciones = await _context.TipoProyeccions
                .OrderBy(p => p.NombreTipo)
                .ToListAsync();

            ViewData["CodigoTipoProyeccion"] = new SelectList(
                proyecciones,
                nameof(TipoProyeccion.CodigoTipoProyeccion),
                nameof(TipoProyeccion.NombreTipo),
                proyeccionSeleccionada);

            var sedes = await _context.Sedes
                .OrderBy(s => s.NomSede)
                .ToListAsync();

            ViewData["CodigoSede"] = new SelectList(
                sedes,
                nameof(Sede.CodigoSede),
                nameof(Sede.NomSede),
                sedeSeleccionada);

            ViewData["Salas"] = await _context.Salas
                .OrderBy(s => s.CodigoSede)
                .ThenBy(s => s.CodigoSala)
                .ToListAsync();
        }

        private bool FuncionExists(int id)
        {
            return _context.Funcions.Any(f => f.CodigoFuncion == id);
        }
    }
}