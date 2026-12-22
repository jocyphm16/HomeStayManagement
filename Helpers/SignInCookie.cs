using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;

namespace NhaTroManagement.Helpers
{
    // Tạo và kiểm tra cookie đăng nhập
    public static class SignInCookie
    {
        private const string StampClaim = "stamp";
        public const string MustChangeClaim = "must_change_password";

        public static async Task SignInAsync(HttpContext context, User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(StampClaim, user.SecurityStamp)
            };
            if (user.MustChangePassword) claims.Add(new Claim(MustChangeClaim, "1"));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        public static int UserId(this ClaimsPrincipal principal) =>
            int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        // Mật khẩu đã đổi ở máy khác thì cookie cũ hết hiệu lực
        public static async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            // Tệp tĩnh (CSS, phông chữ) không cần hỏi cơ sở dữ liệu
            if (context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() == null) return;

            var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            var user = await users.GetByIdAsync(context.Principal!.UserId());
            if (user != null && user.IsActive && user.SecurityStamp == context.Principal!.FindFirstValue(StampClaim)) return;

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    // Đang dùng mật khẩu ban đầu thì chỉ vào được trang đổi mật khẩu
    public class RequirePasswordChangeFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.HttpContext.User.HasClaim(SignInCookie.MustChangeClaim, "1")) return;
            if (context.RouteData.Values["controller"]?.ToString() is "Account" or "Home") return;
            context.Result = new RedirectToActionResult("ChangePassword", "Account", null);
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
