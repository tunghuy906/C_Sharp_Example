using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyNguoiDung.Models;
using QuanLyNguoiDung.Web.Services.Interfaces;

namespace QuanLyNguoiDung.Web.Controllers
{
	public class UsersController : Controller
	{
		private readonly IUserService _userService;
		private readonly AppDbContext _context;

		public UsersController(IUserService userService, AppDbContext context)
		{
			_userService = userService;
			_context = context; // Dùng cho dropdown Roles
		}

		public async Task<IActionResult> Index()
		{
			var users = await _userService.GetAllAsync();
			return View(users);
		}

		public async Task<IActionResult> Details(int id)
		{
			var user = await _userService.GetByIdAsync(id);
			if (user == null) return NotFound();
			return View(user);
		}

		public IActionResult Create()
		{
			ViewData["RoleID"] = new SelectList(_context.Roles, "RoleID", "RoleName");
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(User user)
		{
			if (ModelState.IsValid)
			{
				await _userService.CreateAsync(user);
				return RedirectToAction(nameof(Index));
			}
			ViewData["RoleID"] = new SelectList(_context.Roles, "RoleID", "RoleName", user.RoleID);
			return View(user);
		}

		public async Task<IActionResult> Edit(int id)
		{
			var user = await _userService.GetByIdAsync(id);
			if (user == null) return NotFound();

			ViewData["RoleID"] = new SelectList(_context.Roles, "RoleID", "RoleName", user.RoleID);
			return View(user);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, User user)
		{
			if (id != user.UserID) return NotFound();

			if (ModelState.IsValid)
			{
				await _userService.UpdateAsync(user);
				return RedirectToAction(nameof(Index));
			}
			ViewData["RoleID"] = new SelectList(_context.Roles, "RoleID", "RoleName", user.RoleID);
			return View(user);
		}

		public async Task<IActionResult> Delete(int id)
		{
			var user = await _userService.GetByIdAsync(id);
			if (user == null) return NotFound();
			return View(user);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			await _userService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}
	}
}
