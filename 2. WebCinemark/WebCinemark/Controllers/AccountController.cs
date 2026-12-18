using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebCinemark.ViewModels;

namespace WebCinemark.Controllers
{
    public class AccountController : Controller
    {
        private const string EsquemaCookie = "WebCinemarkCookie";
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ObtenerCadenaConexion()
        {
            return _configuration.GetConnectionString("CadenaCinemark")
                ?? throw new InvalidOperationException(
                    "Falta ConnectionStrings:CadenaCinemark en appsettings.json.");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            await using var conexion =
                new SqlConnection(ObtenerCadenaConexion());
            await conexion.OpenAsync();

            const string sql = """
                SELECT TOP 1 usuario, clave_hash, clave_sal,
                             iteraciones_hash, rol
                FROM dbo.USUARIO
                WHERE usuario = @usuario AND estado = 1;
                """;

            await using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@usuario", SqlDbType.VarChar, 100)
                .Value = modelo.Usuario.Trim();

            await using var lector = await comando.ExecuteReaderAsync();

            if (!await lector.ReadAsync())
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                return View(modelo);
            }

            var usuario = lector.GetString(0);
            var hashGuardado = (byte[])lector["clave_hash"];
            var sal = (byte[])lector["clave_sal"];
            var iteraciones = Convert.ToInt32(lector["iteraciones_hash"]);
            var rol = Convert.ToString(lector["rol"]) ?? "Usuario";

            if (iteraciones <= 0 || hashGuardado.Length == 0 || sal.Length == 0)
            {
                ModelState.AddModelError("", "Las credenciales de esta cuenta no son válidas.");
                return View(modelo);
            }

            var hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                modelo.Contrasena,
                sal,
                iteraciones,
                HashAlgorithmName.SHA256,
                hashGuardado.Length);

            if (!CryptographicOperations.FixedTimeEquals(
                    hashIngresado, hashGuardado))
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                return View(modelo);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario),
                new Claim(ClaimTypes.Role, rol)
            };

            var identidad = new ClaimsIdentity(claims, EsquemaCookie);

            await HttpContext.SignInAsync(
                EsquemaCookie,
                new ClaimsPrincipal(identidad));

            if (!string.IsNullOrWhiteSpace(modelo.ReturnUrl) &&
                Url.IsLocalUrl(modelo.ReturnUrl))
            {
                return Redirect(modelo.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegistroViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            await using var conexion =
                new SqlConnection(ObtenerCadenaConexion());
            await conexion.OpenAsync();

            const string existeSql = """
                SELECT COUNT(1)
                FROM dbo.USUARIO
                WHERE usuario = @usuario;
                """;

            await using (var existeComando = new SqlCommand(existeSql, conexion))
            {
                existeComando.Parameters.Add("@usuario", SqlDbType.VarChar, 100)
                    .Value = modelo.Usuario.Trim();

                var cantidad = Convert.ToInt32(
                    await existeComando.ExecuteScalarAsync());

                if (cantidad > 0)
                {
                    ModelState.AddModelError(
                        nameof(modelo.Usuario), "Ese usuario ya existe.");
                    return View(modelo);
                }
            }

            const int iteraciones = 210000;
            var sal = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                modelo.Contrasena,
                sal,
                iteraciones,
                HashAlgorithmName.SHA256,
                32);

            const string insertarSql = """
                INSERT INTO dbo.USUARIO
                    (usuario, clave_hash, clave_sal, iteraciones_hash,
                     rol, estado, fecha_registro)
                VALUES
                    (@usuario, @hash, @sal, @iteraciones,
                     @rol, 1, SYSDATETIME());
                """;

            await using var insertarComando =
                new SqlCommand(insertarSql, conexion);

            insertarComando.Parameters.Add("@usuario", SqlDbType.VarChar, 100)
                .Value = modelo.Usuario.Trim();
            insertarComando.Parameters.Add("@hash", SqlDbType.VarBinary, 32)
                .Value = hash;
            insertarComando.Parameters.Add("@sal", SqlDbType.VarBinary, 16)
                .Value = sal;
            insertarComando.Parameters.Add("@iteraciones", SqlDbType.Int)
                .Value = iteraciones;
            insertarComando.Parameters.Add("@rol", SqlDbType.VarChar, 30)
                .Value = "CLIENTE";

            await insertarComando.ExecuteNonQueryAsync();

            TempData["Mensaje"] = "Cuenta creada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(EsquemaCookie);
            return RedirectToAction(nameof(Login));
        }
    }
}