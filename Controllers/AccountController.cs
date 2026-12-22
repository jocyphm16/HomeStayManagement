using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost, AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (user, error) = await _authService.LoginAsync(model.Username, model.Password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(model);
            }

            await SignInCookie.SignInAsync(HttpContext, user);
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _authService.GetByIdAsync(User.UserId());
            return View(new ProfileViewModel
            {
                FullName = user!.FullName,
                Username = user.Username,
                HasRecoveryCode = user.RecoveryCodeHash != null
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _authService.UpdateProfileAsync(User.UserId(), model.Username, model.FullName);
                if (success)
                {
                    TempData["Success"] = "Đã lưu thông tin tài khoản.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(nameof(model.Username), error!);
            }

            model.HasRecoveryCode = (await _authService.GetByIdAsync(User.UserId()))?.RecoveryCodeHash != null;
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (user, error, recoveryCode) = await _authService.ChangePasswordAsync(
                User.UserId(), model.CurrentPassword, model.NewPassword);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(model);
            }

            return await SignInAndContinueAsync(user, recoveryCode, "Đã đổi mật khẩu.");
        }

        [HttpGet, AllowAnonymous]
        public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

        [HttpPost, AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (user, error, recoveryCode) = await _authService.ResetPasswordAsync(
                model.Username, model.RecoveryCode, model.NewPassword);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(model);
            }

            return await SignInAndContinueAsync(user, recoveryCode, "Đã đặt lại mật khẩu.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewRecoveryCode(string? currentPassword)
        {
            var (code, error) = await _authService.CreateRecoveryCodeAsync(User.UserId(), currentPassword ?? "");
            if (code == null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            TempData["RecoveryCode"] = code;
            return RedirectToAction(nameof(RecoveryCode));
        }

        // Mã chỉ hiện một lần: tải lại trang là không còn
        [HttpGet]
        public IActionResult RecoveryCode()
        {
            if (TempData["RecoveryCode"] is not string code) return RedirectToAction(nameof(Index));
            Response.Headers.CacheControl = "no-store";
            return View(model: code);
        }

        private async Task<IActionResult> SignInAndContinueAsync(User user, string? recoveryCode, string message)
        {
            await SignInCookie.SignInAsync(HttpContext, user);
            TempData["Success"] = message;
            if (recoveryCode == null) return RedirectToAction(nameof(Index));

            TempData["RecoveryCode"] = recoveryCode;
            return RedirectToAction(nameof(RecoveryCode));
        }
    }
}
