using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Services;

public interface IAttendanceService
{
    Task<IEnumerable<Attendance>> GetAllAsync();
    Task<Attendance?> GetByIdAsync(string id);
    Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(string employeeId);
    Task<IEnumerable<Attendance>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Attendance> AddAsync(Attendance attendance);
    Task<Attendance> UpdateAsync(Attendance attendance);
    Task DeleteAsync(string id);
    Task<Attendance?> GetTodayAttendanceAsync(string employeeId);
}

