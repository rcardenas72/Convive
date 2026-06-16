using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace Condominio.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IPermissionService _permissionService;

        public AccountController(IUserService userService, IPermissionService permissionService)
        {
            _userService = userService;
            _permissionService = permissionService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> CompleteLogin()
        {
            var isAuthenticated = User.Identity?.IsAuthenticated == true;
            var hasName = !string.IsNullOrEmpty(User.Identity?.Name);

            if (!isAuthenticated || !hasName)
            {
                return RedirectToAction("AccessDenied", "Error");
            }

            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("AccessDenied", "Error");
            }

            var username = email.Split('@')[0];

            var userResult = await _userService.GetProfileAsync(username);
            if (!userResult.IsSuccess)
            {
                TempData["AccessDeniedMessage"] = "Error al obtener información del usuario.";
                return RedirectToAction("AccessDenied", "Error");
            }

            if (userResult.Data == null)
            {
                TempData["AccessDeniedMessage"] = "Usuario no encontrado.";
                return RedirectToAction("AccessDenied", "Error");
            }

            if (!userResult.Data.IsActive)
            {
                TempData["AccessDeniedMessage"] = "Usuario inactivo.";
                return RedirectToAction("AccessDenied", "Error");
            }

            HttpContext.Session.SetString("UserName", username);
            HttpContext.Session.SetString("IsAdmin", userResult.Data.IsAdmin.ToString().ToLower());

            HttpContext.Session.SetString("RoleName", userResult.Data.RoleName ?? "");

            var permissionsResult = await _permissionService.GetAccessibleMenuOptionsAsync(username);
            var permissions = permissionsResult.IsSuccess ? permissionsResult.Data! : new List<string>();
            HttpContext.Session.SetString("UserPermissions", JsonSerializer.Serialize(permissions));

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

#pragma warning disable CS0162
            var callbackUrl = Url.Action("Index", "Home", values: null, protocol: Request.Scheme);

            return SignOut(
                new AuthenticationProperties { RedirectUri = callbackUrl },
                OpenIdConnectDefaults.AuthenticationScheme,
                CookieAuthenticationDefaults.AuthenticationScheme
            );
#pragma warning restore CS0162
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
            {
                TempData["AccessDeniedMessage"] = "No se pudo obtener la información del usuario.";
                return RedirectToAction("AccessDenied", "Error");
            }

            var username = email.Split('@')[0];
            var userResult = await _userService.GetProfileAsync(username);

            if (!userResult.IsSuccess)
            {
                TempData["AccessDeniedMessage"] = "Error al obtener perfil.";
                return RedirectToAction("AccessDenied", "Error");
            }

            if (userResult.Data == null)
            {
                TempData["AccessDeniedMessage"] = "Usuario no encontrado.";
                return RedirectToAction("AccessDenied", "Error");
            }

            return View(userResult.Data);
        }

    }

}
