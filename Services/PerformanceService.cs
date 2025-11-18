using EmployeeManagementApp.Models;
using MongoDB.Driver;

namespace EmployeeManagementApp.Services;

public class PerformanceService : IPerformanceService
{
    private readonly IMongoCollection<Performance> _performances;
    private readonly IMongoCollection<Employee> _employees;

    public PerformanceService(MongoDbContext context)
    {
        _performances = context.Performances;
        _employees = context.Employees;
    }

    public async Task<IEnumerable<Performance>> GetAllAsync()
    {
        var performances = await _performances.Find(_ => true)
            .SortByDescending(p => p.ReviewDate)
            .ToListAsync();
        await LoadEmployeesAsync(performances);
        return performances;
    }

    public async Task<Performance?> GetByIdAsync(string id)
    {
        var performance = await _performances.Find(p => p.Id == id).FirstOrDefaultAsync();
        if (performance != null)
        {
            await LoadEmployeeAsync(performance);
        }
        return performance;
    }

    public async Task<IEnumerable<Performance>> GetByEmployeeIdAsync(string employeeId)
    {
        var performances = await _performances.Find(p => p.EmployeeId == employeeId)
            .SortByDescending(p => p.ReviewDate)
            .ToListAsync();
        await LoadEmployeesAsync(performances);
        return performances;
    }

    public async Task<Performance> AddAsync(Performance performance)
    {
        await _performances.InsertOneAsync(performance);
        return performance;
    }

    public async Task<Performance> UpdateAsync(Performance performance)
    {
        await _performances.ReplaceOneAsync(p => p.Id == performance.Id, performance);
        return performance;
    }

    public async Task DeleteAsync(string id)
    {
        await _performances.DeleteOneAsync(p => p.Id == id);
    }

    private async Task LoadEmployeeAsync(Performance performance)
    {
        if (!string.IsNullOrEmpty(performance.EmployeeId))
        {
            performance.Employee = await _employees.Find(e => e.Id == performance.EmployeeId).FirstOrDefaultAsync();
        }
    }

    private async Task LoadEmployeesAsync(IEnumerable<Performance> performances)
    {
        var employeeIds = performances.Select(p => p.EmployeeId).Distinct().ToList();
        var employees = await _employees.Find(e => employeeIds.Contains(e.Id)).ToListAsync();
        var employeeDict = employees.ToDictionary(e => e.Id);

        foreach (var performance in performances)
        {
            if (employeeDict.TryGetValue(performance.EmployeeId, out var employee))
            {
                performance.Employee = employee;
            }
        }
    }
}

