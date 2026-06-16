using Condominio.Web.Models;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;

namespace Condominio.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("AuthPolicy")]
    public class AdminAuthController : Controller
    {
        private readonly IPreRegisterService _preRegisterService;
        private readonly IOtpService _otpService;
        private readonly IUserService _userService;

        public AdminAuthController(
            IPreRegisterService preRegisterService,
            IOtpService otpService,
            IUserService userService)
        {
            _preRegisterService = preRegisterService;
            _otpService = otpService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> PreRegister()
        {
            var apartamentosResult = await _preRegisterService.GetActiveApartamentosAsync();
            if (!apartamentosResult.IsSuccess)
            {
                TempData["ErrorMessage"] = apartamentosResult.ErrorMessage;
                return View(new PreRegisterViewModel());
            }

            var model = new PreRegisterViewModel
            {
                Apartamentos = apartamentosResult.Data!.Select(a => new SelectListItem
                {
                    Value = a.ApartamentoId.ToString(),
                    Text = a.Codigo
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PreRegister(PreRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Recargar dropdown de apartamentos
                var apartamentosResult = await _preRegisterService.GetActiveApartamentosAsync();
                if (apartamentosResult.IsSuccess)
                {
                    model.Apartamentos = apartamentosResult.Data!.Select(a => new SelectListItem
                    {
                        Value = a.ApartamentoId.ToString(),
                        Text = a.Codigo
                    }).ToList();
                }
                return View(model);
            }

            var result = await _preRegisterService.PreRegisterAsync(model);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Error al registrar vecino.");

                var apartamentosResult = await _preRegisterService.GetActiveApartamentosAsync();
                if (apartamentosResult.IsSuccess)
                {
                    model.Apartamentos = apartamentosResult.Data!.Select(a => new SelectListItem
                    {
                        Value = a.ApartamentoId.ToString(),
                        Text = a.Codigo
                    }).ToList();
                }
                return View(model);
            }

            TempData["SuccessMessage"] = "Vecino registrado exitosamente.";
            return RedirectToAction("PreRegister");
        }

        [HttpGet]
        public async Task<IActionResult> GenerateOtp()
        {
            var usersResult = await _preRegisterService.GetPreregisteredUsersAsync();
            if (!usersResult.IsSuccess)
            {
                TempData["ErrorMessage"] = usersResult.ErrorMessage;
                return View(new GenerateOtpViewModel());
            }

            var model = new GenerateOtpViewModel
            {
                Users = usersResult.Data!.Select(u => new SelectListItem
                {
                    Value = u.UserId.ToString(),
                    Text = $"{u.FullName} ({u.UserName})"
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateOtp(GenerateOtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var usersResult = await _preRegisterService.GetPreregisteredUsersAsync();
                if (usersResult.IsSuccess)
                {
                    model.Users = usersResult.Data!.Select(u => new SelectListItem
                    {
                        Value = u.UserId.ToString(),
                        Text = $"{u.FullName} ({u.UserName})"
                    }).ToList();
                }
                return View(model);
            }

            var result = await _otpService.GenerateOtpAsync(model.UserId);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Error al generar OTP.");

                var usersResult = await _preRegisterService.GetPreregisteredUsersAsync();
                if (usersResult.IsSuccess)
                {
                    model.Users = usersResult.Data!.Select(u => new SelectListItem
                    {
                        Value = u.UserId.ToString(),
                        Text = $"{u.FullName} ({u.UserName})"
                    }).ToList();
                }
                return View(model);
            }

            // Mostrar el código generado una única vez
            model.GeneratedCode = result.Data!.Code;
            model.WarningMessage = "Este código se muestra una sola vez. Cópielo antes de continuar.";

            // Recargar dropdown
            var usersResult2 = await _preRegisterService.GetPreregisteredUsersAsync();
            if (usersResult2.IsSuccess)
            {
                model.Users = usersResult2.Data!.Select(u => new SelectListItem
                {
                    Value = u.UserId.ToString(),
                    Text = $"{u.FullName} ({u.UserName})"
                }).ToList();
            }

            return View(model);
        }
    }
}
