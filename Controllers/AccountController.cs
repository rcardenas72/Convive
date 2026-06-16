using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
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
        public IActionResult CompleteLogin()
        {
            // Redirigir al nuevo sistema de autenticación
            return RedirectToAction("Login", "Auth");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Redirigir al logout del nuevo sistema
            return RedirectToAction("Logout", "Auth");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                TempData["AccessDeniedMessage"] = "No se pudo obtener la información del usuario.";
                return RedirectToAction("AccessDenied", "Error");
            }

            var userId = int.Parse(userIdClaim);
            var userResult = await _userService.GetByUserIdAsync(userId);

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
