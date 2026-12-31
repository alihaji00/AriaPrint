using AriaPrint.DataAccess;
using AriaPrint.Models;
using AriaPrint.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserRepository _users;
        private readonly PasswordService _password;

        public ProfileController(UserRepository users, PasswordService password)
        {
            _users = users;
            _password = password;
        }

        [Route("/Profile")]
        public IActionResult Profile()
        {
            var firstName = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value ?? "کاربر";
            var lastName = User.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value ?? "";
            var phone = User.FindFirst(System.Security.Claims.ClaimTypes.MobilePhone)?.Value ?? "-";
            var fullName = (firstName + " " + lastName).Trim();
            if (string.IsNullOrWhiteSpace(fullName)) fullName = "کاربر";
            var isAdmin = User.IsInRole("Admin");
            var initial = string.IsNullOrWhiteSpace(firstName) ? "?" : firstName.Substring(0, 1);

            var ViewModel = new ProfileViewModel
            {
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                FullName = fullName,
                IsAdmin = isAdmin,
                Initial = initial,
            };

            return View(ViewModel);
        }

        [HttpPost("/Profile/ChangePassword")]
        [EnableRateLimiting("Login")]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _users.GetByIdAsync(id);

            if (!ModelState.IsValid)
                TempData["PasswordMessage"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            else if (user == null || !_password.VerifyPassword(user.PasswordHash, model.CurrentPassword))
                TempData["PasswordMessage"] = "رمز وارد شده با رمز فعلی مطابقت ندارد";
            else
            {
                await _users.UpdatePasswordAsync(id, _password.HashPassword(model.NewPassword));
                TempData["PasswordMessage"] = "رمز با موفقیت تغییر کرد";
            }

            return Redirect("/Profile?tab=security");
        }
    }
}
