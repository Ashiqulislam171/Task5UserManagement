
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task5UserManagement.Data;
using Task5UserManagement.Models;

namespace Task5UserManagement.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.RegisteredAt)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(List<string> userIds)
        {
            foreach (var id in userIds)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user != null)
                {
                    user.Status = "Blocked";
                    await _userManager.UpdateAsync(user);
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unblock(List<string> userIds)
        {
            foreach (var id in userIds)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user != null && user.Status == "Blocked")
                {
                    user.Status = user.EmailConfirmed ? "Active" : "Unverified";
                    await _userManager.UpdateAsync(user);
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(List<string> userIds)
        {
            foreach (var id in userIds)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnverified()
        {
            var users = await _context.Users
                .Where(u => !u.EmailConfirmed && u.Status != "Blocked")
                .ToListAsync();

            foreach (var user in users)
            {
                await _userManager.DeleteAsync(user);
            }

            return RedirectToAction("Index");
        }
    }
}
