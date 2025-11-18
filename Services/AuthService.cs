using EmployeeManagementApp.Models;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagementApp.Services;

public class AuthService : IAuthService
{
    private readonly IMongoCollection<User> _users;

    public AuthService(MongoDbContext context)
    {
        _users = context.Users;
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        var user = await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
        if (user == null)
            return null;

        // Simple password comparison (in production, use hashed passwords)
        if (user.Password == HashPassword(password))
            return user;

        return null;
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task<bool> CreateUserAsync(string username, string password, string role = "Admin")
    {
        var existingUser = await GetUserByUsernameAsync(username);
        if (existingUser != null)
            return false;

        var user = new User
        {
            Username = username,
            Password = HashPassword(password),
            Role = role
        };

        await _users.InsertOneAsync(user);
        return true;
    }

    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}

