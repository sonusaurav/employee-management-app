using EmployeeManagementApp.Models;
using MongoDB.Driver;

namespace EmployeeManagementApp.Services;

public class PayrollService : IPayrollService
{
    private readonly IMongoCollection<Payroll> _payrolls;
    private readonly IMongoCollection<Employee> _employees;

    public PayrollService(MongoDbContext context)
    {
        _payrolls = context.Payrolls;
        _employees = context.Employees;
    }

    public async Task<IEnumerable<Payroll>> GetAllAsync()
    {
        var payrolls = await _payrolls.Find(_ => true)
            .SortByDescending(p => p.PayPeriodYear)
            .ThenByDescending(p => p.PayPeriodMonth)
            .ToListAsync();
        await LoadEmployeesAsync(payrolls);
        return payrolls;
    }

    public async Task<Payroll?> GetByIdAsync(string id)
    {
        var payroll = await _payrolls.Find(p => p.Id == id).FirstOrDefaultAsync();
        if (payroll != null)
        {
            await LoadEmployeeAsync(payroll);
        }
        return payroll;
    }

    public async Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(string employeeId)
    {
        var payrolls = await _payrolls.Find(p => p.EmployeeId == employeeId)
            .SortByDescending(p => p.PayPeriodYear)
            .ThenByDescending(p => p.PayPeriodMonth)
            .ToListAsync();
        await LoadEmployeesAsync(payrolls);
        return payrolls;
    }

    public async Task<IEnumerable<Payroll>> GetByPayPeriodAsync(int month, int year)
    {
        var payrolls = await _payrolls.Find(p => p.PayPeriodMonth == month && p.PayPeriodYear == year).ToListAsync();
        await LoadEmployeesAsync(payrolls);
        return payrolls;
    }

    public async Task<Payroll> AddAsync(Payroll payroll)
    {
        await _payrolls.InsertOneAsync(payroll);
        return payroll;
    }

    public async Task<Payroll> UpdateAsync(Payroll payroll)
    {
        await _payrolls.ReplaceOneAsync(p => p.Id == payroll.Id, payroll);
        return payroll;
    }

    public async Task DeleteAsync(string id)
    {
        await _payrolls.DeleteOneAsync(p => p.Id == id);
    }

    private async Task LoadEmployeeAsync(Payroll payroll)
    {
        if (!string.IsNullOrEmpty(payroll.EmployeeId))
        {
            payroll.Employee = await _employees.Find(e => e.Id == payroll.EmployeeId).FirstOrDefaultAsync();
        }
    }

    private async Task LoadEmployeesAsync(IEnumerable<Payroll> payrolls)
    {
        var employeeIds = payrolls.Select(p => p.EmployeeId).Distinct().ToList();
        var employees = await _employees.Find(e => employeeIds.Contains(e.Id)).ToListAsync();
        var employeeDict = employees.ToDictionary(e => e.Id);

        foreach (var payroll in payrolls)
        {
            if (employeeDict.TryGetValue(payroll.EmployeeId, out var employee))
            {
                payroll.Employee = employee;
            }
        }
    }
}

