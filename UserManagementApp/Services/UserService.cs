using Microsoft.EntityFrameworkCore;
using UserManagementApp.Data;
using UserManagementApp.Models;

namespace UserManagementApp.Services;

public class UserService
{
    private readonly AppDbContext _db;

    // Dependency Injection
    public UserService(AppDbContext db)
    {
        _db = db;
    }

    // User list авах
    public async Task<List<User>> GetUsersAsync()
    {
        return await _db.Users.ToListAsync();
    }

    // User нэмэх
    public async Task AddUserAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }
}
