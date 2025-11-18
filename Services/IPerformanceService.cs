using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Services;

public interface IPerformanceService
{
    Task<IEnumerable<Performance>> GetAllAsync();
    Task<Performance?> GetByIdAsync(string id);
    Task<IEnumerable<Performance>> GetByEmployeeIdAsync(string employeeId);
    Task<Performance> AddAsync(Performance performance);
    Task<Performance> UpdateAsync(Performance performance);
    Task DeleteAsync(string id);
}

