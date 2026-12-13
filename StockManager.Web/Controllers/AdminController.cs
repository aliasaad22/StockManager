
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        
        public async Task<IActionResult> Users()
        {
            var users = _userManager.Users.ToList();

            var userList = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userList.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? "Geen rol",

                    IsBlocked = user.LockoutEnd.HasValue &&
                                user.LockoutEnd.Value > DateTimeOffset.UtcNow
                });
            }

            return View(userList);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(newRole))
            {
                return BadRequest("Selecteer een geldige rol.");
            }

            var roleExists = await _roleManager.RoleExistsAsync(newRole);

            if (!roleExists)
            {
                return BadRequest("Deze rol bestaat niet.");
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "Je kunt je eigen rol niet wijzigen.";
                return RedirectToAction("Users");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                TempData["Error"] = "De huidige rol kon niet worden verwijderd.";
                return RedirectToAction("Users");
            }

            var addResult = await _userManager.AddToRoleAsync(user, newRole);

            if (!addResult.Succeeded)
            {
                await _userManager.AddToRolesAsync(user, currentRoles);

                TempData["Error"] = "De nieuwe rol kon niet worden toegewezen.";
                return RedirectToAction("Users");
            }

            TempData["Success"] = "De gebruikersrol is succesvol gewijzigd.";

            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleBlock(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "Je kunt jezelf niet blokkeren.";
                return RedirectToAction("Users");
            }

            if (user.LockoutEnd.HasValue &&
                user.LockoutEnd.Value > DateTimeOffset.UtcNow)
            {
                var result = await _userManager.SetLockoutEndDateAsync(
                    user, null);

                TempData[result.Succeeded ? "Success" : "Error"] =
                    result.Succeeded
                        ? "De gebruiker is succesvol gedeblokkeerd."
                        : "De gebruiker kon niet worden gedeblokkeerd.";
            }
            else
            {
                var enableResult = await _userManager.SetLockoutEnabledAsync(
                    user, true);

                if (!enableResult.Succeeded)
                {
                    TempData["Error"] = "Blokkeren is niet ingeschakeld voor deze gebruiker.";
                    return RedirectToAction("Users");
                }

                var result = await _userManager.SetLockoutEndDateAsync(
                    user, DateTimeOffset.MaxValue);

                TempData[result.Succeeded ? "Success" : "Error"] =
                    result.Succeeded
                        ? "De gebruiker is succesvol geblokkeerd."
                        : "De gebruiker kon niet worden geblokkeerd.";
            }

            return RedirectToAction("Users");
        }
    }
}
