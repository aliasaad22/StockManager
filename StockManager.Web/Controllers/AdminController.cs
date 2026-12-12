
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
                    Role = roles.FirstOrDefault() ?? "Geen rol"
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

            // Voorkom dat de Admin zijn eigen rol wijzigt.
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
    }
}
