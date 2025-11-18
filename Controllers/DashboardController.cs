using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementApp.Services;

namespace EmployeeManagementApp.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IEmployeeService _employeeService;

    public DashboardController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var statistics = await _employeeService.GetStatisticsAsync();
            return View(statistics);
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"Error loading statistics: {ex.Message}";
            return View(new EmployeeStatistics());
        }
    }
}

