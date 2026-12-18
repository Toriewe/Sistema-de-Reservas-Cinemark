using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System.Drawing;
using WebCinemark.Models;

namespace WebCinemark.Controllers
{
    public class Tb_PeliculaController : Controller
    {
        private readonly CinemarkContext _context;

        public Tb_PeliculaController(CinemarkContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            const int porPagina = 10;

            var consulta = ConsultaPeliculas(buscar);
            var totalRegistros = await consulta.CountAsync();
            var totalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(totalRegistros / (double)porPagina));

            pagina = Math.Clamp(pagina, 1, totalPaginas);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = pagina;
            ViewBag.TotalPaginas = totalPaginas;

            var peliculas = await consulta
                .OrderBy(p => p.NomPelicula)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return View(peliculas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var pelicula = await _context.Peliculas
                .Include(p => p.CodigoGeneroNavigation)
                .FirstOrDefaultAsync(p => p.CodigoPelicula == id);

            if (pelicula == null)
                return NotFound();

            return View(pelicula);
        }

        public async Task<IActionResult> Create()
        {
            await CargarGenerosAsync();
            return View(new Pelicula { Estado = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CodigoGenero,NomPelicula,Clasificacion,FechaEstreno,Resumen,DuracionPeliMin,Estado")]
            Pelicula pelicula)
        {
            if (ModelState.IsValid)
            {
                pelicula.CodigoPelicula =
                    (await _context.Peliculas.MaxAsync(p => (int?)p.CodigoPelicula) ?? 0) + 1;

                _context.Peliculas.Add(pelicula);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await CargarGenerosAsync(pelicula.CodigoGenero);
            return View(pelicula);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var pelicula = await _context.Peliculas.FindAsync(id);

            if (pelicula == null)
                return NotFound();

            await CargarGenerosAsync(pelicula.CodigoGenero);
            return View(pelicula);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("CodigoPelicula,CodigoGenero,NomPelicula,Clasificacion,FechaEstreno,Resumen,DuracionPeliMin,Estado")]
            Pelicula pelicula)
        {
            if (id != pelicula.CodigoPelicula)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pelicula);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PeliculaExists(pelicula.CodigoPelicula))
                        return NotFound();

                    throw;
                }
            }

            await CargarGenerosAsync(pelicula.CodigoGenero);
            return View(pelicula);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(string? buscar)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Marcos");

            var peliculas = await ConsultaPeliculas(buscar)
                .OrderBy(p => p.NomPelicula)
                .ToListAsync();

            using var paquete = new ExcelPackage();
            var hoja = paquete.Workbook.Worksheets.Add("Películas");

            hoja.View.ShowGridLines = false;

            hoja.Cells["A1:G1"].Merge = true;
            hoja.Cells["A1"].Value = "CINEMARK | REPORTE DE PELÍCULAS";
            hoja.Cells["A1:G1"].Style.Font.Bold = true;
            hoja.Cells["A1:G1"].Style.Font.Size = 16;
            hoja.Cells["A1:G1"].Style.Font.Color.SetColor(Color.White);
            hoja.Cells["A1:G1"].Style.Fill.PatternType =
                OfficeOpenXml.Style.ExcelFillStyle.Solid;
            hoja.Cells["A1:G1"].Style.Fill.BackgroundColor.SetColor(
                Color.FromArgb(35, 35, 35));
            hoja.Row(1).Height = 30;

            hoja.Cells["A2:G2"].Merge = true;
            hoja.Cells["A2"].Value =
                $"Fecha de exportación: {DateTime.Now:dd/MM/yyyy HH:mm} | Registros: {peliculas.Count}";
            hoja.Cells["A2:G2"].Style.Font.Italic = true;
            hoja.Cells["A2:G2"].Style.Font.Color.SetColor(Color.DimGray);

            string[] encabezados =
            {
                "Película", "Género", "Clasificación", "Fecha de estreno",
                "Duración (min)", "Resumen", "Estado"
            };

            for (int columna = 0; columna < encabezados.Length; columna++)
                hoja.Cells[4, columna + 1].Value = encabezados[columna];

            int fila = 5;

            foreach (var pelicula in peliculas)
            {
                hoja.Cells[fila, 1].Value = pelicula.NomPelicula;
                hoja.Cells[fila, 2].Value =
                    pelicula.CodigoGeneroNavigation?.TipoGenero;
                hoja.Cells[fila, 3].Value = pelicula.Clasificacion;
                hoja.Cells[fila, 4].Value =
                    pelicula.FechaEstreno?.ToString("dd/MM/yyyy");
                hoja.Cells[fila, 5].Value =
                    Convert.ToString(pelicula.DuracionPeliMin);
                hoja.Cells[fila, 6].Value = pelicula.Resumen;
                hoja.Cells[fila, 7].Value =
                    pelicula.Estado ? "Activa" : "Inactiva";

                fila++;
            }

            if (peliculas.Count > 0)
            {
                var rango = hoja.Cells[4, 1, fila - 1, encabezados.Length];
                var tabla = hoja.Tables.Add(rango, "TablaPeliculas");
                tabla.TableStyle = TableStyles.Medium2;
            }
            else
            {
                hoja.Cells["A4:G4"].AutoFilter = true;
            }

            hoja.View.FreezePanes(5, 1);

            hoja.Column(1).Width = 36;
            hoja.Column(2).Width = 22;
            hoja.Column(3).Width = 22;
            hoja.Column(4).Width = 19;
            hoja.Column(5).Width = 17;
            hoja.Column(6).Width = 60;
            hoja.Column(7).Width = 15;

            hoja.Column(4).Style.HorizontalAlignment =
                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            hoja.Column(5).Style.HorizontalAlignment =
                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            hoja.Column(7).Style.HorizontalAlignment =
                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            hoja.Column(6).Style.WrapText = true;

            hoja.PrinterSettings.Orientation =
                OfficeOpenXml.eOrientation.Landscape;
            hoja.PrinterSettings.FitToPage = true;
            hoja.PrinterSettings.FitToWidth = 1;

            var archivo = paquete.GetAsByteArray();

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Peliculas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        private IQueryable<Pelicula> ConsultaPeliculas(string? buscar)
        {
            var consulta = _context.Peliculas
                .AsNoTracking()
                .Include(p => p.CodigoGeneroNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                bool esCodigoClasificacion =
                    byte.TryParse(texto, out byte codigoClasificacion);

                consulta = consulta.Where(p =>
                    p.NomPelicula.Contains(texto) ||
                    (p.Resumen != null && p.Resumen.Contains(texto)) ||
                    (esCodigoClasificacion &&
                     p.Clasificacion == codigoClasificacion) ||
                    (p.CodigoGeneroNavigation != null &&
                     p.CodigoGeneroNavigation.TipoGenero.Contains(texto)));
            }

            return consulta;
        }

        private async Task CargarGenerosAsync(int? codigoSeleccionado = null)
        {
            var generos = await _context.Generos
                .OrderBy(g => g.TipoGenero)
                .ToListAsync();

            ViewData["CodigoGenero"] = new SelectList(
                generos,
                nameof(Genero.CodigoGenero),
                nameof(Genero.TipoGenero),
                codigoSeleccionado);
        }

        private bool PeliculaExists(int id)
        {
            return _context.Peliculas.Any(p => p.CodigoPelicula == id);
        }
    }
}