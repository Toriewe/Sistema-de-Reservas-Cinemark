using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebCinemark.Models;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System.Drawing;

namespace WebCinemark.Controllers
{
    public class Tb_ClienteController : Controller
    {
        private readonly CinemarkContext _context;

        public Tb_ClienteController(CinemarkContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            const int porPagina = 10;

            var consulta = ConsultaClientes(buscar);
            var totalRegistros = await consulta.CountAsync();
            var totalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(totalRegistros / (double)porPagina));

            pagina = Math.Clamp(pagina, 1, totalPaginas);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = pagina;
            ViewBag.TotalPaginas = totalPaginas;

            var clientes = await consulta
                .OrderBy(c => c.ApellCliente)
                .ThenBy(c => c.NomCliente)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return View(clientes);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.CodigoUbigeoNavigation)
                .FirstOrDefaultAsync(c => c.CodigoCliente == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        public async Task<IActionResult> Create()
        {
            await CargarUbigeosAsync();
            return View(new Cliente { Estado = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CodigoUbigeo,NomCliente,ApellCliente,Dni,CorreoCliente,TelCliente,FechaNaciCliente,Sexo,Estado")]
            Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.CodigoCliente =
                    (await _context.Clientes.MaxAsync(c => (int?)c.CodigoCliente) ?? 0) + 1;

                _context.Add(cliente);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await CargarUbigeosAsync(cliente.CodigoUbigeo);
            return View(cliente);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            await CargarUbigeosAsync(cliente.CodigoUbigeo);
            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("CodigoCliente,CodigoUbigeo,NomCliente,ApellCliente,Dni,CorreoCliente,TelCliente,FechaNaciCliente,Sexo,Estado")]
            Cliente cliente)
        {
            if (id != cliente.CodigoCliente)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.CodigoCliente))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await CargarUbigeosAsync(cliente.CodigoUbigeo);
            return View(cliente);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.CodigoUbigeoNavigation)
                .FirstOrDefaultAsync(c => c.CodigoCliente == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            bool tieneReservas = await _context.Entry(cliente)
                .Collection(c => c.Reservas)
                .Query()
                .AnyAsync();

            if (tieneReservas)
            {
                TempData["Advertencia"] =
                    "No se puede eliminar el cliente porque tiene reservas vinculadas.";

                return RedirectToAction(nameof(Index));
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(string? buscar)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Marcos");

            var clientes = await ConsultaClientes(buscar)
                .OrderBy(c => c.ApellCliente)
                .ThenBy(c => c.NomCliente)
                .ToListAsync();

            using var paquete = new ExcelPackage();
            var hoja = paquete.Workbook.Worksheets.Add("Clientes");

            hoja.View.ShowGridLines = false;

            hoja.Cells["A1:I1"].Merge = true;
            hoja.Cells["A1"].Value = "CINEMARK | REPORTE DE CLIENTES";
            hoja.Cells["A1:I1"].Style.Font.Bold = true;
            hoja.Cells["A1:I1"].Style.Font.Size = 16;
            hoja.Cells["A1:I1"].Style.Font.Color.SetColor(Color.White);
            hoja.Cells["A1:I1"].Style.Fill.PatternType =
                OfficeOpenXml.Style.ExcelFillStyle.Solid;
            hoja.Cells["A1:I1"].Style.Fill.BackgroundColor.SetColor(
                Color.FromArgb(35, 35, 35));
            hoja.Row(1).Height = 30;

            hoja.Cells["A2:I2"].Merge = true;
            hoja.Cells["A2"].Value =
                $"Fecha de exportación: {DateTime.Now:dd/MM/yyyy HH:mm} | Registros: {clientes.Count}";
            hoja.Cells["A2:I2"].Style.Font.Italic = true;
            hoja.Cells["A2:I2"].Style.Font.Color.SetColor(Color.DimGray);

            string[] encabezados =
            {
        "Nombre", "Apellido", "DNI", "Correo", "Teléfono",
        "Nacimiento", "Sexo", "Estado", "Ubigeo"
    };

            for (int columna = 0; columna < encabezados.Length; columna++)
                hoja.Cells[4, columna + 1].Value = encabezados[columna];

            int fila = 5;

            foreach (var cliente in clientes)
            {
                hoja.Cells[fila, 1].Value = cliente.NomCliente;
                hoja.Cells[fila, 2].Value = cliente.ApellCliente;
                hoja.Cells[fila, 3].Value = cliente.Dni;
                hoja.Cells[fila, 4].Value = cliente.CorreoCliente;
                hoja.Cells[fila, 5].Value = cliente.TelCliente;
                hoja.Cells[fila, 6].Value = cliente.FechaNaciCliente;
                hoja.Cells[fila, 7].Value = cliente.Sexo switch
                {
                    "F" => "Femenino",
                    "M" => "Masculino",
                    "O" => "Otro",
                    _ => ""
                };
                hoja.Cells[fila, 8].Value = cliente.Estado ? "Activo" : "Inactivo";
                hoja.Cells[fila, 9].Value =
                    cliente.CodigoUbigeoNavigation == null
                        ? ""
                        : $"{cliente.CodigoUbigeoNavigation.Distrito} - " +
                          $"{cliente.CodigoUbigeoNavigation.Provincia} - " +
                          $"{cliente.CodigoUbigeoNavigation.Departamento}";

                fila++;
            }

            if (clientes.Count > 0)
            {
                var rango = hoja.Cells[4, 1, fila - 1, encabezados.Length];
                var tabla = hoja.Tables.Add(rango, "TablaClientes");
                tabla.TableStyle = TableStyles.Medium2;
            }
            else
            {
                hoja.Cells["A4:I4"].AutoFilter = true;
            }

            hoja.View.FreezePanes(5, 1);

            hoja.Column(1).Width = 20;
            hoja.Column(2).Width = 24;
            hoja.Column(3).Width = 14;
            hoja.Column(4).Width = 34;
            hoja.Column(5).Width = 16;
            hoja.Column(6).Width = 16;
            hoja.Column(7).Width = 17;
            hoja.Column(8).Width = 14;
            hoja.Column(9).Width = 42;

            hoja.Column(6).Style.Numberformat.Format = "dd/mm/yyyy";
            hoja.Cells[1, 1, Math.Max(fila - 1, 4), encabezados.Length]
                .Style.VerticalAlignment =
                OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            hoja.PrinterSettings.Orientation = OfficeOpenXml.eOrientation.Landscape;
            hoja.PrinterSettings.FitToPage = true;
            hoja.PrinterSettings.FitToWidth = 1;

            var archivo = paquete.GetAsByteArray();

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Clientes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        private IQueryable<Cliente> ConsultaClientes(string? buscar)
        {
            var consulta = _context.Clientes
                .AsNoTracking()
                .Include(c => c.CodigoUbigeoNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();

                consulta = consulta.Where(c =>
                    c.NomCliente.Contains(texto) ||
                    c.ApellCliente.Contains(texto) ||
                    (c.Dni != null && c.Dni.Contains(texto)) ||
                    (c.CorreoCliente != null && c.CorreoCliente.Contains(texto)) ||
                    (c.TelCliente != null && c.TelCliente.Contains(texto)) ||
                    (c.CodigoUbigeoNavigation != null &&
                        (c.CodigoUbigeoNavigation.Distrito.Contains(texto) ||
                         c.CodigoUbigeoNavigation.Provincia.Contains(texto) ||
                         c.CodigoUbigeoNavigation.Departamento.Contains(texto))));
            }

            return consulta;
        }

        private static string CeldaCsv(string? valor)
        {
            valor ??= "";

            if (valor.StartsWith('=') || valor.StartsWith('+') ||
                valor.StartsWith('-') || valor.StartsWith('@'))
            {
                valor = "'" + valor;
            }

            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(c => c.CodigoCliente == id);
        }

        private async Task CargarUbigeosAsync(string? codigoSeleccionado = null)
        {
            var ubigeos = await _context.Ubigeos
                .OrderBy(u => u.Departamento)
                .ThenBy(u => u.Provincia)
                .ThenBy(u => u.Distrito)
                .ToListAsync();

            ViewData["CodigoUbigeo"] = new SelectList(
                ubigeos.Select(u => new
                {
                    u.CodigoUbigeo,
                    Descripcion =
                        $"{u.Distrito} - {u.Provincia} - {u.Departamento}"
                }),
                "CodigoUbigeo",
                "Descripcion",
                codigoSeleccionado);
        }
    }
}