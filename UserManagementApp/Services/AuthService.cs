
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Data;
using UserManagementApp.Helpers;
using UserManagementApp.Models;


namespace UserManagementApp.Services;

public class AuthService
{
    private readonly AppDbContext _db;

    public User? CurrentUser { get; private set; }

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Register(string name, string email, string password)
    {
        Console.WriteLine("REGISTER METHOD CALLED");

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return false;

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = PasswordHelper.Hash(password)
        };

        try
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            Console.WriteLine($"User created with Id={user.Id}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving user: " + ex);
            throw;
        }
    }

    public async Task<bool> Login(string email, string password)
    {
        var hash = PasswordHelper.Hash(password);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == hash);

        if (user == null)
            return false;

        CurrentUser = user;
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
