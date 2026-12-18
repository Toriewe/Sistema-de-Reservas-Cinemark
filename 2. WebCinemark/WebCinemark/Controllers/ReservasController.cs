using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebCinemark.Models;
using WebCinemark.ViewModels;

namespace WebCinemark.Controllers
{
    public class ReservasController : Controller
    {
        private readonly CinemarkContext _context;

        public ReservasController(CinemarkContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Pagar(int codigoReserva)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.CodigoReserva == codigoReserva);

            if (reserva == null)
                return NotFound();

            var pago = await _context.Pagos
                .Where(p => p.CodigoReserva == codigoReserva)
                .Select(p => new { p.CodigoMedioPago, p.EstadoPago })
                .FirstOrDefaultAsync();

            if (pago == null)
                return NotFound("No se encontró el pago de esta reserva.");

            ViewBag.MedioPago = await _context.MedioPagos
                .Where(m => m.CodigoMedioPago == pago.CodigoMedioPago)
                .Select(m => m.NombrePago)
                .FirstOrDefaultAsync();

            ViewBag.PagoPendiente =
                reserva.EstadoReserva == 2 && pago.EstadoPago == 1;

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarPago(int codigoReserva)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var reserva = await _context.Reservas
                    .FirstOrDefaultAsync(r => r.CodigoReserva == codigoReserva);

                var pago = await _context.Pagos
                    .FirstOrDefaultAsync(p => p.CodigoReserva == codigoReserva);

                if (reserva == null || pago == null)
                {
                    await transaccion.RollbackAsync();
                    return NotFound();
                }

                if (reserva.EstadoReserva != 2 || pago.EstadoPago != 1)
                {
                    await transaccion.RollbackAsync();

                    TempData["Mensaje"] =
                        "La reserva ya no está pendiente de pago.";

                    return RedirectToAction(nameof(Pagar), new { codigoReserva });
                }

                pago.MontoPagado = reserva.MontoTotal;
                pago.FechaPago = DateTime.Now;
                pago.EstadoPago = 2;       // Pagado
                reserva.EstadoReserva = 1; // Confirmada

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Mensaje"] =
                    $"Pago confirmado. La reserva {codigoReserva} está confirmada.";

                return RedirectToAction(nameof(Pagar), new { codigoReserva });
            }
            catch
            {
                await transaccion.RollbackAsync();

                TempData["Mensaje"] =
                    "No se pudo confirmar el pago. Inténtalo nuevamente.";

                return RedirectToAction(nameof(Pagar), new { codigoReserva });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? funcionId)
        {
            var modelo = new CrearReservaViewModel
            {
                CodigoFuncion = funcionId
            };

            await CargarCatalogosAsync(modelo);

            if (funcionId.HasValue)
            {
                await CargarAsientosDisponiblesAsync(modelo, funcionId.Value);
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearReservaViewModel modelo)
        {
            if (modelo.CodigosAsiento == null || modelo.CodigosAsiento.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(modelo.CodigosAsiento),
                    "Selecciona al menos un asiento.");
            }

            if (modelo.CodigosAsiento != null &&
                modelo.CodigosAsiento.Distinct().Count() != modelo.CodigosAsiento.Count)
            {
                ModelState.AddModelError(
                    nameof(modelo.CodigosAsiento),
                    "No selecciones el mismo asiento más de una vez.");
            }

            if (!ModelState.IsValid)
            {
                await CargarCatalogosAsync(modelo);

                if (modelo.CodigoFuncion.HasValue)
                {
                    await CargarAsientosDisponiblesAsync(
                        modelo,
                        modelo.CodigoFuncion.Value);
                }

                return View(modelo);
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                int codigoCliente = modelo.CodigoCliente!.Value;
                int codigoFuncion = modelo.CodigoFuncion!.Value;
                string codigoCanal = modelo.CodigoCanalVenta!;
                string codigoMedioPago = modelo.CodigoMedioPago!;
                byte codigoTipoReserva = modelo.CodigoTipoReserva!.Value;

                bool clienteValido = await _context.Clientes.AnyAsync(c =>
                    c.CodigoCliente == codigoCliente && c.Estado);

                bool funcionValida = await _context.Funcions.AnyAsync(f =>
                    f.CodigoFuncion == codigoFuncion && f.Estado);

                bool canalValido = await _context.CanalVenta.AnyAsync(c =>
                    c.CodigoCanalVenta == codigoCanal && c.Estado);

                bool medioPagoValido = await _context.MedioPagos.AnyAsync(m =>
                    m.CodigoMedioPago == codigoMedioPago && m.Estado);

                bool tipoReservaValido = await _context.TipoReservas.AnyAsync(t =>
                    t.CodigoTipoReserva == codigoTipoReserva && t.Estado);

                if (!clienteValido || !funcionValida ||
                    !canalValido || !medioPagoValido || !tipoReservaValido)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "Uno de los datos seleccionados ya no está disponible.");

                    await CargarCatalogosAsync(modelo);

                    if (modelo.CodigoFuncion.HasValue)
                    {
                        await CargarAsientosDisponiblesAsync(modelo, codigoFuncion);
                    }

                    return View(modelo);
                }

