using EmployeeManagementApp.Models;
using MongoDB.Driver;

namespace EmployeeManagementApp.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IMongoCollection<Attendance> _attendances;
    private readonly IMongoCollection<Employee> _employees;

    public AttendanceService(MongoDbContext context)
    {
        _attendances = context.Attendances;
        _employees = context.Employees;
    }

    public async Task<IEnumerable<Attendance>> GetAllAsync()
    {
        var attendances = await _attendances.Find(_ => true).ToListAsync();
        await LoadEmployeesAsync(attendances);
        return attendances;
    }

    public async Task<Attendance?> GetByIdAsync(string id)
    {
        var attendance = await _attendances.Find(a => a.Id == id).FirstOrDefaultAsync();
        if (attendance != null)
        {
            await LoadEmployeeAsync(attendance);
        }
        return attendance;
    }

    public async Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(string employeeId)
    {
        var attendances = await _attendances.Find(a => a.EmployeeId == employeeId)
            .SortByDescending(a => a.Date)
            .ToListAsync();
        await LoadEmployeesAsync(attendances);
        return attendances;
    }

    public async Task<IEnumerable<Attendance>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var attendances = await _attendances.Find(a => a.Date >= startDate && a.Date <= endDate)
            .SortByDescending(a => a.Date)
            .ToListAsync();
        await LoadEmployeesAsync(attendances);
        return attendances;
    }

    public async Task<Attendance> AddAsync(Attendance attendance)
    {
        CalculateHoursWorked(attendance);
        await _attendances.InsertOneAsync(attendance);
        return attendance;
    }

    public async Task<Attendance> UpdateAsync(Attendance attendance)
    {
        CalculateHoursWorked(attendance);
        await _attendances.ReplaceOneAsync(a => a.Id == attendance.Id, attendance);
        return attendance;
    }

    private void CalculateHoursWorked(Attendance attendance)
    {
        if (attendance.CheckInTime.HasValue && attendance.CheckOutTime.HasValue)
        {
            var checkIn = attendance.CheckInTime.Value;
            var checkOut = attendance.CheckOutTime.Value;
            
            if (checkOut >= checkIn)
            {
                var timeSpan = checkOut - checkIn;
                attendance.HoursWorked = (decimal)timeSpan.TotalHours;
            }
            else
            {
                attendance.HoursWorked = 0;
            }
        }
        else
        {
            attendance.HoursWorked = null;
        }
    }

    public async Task DeleteAsync(string id)
    {
        await _attendances.DeleteOneAsync(a => a.Id == id);
    }

    public async Task<Attendance?> GetTodayAttendanceAsync(string employeeId)
    {
        var today = DateTime.Today;
        return await _attendances.Find(a => a.EmployeeId == employeeId && a.Date == today).FirstOrDefaultAsync();
    }

    private async Task LoadEmployeeAsync(Attendance attendance)
    {
        if (!string.IsNullOrEmpty(attendance.EmployeeId))
        {
            attendance.Employee = await _employees.Find(e => e.Id == attendance.EmployeeId).FirstOrDefaultAsync();
        }
    }

    private async Task LoadEmployeesAsync(IEnumerable<Attendance> attendances)
    {
        var employeeIds = attendances.Select(a => a.EmployeeId).Distinct().ToList();
        var employees = await _employees.Find(e => employeeIds.Contains(e.Id)).ToListAsync();
        var employeeDict = employees.ToDictionary(e => e.Id);

        foreach (var attendance in attendances)
        {
            if (employeeDict.TryGetValue(attendance.EmployeeId, out var employee))
            {
                attendance.Employee = employee;
            }
        }
    }
}

