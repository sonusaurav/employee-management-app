using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Services;

public interface IAuthService
{
    Task<User?> ValidateUserAsync(string username, string password);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<bool> CreateUserAsync(string username, string password, string role = "Admin");
}

