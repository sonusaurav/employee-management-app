using MongoDB.Driver;

namespace EmployeeManagementApp.Models;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoClient client, string databaseName)
    {
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Employee> Employees => _database.GetCollection<Employee>("Employees");
    public IMongoCollection<Attendance> Attendances => _database.GetCollection<Attendance>("Attendances");
    public IMongoCollection<Payroll> Payrolls => _database.GetCollection<Payroll>("Payrolls");
    public IMongoCollection<Performance> Performances => _database.GetCollection<Performance>("Performances");
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
}

