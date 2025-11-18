using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Services;

public interface IEmployeeService
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(string id);
    Task<Employee> AddAsync(Employee employee);
    Task<Employee> UpdateAsync(Employee employee);
    Task DeleteAsync(string id);
    Task<IEnumerable<Employee>> SearchAsync(string searchTerm);
    Task<IEnumerable<Employee>> FilterAsync(string? department, string? position, decimal? minSalary, decimal? maxSalary, string? status);
    Task<IEnumerable<Employee>> GetSortedAsync(string sortBy, bool ascending = true);
    Task<bool> EmailExistsAsync(string email, string? excludeId = null);
    Task DeleteManyAsync(IEnumerable<string> ids);
    Task UpdateStatusAsync(IEnumerable<string> ids, string status);
    Task<EmployeeStatistics> GetStatisticsAsync();
}

public class EmployeeStatistics
{
    public int TotalEmployees { get; set; }
    public decimal AverageSalary { get; set; }
    public decimal TotalSalary { get; set; }
    public int ActiveEmployees { get; set; }
    public int InactiveEmployees { get; set; }
    public Dictionary<string, int> EmployeesByDepartment { get; set; } = new();
    public Dictionary<string, int> EmployeesByPosition { get; set; } = new();
    public int RecentHires { get; set; }
}

