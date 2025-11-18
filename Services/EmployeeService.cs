using EmployeeManagementApp.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace EmployeeManagementApp.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IMongoCollection<Employee> _employees;

    public EmployeeService(MongoDbContext context)
    {
        _employees = context.Employees;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _employees.Find(_ => true).ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(string id)
    {
        return await _employees.Find(e => e.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Employee> AddAsync(Employee employee)
    {
        if (string.IsNullOrEmpty(employee.Id))
        {
            employee.Id = ObjectId.GenerateNewId().ToString();
        }
        await _employees.InsertOneAsync(employee);
        return employee;
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        await _employees.ReplaceOneAsync(e => e.Id == employee.Id, employee);
        return employee;
    }

    public async Task DeleteAsync(string id)
    {
        await _employees.DeleteOneAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Employee>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var filter = Builders<Employee>.Filter.Or(
            Builders<Employee>.Filter.Regex(e => e.FirstName, new BsonRegularExpression(searchTerm, "i")),
            Builders<Employee>.Filter.Regex(e => e.LastName, new BsonRegularExpression(searchTerm, "i")),
            Builders<Employee>.Filter.Regex(e => e.Email, new BsonRegularExpression(searchTerm, "i")),
            Builders<Employee>.Filter.Regex(e => e.Position, new BsonRegularExpression(searchTerm, "i")),
            Builders<Employee>.Filter.Regex(e => e.Department, new BsonRegularExpression(searchTerm, "i"))
        );

        return await _employees.Find(filter).ToListAsync();
    }

    public async Task<IEnumerable<Employee>> FilterAsync(string? department, string? position, decimal? minSalary, decimal? maxSalary, string? status)
    {
        var filters = new List<FilterDefinition<Employee>>();

        if (!string.IsNullOrWhiteSpace(department))
            filters.Add(Builders<Employee>.Filter.Eq(e => e.Department, department));

        if (!string.IsNullOrWhiteSpace(position))
            filters.Add(Builders<Employee>.Filter.Eq(e => e.Position, position));

        if (minSalary.HasValue)
            filters.Add(Builders<Employee>.Filter.Gte(e => e.Salary, minSalary.Value));

        if (maxSalary.HasValue)
            filters.Add(Builders<Employee>.Filter.Lte(e => e.Salary, maxSalary.Value));

        if (!string.IsNullOrWhiteSpace(status))
            filters.Add(Builders<Employee>.Filter.Eq(e => e.Status, status));

        var filter = filters.Any() ? Builders<Employee>.Filter.And(filters) : Builders<Employee>.Filter.Empty;

        return await _employees.Find(filter).ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetSortedAsync(string sortBy, bool ascending = true)
    {
        SortDefinition<Employee> sortDefinition = sortBy.ToLower() switch
        {
            "name" or "firstname" => ascending 
                ? Builders<Employee>.Sort.Ascending(e => e.FirstName).Ascending(e => e.LastName)
                : Builders<Employee>.Sort.Descending(e => e.FirstName).Descending(e => e.LastName),
            "salary" => ascending 
                ? Builders<Employee>.Sort.Ascending(e => e.Salary)
                : Builders<Employee>.Sort.Descending(e => e.Salary),
            "hiredate" => ascending 
                ? Builders<Employee>.Sort.Ascending(e => e.HireDate)
                : Builders<Employee>.Sort.Descending(e => e.HireDate),
            "position" => ascending 
                ? Builders<Employee>.Sort.Ascending(e => e.Position)
                : Builders<Employee>.Sort.Descending(e => e.Position),
            "department" => ascending 
                ? Builders<Employee>.Sort.Ascending(e => e.Department)
                : Builders<Employee>.Sort.Descending(e => e.Department),
            _ => Builders<Employee>.Sort.Ascending(e => e.FirstName)
        };

        return await _employees.Find(_ => true).Sort(sortDefinition).ToListAsync();
    }

    public async Task<bool> EmailExistsAsync(string email, string? excludeId = null)
    {
        var filter = Builders<Employee>.Filter.Eq(e => e.Email, email);
        if (!string.IsNullOrEmpty(excludeId))
        {
            filter = Builders<Employee>.Filter.And(
                filter,
                Builders<Employee>.Filter.Ne(e => e.Id, excludeId)
            );
        }
        var count = await _employees.CountDocumentsAsync(filter);
        return count > 0;
    }

    public async Task DeleteManyAsync(IEnumerable<string> ids)
    {
        var filter = Builders<Employee>.Filter.In(e => e.Id, ids);
        await _employees.DeleteManyAsync(filter);
    }

    public async Task UpdateStatusAsync(IEnumerable<string> ids, string status)
    {
        var filter = Builders<Employee>.Filter.In(e => e.Id, ids);
        var update = Builders<Employee>.Update.Set(e => e.Status, status);
        await _employees.UpdateManyAsync(filter, update);
    }

    public async Task<EmployeeStatistics> GetStatisticsAsync()
    {
        var allEmployees = await GetAllAsync();
        var employeesList = allEmployees.ToList();

        var stats = new EmployeeStatistics
        {
            TotalEmployees = employeesList.Count,
            ActiveEmployees = employeesList.Count(e => e.Status == "Active"),
            InactiveEmployees = employeesList.Count(e => e.Status == "Inactive"),
            RecentHires = employeesList.Count(e => e.HireDate >= DateTime.Now.AddDays(-30))
        };

        if (employeesList.Any())
        {
            stats.TotalSalary = employeesList.Sum(e => e.Salary);
            stats.AverageSalary = stats.TotalSalary / stats.TotalEmployees;
        }

        stats.EmployeesByDepartment = employeesList
            .Where(e => !string.IsNullOrEmpty(e.Department))
            .GroupBy(e => e.Department)
            .ToDictionary(g => g.Key, g => g.Count());

        stats.EmployeesByPosition = employeesList
            .GroupBy(e => e.Position)
            .ToDictionary(g => g.Key, g => g.Count());

        return stats;
    }
}

