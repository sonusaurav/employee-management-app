using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Services;

public interface IPayrollService
{
    Task<IEnumerable<Payroll>> GetAllAsync();
    Task<Payroll?> GetByIdAsync(string id);
    Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(string employeeId);
    Task<IEnumerable<Payroll>> GetByPayPeriodAsync(int month, int year);
    Task<Payroll> AddAsync(Payroll payroll);
    Task<Payroll> UpdateAsync(Payroll payroll);
    Task DeleteAsync(string id);
}

