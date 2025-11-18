using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;
using MongoDB.Bson;

namespace EmployeeManagementApp.Controllers;

[Authorize]
public class EmployeesController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(string search, string department, string position, decimal? minSalary, decimal? maxSalary, string status, string sortBy, string sortOrder, string viewMode)
    {
        try
        {
            IEnumerable<Employee> employees;

            if (!string.IsNullOrWhiteSpace(search))
            {
                employees = await _employeeService.SearchAsync(search);
            }
            else if (!string.IsNullOrWhiteSpace(department) || !string.IsNullOrWhiteSpace(position) || minSalary.HasValue || maxSalary.HasValue || !string.IsNullOrWhiteSpace(status))
            {
                employees = await _employeeService.FilterAsync(department, position, minSalary, maxSalary, status);
            }
            else if (!string.IsNullOrWhiteSpace(sortBy))
            {
                employees = await _employeeService.GetSortedAsync(sortBy, sortOrder != "desc");
            }
            else
            {
                employees = await _employeeService.GetAllAsync();
            }

            ViewBag.Search = search;
            ViewBag.Department = department;
            ViewBag.Position = position;
            ViewBag.MinSalary = minSalary;
            ViewBag.MaxSalary = maxSalary;
            ViewBag.Status = status;
            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;
            ViewBag.ViewMode = viewMode ?? "table";

            var allEmployees = await _employeeService.GetAllAsync();
            ViewBag.Departments = allEmployees.Select(e => e.Department).Where(d => !string.IsNullOrEmpty(d)).Distinct().OrderBy(d => d).ToList();
            ViewBag.Positions = allEmployees.Select(e => e.Position).Distinct().OrderBy(p => p).ToList();

            return View(employees);
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"Database connection error: {ex.Message}";
            return View(new List<Employee>());
        }
    }

    public async Task<IActionResult> Details(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
    {
        // Check email uniqueness only if email is provided
        if (!string.IsNullOrWhiteSpace(employee.Email) && await _employeeService.EmailExistsAsync(employee.Email))
        {
            ModelState.AddModelError("Email", "An employee with this email already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (string.IsNullOrEmpty(employee.Status))
                    employee.Status = "Active";

                // Ensure employee has an ID before saving
                if (string.IsNullOrEmpty(employee.Id))
                {
                    employee.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
                }

                // Save employee
                await _employeeService.AddAsync(employee);

                TempData["SuccessMessage"] = "Employee created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the full exception for debugging
                Console.WriteLine($"Error creating employee: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                
                ModelState.AddModelError("", $"Error creating employee: {ex.Message}");
                return View(employee);
            }
        }
        else
        {
            // Log validation errors for debugging
            Console.WriteLine("ModelState is invalid:");
            foreach (var error in ModelState)
            {
                foreach (var errorMessage in error.Value.Errors)
                {
                    Console.WriteLine($"  {error.Key}: {errorMessage.ErrorMessage}");
                }
            }
        }
        return View(employee);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Employee employee)
    {
        if (id != employee.Id)
        {
            return NotFound();
        }

        if (await _employeeService.EmailExistsAsync(employee.Email, id))
        {
            ModelState.AddModelError("Email", "An employee with this email already exists.");
        }

        if (ModelState.IsValid)
        {
            await _employeeService.UpdateAsync(employee);
            TempData["SuccessMessage"] = "Employee updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        return View(employee);
    }


    public async Task<IActionResult> Delete(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _employeeService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Employee deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete(string selectedIds)
    {
        if (!string.IsNullOrEmpty(selectedIds))
        {
            var ids = selectedIds.Split(',').Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            if (ids.Any())
            {
                await _employeeService.DeleteManyAsync(ids);
                TempData["SuccessMessage"] = $"{ids.Count} employee(s) deleted successfully!";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkUpdateStatus(string selectedIds, string status)
    {
        if (!string.IsNullOrEmpty(selectedIds) && !string.IsNullOrEmpty(status))
        {
            var ids = selectedIds.Split(',').Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            if (ids.Any())
            {
                await _employeeService.UpdateStatusAsync(ids, status);
                TempData["SuccessMessage"] = $"{ids.Count} employee(s) status updated successfully!";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportCsv()
    {
        var employees = await _employeeService.GetAllAsync();
        var csv = new System.Text.StringBuilder();
        csv.AppendLine("Id,FirstName,LastName,Email,Phone,Position,Department,Salary,HireDate,Status,Address,DateOfBirth");

        foreach (var emp in employees)
        {
            csv.AppendLine($"{emp.Id},{emp.FirstName},{emp.LastName},{emp.Email},{emp.Phone},{emp.Position},{emp.Department},{emp.Salary},{emp.HireDate:yyyy-MM-dd},{emp.Status},\"{emp.Address}\",{(emp.DateOfBirth.HasValue ? emp.DateOfBirth.Value.ToString("yyyy-MM-dd") : "")}");
        }

        return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"employees_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    public async Task<IActionResult> ExportPdf()
    {
        var employees = await _employeeService.GetAllAsync();
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        table {{ width: 100%; border-collapse: collapse; }}
        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
        th {{ background-color: #4CAF50; color: white; }}
    </style>
</head>
<body>
    <h1>Employee Report - {DateTime.Now:yyyy-MM-dd}</h1>
    <table>
        <tr>
            <th>Name</th><th>Email</th><th>Position</th><th>Department</th><th>Salary</th><th>Status</th>
        </tr>";

        foreach (var emp in employees)
        {
            html += $@"
        <tr>
            <td>{emp.FirstName} {emp.LastName}</td>
            <td>{emp.Email}</td>
            <td>{emp.Position}</td>
            <td>{emp.Department}</td>
            <td>${emp.Salary:N2}</td>
            <td>{emp.Status}</td>
        </tr>";
        }

        html += @"
    </table>
</body>
</html>";

        return File(System.Text.Encoding.UTF8.GetBytes(html), "text/html", $"employees_{DateTime.Now:yyyyMMdd_HHmmss}.html");
    }
}

