using System.Security.Claims;
using Condominio.Web.Models;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.Services.Utils;
using Condominio.Web.ViewModels.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace Condominio.Web.Controllers
{
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public AuthController(
            IAuthService authService,
            IUserService userService,
            IConfiguration configuration,
            IMemoryCache cache)
        {
            _authService = authService;
            _userService = userService;
            _configuration = configuration;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult Login(string? errorMessage = null, string? infoMessage = null)
        {
            // Si ya está autenticado, redirigir al home
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            var model = new LoginViewModel
            {
                ErrorMessage = errorMessage ?? TempData["ErrorMessage"] as string,
                InfoMessage = infoMessage ?? TempData["InfoMessage"] as string,
                HasDeviceToken = Request.Cookies.ContainsKey("Convive_DeviceToken")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Buscar usuario por nombre de usuario
            var userResult = await _userService.GetByUserNameAsync(model.UserName?.Trim() ?? "");
            if (!userResult.IsSuccess || userResult.Data == null)
            {
                model.ErrorMessage = "Usuario no encontrado.";
                return View(model);
            }

            var user = userResult.Data;

            if (!user.IsActive)
            {
                model.ErrorMessage = "Su cuenta está inactiva. Contacte al administrador.";
                return View(model);
            }

            // Verificar si es Super-Admin con MustChangePin (mecanismo de setup inicial)
            if (user.IsAdmin && user.MustChangePin && string.IsNullOrEmpty(user.PinHash) && string.IsNullOrEmpty(user.GoogleId))
            {
                // Super-Admin en setup inicial - requiere clave de seguridad
                var securityKey = _configuration["SuperAdmin:SecurityKey"];
                if (string.IsNullOrEmpty(securityKey))
                {
                    model.ErrorMessage = "Error de configuración del sistema. Contacte al administrador.";
                    return View(model);
                }

                // Guardar userId temporal para el siguiente paso
                TempData["SuperAdminUserId"] = user.UserId;
                TempData["SecurityKey"] = securityKey;

                return RedirectToAction("SuperAdminSetup");
            }

            // Si tiene PIN y cookie, redirigir a login PIN
            if (user.PinEnabled && !string.IsNullOrEmpty(user.PinHash) && Request.Cookies.ContainsKey("Convive_DeviceToken"))
            {
                TempData["UserId"] = user.UserId;
                return RedirectToAction("LoginPin");
            }

            // Si tiene GoogleId, redirigir a Google Login
            if (!string.IsNullOrEmpty(user.GoogleId))
            {
                return RedirectToAction("LoginGoogle");
            }

            // Por defecto, redirigir a login OTP
            TempData["UserId"] = user.UserId;
            return RedirectToAction("LoginOtp");
        }

        [HttpGet]
        public IActionResult SuperAdminSetup()
        {
            var userId = TempData["SuperAdminUserId"] as int?;
            var securityKey = TempData["SecurityKey"] as string;

            if (userId == null || string.IsNullOrEmpty(securityKey))
                return RedirectToAction("Login");

            ViewBag.UserId = userId.Value;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuperAdminSetup(int userId, string securityKey)
        {
            var expectedKey = _configuration["SuperAdmin:SecurityKey"];
            if (string.IsNullOrEmpty(expectedKey) || securityKey != expectedKey)
            {
                ViewBag.UserId = userId;
                ViewBag.ErrorMessage = "Clave de seguridad incorrecta.";
                return View();
            }

            var user = await _userService.GetByIdAsync(userId);
            if (user == null || !user.IsSuccess || user.Data == null)
                return RedirectToAction("Login");

            // Login exitoso del Super-Admin, redirigir a configurar PIN
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Data.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Data.UserName),
                new Claim(ClaimTypes.Email, user.Data.Email),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("ApartamentoId", user.Data.ApartamentoId.ToString()),
                new Claim("IsAdmin", "true")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTime.UtcNow.AddMinutes(60) });

            HttpContext.Session.SetString("UserName", user.Data.UserName);
            HttpContext.Session.SetString("IsAdmin", "true");
            HttpContext.Session.SetString("RoleName", "Admin");
            HttpContext.Session.SetString("ApartamentoId", user.Data.ApartamentoId.ToString());

            TempData["InfoMessage"] = "Bienvenido. Por motivos de seguridad, configure su PIN de acceso.";
            return RedirectToAction("SetupPin");
        }

        [HttpGet]
        public IActionResult LoginOtp(int? userId)
        {
            var model = new LoginOtpViewModel
            {
                UserId = userId ?? TempData["UserId"] as int? ?? 0
            };

            if (model.UserId == 0)
                return RedirectToAction("Login");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginOtp(LoginOtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.ValidateOtpAsync(model.Code, model.UserId);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Código OTP inválido.");
                return View(model);
            }

            var user = result.Data!;
            var loginResult = await _authService.RegisterLoginAsync(user, HttpContext);
            if (!loginResult.IsSuccess)
            {
                ModelState.AddModelError("", loginResult.ErrorMessage ?? "Error al iniciar sesión.");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult LoginGoogle()
        {
            var clientId = _configuration["GoogleOAuth:ClientId"];
            var redirectUri = Url.Action("LoginGoogleCallback", "Auth", null, Request.Scheme);
            var state = Guid.NewGuid().ToString("N");

            // Guardar state en cache para verificación anti-CSRF
            _cache.Set($"google_oauth_state_{state}", true, TimeSpan.FromMinutes(10));

            var scope = "openid email profile";
            var url = $"https://accounts.google.com/o/oauth2/v2/auth?client_id={clientId}&redirect_uri={redirectUri}&response_type=code&scope={Uri.EscapeDataString(scope)}&state={state}";

            return Redirect(url);
        }

        [HttpGet]
        public async Task<IActionResult> LoginGoogleCallback(string code, string state)
        {
            // Verificar anti-CSRF state
            var stateKey = $"google_oauth_state_{state}";
            if (string.IsNullOrEmpty(state) || !_cache.TryGetValue(stateKey, out _))
            {
                TempData["ErrorMessage"] = "Error de seguridad en la autenticación con Google. Intente nuevamente.";
                return RedirectToAction("Login");
            }
            _cache.Remove(stateKey);

            if (string.IsNullOrEmpty(code))
            {
                TempData["ErrorMessage"] = "Google no autorizó la autenticación.";
                return RedirectToAction("Login");
            }

            try
            {
                using var httpClient = new HttpClient();

                // Canjear code por token
                var clientId = _configuration["GoogleOAuth:ClientId"];
                var clientSecret = _configuration["GoogleOAuth:ClientSecret"];
                var redirectUri = Url.Action("LoginGoogleCallback", "Auth", null, Request.Scheme);

                var tokenRequest = new Dictionary<string, string>
                {
                    { "code", code },
                    { "client_id", clientId ?? "" },
                    { "client_secret", clientSecret ?? "" },
                    { "redirect_uri", redirectUri ?? "" },
                    { "grant_type", "authorization_code" }
                };

                var tokenResponse = await httpClient.PostAsync("https://oauth2.googleapis.com/token",
                    new FormUrlEncodedContent(tokenRequest));
                tokenResponse.EnsureSuccessStatusCode();
                var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
                var tokenData = System.Text.Json.JsonSerializer.Deserialize<GoogleTokenResponse>(tokenJson);

                if (tokenData?.IdToken == null)
                {
                    TempData["ErrorMessage"] = "Error al obtener token de Google.";
                    return RedirectToAction("Login");
                }

                // Decodificar el JWT ID Token para obtener email y GoogleId
                var payload = tokenData.IdToken.Split('.')[1];
                var payloadLen = payload.Length;
                string paddedPayload;
                switch (payloadLen % 4)
                {
                    case 2: paddedPayload = payload + "=="; break;
                    case 3: paddedPayload = payload + "="; break;
                    default: paddedPayload = payload; break;
                }
                var bytes = Convert.FromBase64String(paddedPayload);
                var jsonPayload = System.Text.Encoding.UTF8.GetString(bytes);
                var userInfo = System.Text.Json.JsonSerializer.Deserialize<GoogleUserInfo>(jsonPayload);

                if (userInfo?.Sub == null || userInfo.Email == null)
                {
                    TempData["ErrorMessage"] = "No se pudo obtener información de su cuenta Google.";
                    return RedirectToAction("Login");
                }

                // Validar el login con Google
                var result = await _authService.ValidateGoogleLoginAsync(userInfo.Sub, userInfo.Email);
                if (!result.IsSuccess)
                {
                    TempData["ErrorMessage"] = result.ErrorMessage;
                    return RedirectToAction("Login");
                }

                var user = result.Data!;
                var loginResult = await _authService.RegisterLoginAsync(user, HttpContext, isGoogleLogin: true);
                if (!loginResult.IsSuccess)
                {
                    TempData["ErrorMessage"] = loginResult.ErrorMessage;
                    return RedirectToAction("Login");
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Error al autenticar con Google. Intente nuevamente.";
                return RedirectToAction("Login");
            }
        }

        [HttpGet]
        public IActionResult LoginPin(int? userId)
        {
            // Verificar cookie DeviceToken
            if (!Request.Cookies.ContainsKey("Convive_DeviceToken"))
            {
                TempData["ErrorMessage"] = "No puede iniciar sesión con PIN desde este navegador. Inicie sesión con OTP o Google primero.";
                return RedirectToAction("Login");
            }

            var model = new LoginPinViewModel
            {
                UserId = userId ?? TempData["UserId"] as int? ?? 0
            };

            if (model.UserId == 0)
                return RedirectToAction("Login");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginPin(LoginPinViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Verificar cookie DeviceToken
            if (!Request.Cookies.ContainsKey("Convive_DeviceToken"))
            {
                ModelState.AddModelError("", "No puede iniciar sesión con PIN desde este navegador. Inicie sesión con OTP o Google primero.");
                return View(model);
            }

            if (model.UserId <= 0)
            {
                TempData["ErrorMessage"] = "Debe seleccionar su usuario primero.";
                return RedirectToAction("Login");
            }

            var userId = model.UserId;

            // Verificar bloqueo por intentos
            var blockCheck = await _authService.ValidatePinAttemptAsync(userId);
            if (!blockCheck.IsSuccess)
            {
                ModelState.AddModelError("", blockCheck.ErrorMessage ?? "PIN bloqueado.");
                return View(model);
            }

            // Validar PIN
            var result = await _authService.ValidatePinAsync(userId, model.Pin);
            if (!result.IsSuccess)
            {
                await _authService.RegisterFailedPinAttemptAsync(userId);
                ModelState.AddModelError("", result.ErrorMessage ?? "PIN incorrecto.");

                // Verificar si ahora quedó bloqueado
                if (await _authService.IsPinBlockedAsync(userId))
                    ModelState.AddModelError("", "Demasiados intentos fallidos. Intente nuevamente en 15 minutos.");

                return View(model);
            }

            var user = result.Data!;
            var loginResult = await _authService.RegisterLoginAsync(user, HttpContext);
            if (!loginResult.IsSuccess)
            {
                ModelState.AddModelError("", loginResult.ErrorMessage ?? "Error al iniciar sesión.");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public IActionResult SetupPin()
        {
            var model = new SetupPinViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> SetupPin(SetupPinViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return RedirectToAction("Login");

            var userId = int.Parse(userIdClaim);

            var result = await _authService.SetPinAsync(userId, model.NewPin, model.CurrentPin);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Error al configurar el PIN.");
                return View(model);
            }

            TempData["SuccessMessage"] = "PIN configurado exitosamente.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            // Eliminar cookie DeviceToken
            Response.Cookies.Delete("Convive_DeviceToken");

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }

    // Clases auxiliares para Google OAuth
    internal class GoogleTokenResponse
    {
        public string? IdToken { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }

    internal class GoogleUserInfo
    {
        public string? Sub { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
    }
}