                var funcion = await _context.Funcions
                    .FirstAsync(f => f.CodigoFuncion == codigoFuncion);

                var tarifa = await _context.Tarifas.FirstOrDefaultAsync(t =>
                    t.CodigoTipoReserva == codigoTipoReserva &&
                    t.CodigoTipoProyeccion == funcion.CodigoTipoProyeccion &&
                    t.Estado);

                if (tarifa == null)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "No hay una tarifa activa para ese tipo de reserva y proyección.");

                    await CargarCatalogosAsync(modelo);
                    await CargarAsientosDisponiblesAsync(modelo, codigoFuncion);

                    return View(modelo);
                }

                var codigosSeleccionados = modelo.CodigosAsiento
                    .Distinct()
                    .ToList();

                var asientosValidos = await _context.Asientos
                    .Where(a =>
                        codigosSeleccionados.Contains(a.CodigoAsiento) &&
                        a.CodigoSede == funcion.CodigoSede &&
                        a.CodigoSala == funcion.CodigoSala &&
                        a.Estado)
                    .ToListAsync();

                if (asientosValidos.Count != codigosSeleccionados.Count)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        nameof(modelo.CodigosAsiento),
                        "Uno o más asientos no pertenecen a la sala de esta función o no están activos.");

                    await CargarCatalogosAsync(modelo);
                    await CargarAsientosDisponiblesAsync(modelo, codigoFuncion);

                    return View(modelo);
                }

                var asientosOcupados = await _context.DetalleReservas
                    .Where(d =>
                        codigosSeleccionados.Contains(d.CodigoAsiento) &&
                        d.CodigoReservaNavigation.CodigoFuncion == codigoFuncion &&
                        d.CodigoReservaNavigation.EstadoReserva != 0)
                    .Select(d => d.CodigoAsiento)
                    .Distinct()
                    .ToListAsync();

                if (asientosOcupados.Count > 0)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        nameof(modelo.CodigosAsiento),
                        "Al menos uno de los asientos ya fue reservado. Actualiza la página e inténtalo de nuevo.");

                    await CargarCatalogosAsync(modelo);
                    await CargarAsientosDisponiblesAsync(modelo, codigoFuncion);

                    return View(modelo);
                }

                int nuevoCodigo = (await _context.Reservas
                    .MaxAsync(r => (int?)r.CodigoReserva) ?? 0) + 1;

                decimal montoTotal = tarifa.Precio * codigosSeleccionados.Count;

                var reserva = new Reserva
                {
                    CodigoReserva = nuevoCodigo,
                    CodigoCanalVenta = codigoCanal,
                    CodigoCliente = codigoCliente,
                    CodigoFuncion = codigoFuncion,
                    FechaReserva = DateTime.Now,
                    EstadoReserva = 2, // Pendiente
                    MontoTotal = montoTotal
                };

                _context.Reservas.Add(reserva);

                foreach (int codigoAsiento in codigosSeleccionados)
                {
                    _context.DetalleReservas.Add(new DetalleReserva
                    {
                        CodigoReserva = nuevoCodigo,
                        CodigoAsiento = codigoAsiento,
                        CodigoTipoReserva = codigoTipoReserva,
                        PrecioAsiento = tarifa.Precio
                    });
                }

                _context.Pagos.Add(new Pago
                {
                    CodigoReserva = nuevoCodigo,
                    CodigoMedioPago = codigoMedioPago,
                    FechaPago = DateTime.Now,
                    MontoPagado = 0,
                    EstadoPago = 1 // Pendiente
                });

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Mensaje"] =
    $"Reserva {nuevoCodigo} creada. Confirma el pago para finalizarla.";

                return RedirectToAction(nameof(Pagar), new { codigoReserva = nuevoCodigo });
            }
            catch
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "No se pudo registrar la reserva. No se guardaron los datos; revisa la selección e inténtalo de nuevo.");

                await CargarCatalogosAsync(modelo);

                if (modelo.CodigoFuncion.HasValue)
                {
                    await CargarAsientosDisponiblesAsync(
                        modelo,
                        modelo.CodigoFuncion.Value);
                }

                return View(modelo);
            }
        }

        private async Task CargarCatalogosAsync(CrearReservaViewModel modelo)
        {
            modelo.Clientes = await _context.Clientes
                .Where(c => c.Estado)
                .OrderBy(c => c.ApellCliente)
                .ThenBy(c => c.NomCliente)
                .Select(c => new SelectListItem
                {
                    Value = c.CodigoCliente.ToString(),
                    Text = c.NomCliente + " " + c.ApellCliente
                })
                .ToListAsync();

            var funciones = await _context.Funcions
                .Where(f => f.Estado)
                .Include(f => f.CodigoPeliculaNavigation)
                .Include(f => f.CodigoTipoProyeccionNavigation)
                .Include(f => f.Sala)
                    .ThenInclude(s => s.CodigoSedeNavigation)
                .OrderBy(f => f.FechaFuncion)
                .ThenBy(f => f.HoraInicio)
                .ToListAsync();

            modelo.Funciones = funciones
                .Select(f => new SelectListItem
                {
                    Value = f.CodigoFuncion.ToString(),
                    Text = $"{f.CodigoPeliculaNavigation?.NomPelicula} - " +
                           $"{f.CodigoTipoProyeccionNavigation?.NombreTipo} - " +
                           $"{f.FechaFuncion:dd/MM/yyyy} {f.HoraInicio:HH:mm} - " +
                           $"{f.Sala?.CodigoSedeNavigation?.NomSede}",
                    Selected = modelo.CodigoFuncion == f.CodigoFuncion
                })
                .ToList();

            modelo.Canales = await _context.CanalVenta
                .Where(c => c.Estado)
                .OrderBy(c => c.NombreCanal)
                .Select(c => new SelectListItem
                {
                    Value = c.CodigoCanalVenta,
                    Text = c.NombreCanal
                })
                .ToListAsync();

            modelo.MediosPago = await _context.MedioPagos
                .Where(m => m.Estado)
                .OrderBy(m => m.NombrePago)
                .Select(m => new SelectListItem
                {
                    Value = m.CodigoMedioPago,
                    Text = m.NombrePago
                })
                .ToListAsync();

            modelo.TarifasReserva.Clear();

            if (!modelo.CodigoFuncion.HasValue)
            {
                return;
            }

            var codigoProyeccion = await _context.Funcions
                .Where(f => f.CodigoFuncion == modelo.CodigoFuncion.Value)
                .Select(f => f.CodigoTipoProyeccion)
                .FirstOrDefaultAsync();

            if (codigoProyeccion == null)
            {
                return;
            }

            modelo.TarifasReserva = await _context.TipoReservas
                .Where(tipo => tipo.Estado)
                .Join(
                    _context.Tarifas.Where(tarifa =>
                        tarifa.Estado &&
                        tarifa.CodigoTipoProyeccion == codigoProyeccion),
                    tipo => tipo.CodigoTipoReserva,
                    tarifa => tarifa.CodigoTipoReserva,
                    (tipo, tarifa) => new TarifaReservaOpcion
                    {
                        CodigoTipoReserva = tipo.CodigoTipoReserva,
                        NombreTipo = tipo.NombreTipo,
                        Precio = tarifa.Precio
                    })
                .OrderBy(opcion => opcion.NombreTipo)
                .ToListAsync();
        }

        private async Task CargarAsientosDisponiblesAsync(
            CrearReservaViewModel modelo,
            int codigoFuncion)
        {
            var funcion = await _context.Funcions
                .FirstOrDefaultAsync(f =>
                    f.CodigoFuncion == codigoFuncion &&
                    f.Estado);

            if (funcion == null)
            {
                modelo.Asientos = new List<AsientoReservaOpcion>();
                return;
            }

            var ocupados = await _context.DetalleReservas
                .Where(d =>
                    d.CodigoReservaNavigation.CodigoFuncion == codigoFuncion &&
                    d.CodigoReservaNavigation.EstadoReserva != 0)
                .Select(d => d.CodigoAsiento)
                .ToListAsync();

            modelo.Asientos = await _context.Asientos
                .Where(a =>
                    a.CodigoSede == funcion.CodigoSede &&
                    a.CodigoSala == funcion.CodigoSala &&
                    a.Estado &&
                    !ocupados.Contains(a.CodigoAsiento))
                .OrderBy(a => a.NumeroFila)
                .ThenBy(a => a.NumeroColumna)
                .Select(a => new AsientoReservaOpcion
                {
                    CodigoAsiento = a.CodigoAsiento,
                    NumeroFila = a.NumeroFila,
                    NumeroColumna = a.NumeroColumna
                })
                .ToListAsync();
        }
    }
}