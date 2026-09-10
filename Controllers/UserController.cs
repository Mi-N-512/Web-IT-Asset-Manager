using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using ITAssetManagementApp.Models;
using ITAssetManagementApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementApp.Controllers
{
    [Authorize(Roles ="ITManager")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public UserController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //DISPLAY A LIST OF USERS AND THEIR ROLES
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();

            var model = new List<UserRoleViewModel>();

            foreach (var user in users) 
            {
                model.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    Email = user.Email,
                    IsITManager = await _userManager.IsInRoleAsync(user, "ITManager")
                });
            }
            return View(model);
        }

        [HttpPost]
        //used to promote a user role
        public async Task<IActionResult> Promote(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if(user != null && !await _userManager.IsInRoleAsync(user, "ITManager"))
            {
                await _userManager.AddToRoleAsync(user, "ITManager");
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AssetsByUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var assets = await _context.Assets.Where(a => a.CreatedByUserId
            == id).ToListAsync();

            ViewBag.UserEmail = user.Email;

            return View(assets);
        }
    }
}
