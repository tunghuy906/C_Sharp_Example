using Microsoft.EntityFrameworkCore;
using QuanLyNguoiDung.Models;
using QuanLyNguoiDung.Web.Services.Interfaces;

namespace QuanLyNguoiDung.Web.Services
{
	public class UserService : IUserService
	{
		private readonly AppDbContext _context;

		public UserService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<User>> GetAllAsync()
		{
			return await _context.Users.Include(u => u.Role).ToListAsync();
		}

		public async Task<User?> GetByIdAsync(int id)
		{
			return await _context.Users.Include(u => u.Role)
									   .FirstOrDefaultAsync(m => m.UserID == id);
		}

		public async Task CreateAsync(User user)
		{
			_context.Add(user);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateAsync(User user)
		{
			_context.Update(user);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user != null)
			{
				_context.Users.Remove(user);
				await _context.SaveChangesAsync();
			}
		}

		public async Task<bool> ExistsAsync(int id)
		{
			return await _context.Users.AnyAsync(e => e.UserID == id);
		}
	}
}
