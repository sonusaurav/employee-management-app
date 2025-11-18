using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;

namespace EmployeeManagementApp.Controllers;

[Authorize]
public class PerformanceController : Controller
{
    private readonly IPerformanceService _performanceService;
    private readonly IEmployeeService _employeeService;

    public PerformanceController(IPerformanceService performanceService, IEmployeeService employeeService)
    {
        _performanceService = performanceService;
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(string employeeId)
    {
        IEnumerable<Performance> performances;

        if (!string.IsNullOrEmpty(employeeId))
        {
            performances = await _performanceService.GetByEmployeeIdAsync(employeeId);
        }
        else
        {
            performances = await _performanceService.GetAllAsync();
        }

        ViewBag.Employees = await _employeeService.GetAllAsync();
        ViewBag.SelectedEmployeeId = employeeId;

        return View(performances);
    }

    public async Task<IActionResult> Details(string id)
    {
        var performance = await _performanceService.GetByIdAsync(id);
        if (performance == null)
        {
            return NotFound();
        }
        return View(performance);
    }

    public async Task<IActionResult> Create(string? employeeId)
    {
        ViewBag.Employees = await _employeeService.GetAllAsync();
        var performance = new Performance
        {
            ReviewDate = DateTime.Today,
            ReviewPeriod = $"{DateTime.Now:MMMM yyyy}",
            EmployeeId = employeeId ?? string.Empty
        };
        return View(performance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Performance performance)
    {
        if (ModelState.IsValid)
        {
            await _performanceService.AddAsync(performance);
            TempData["SuccessMessage"] = "Performance review created successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(performance);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var performance = await _performanceService.GetByIdAsync(id);
        if (performance == null)
        {
            return NotFound();
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(performance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Performance performance)
    {
        if (id != performance.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _performanceService.UpdateAsync(performance);
            TempData["SuccessMessage"] = "Performance review updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(performance);
    }

    public async Task<IActionResult> Delete(string id)
    {
        var performance = await _performanceService.GetByIdAsync(id);
        if (performance == null)
        {
            return NotFound();
        }
        return View(performance);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _performanceService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Performance review deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}

