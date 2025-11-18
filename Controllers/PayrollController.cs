using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;

namespace EmployeeManagementApp.Controllers;

[Authorize]
public class PayrollController : Controller
{
    private readonly IPayrollService _payrollService;
    private readonly IEmployeeService _employeeService;

    public PayrollController(IPayrollService payrollService, IEmployeeService employeeService)
    {
        _payrollService = payrollService;
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(string employeeId, int? month, int? year)
    {
        IEnumerable<Payroll> payrolls;

        if (!string.IsNullOrEmpty(employeeId))
        {
            payrolls = await _payrollService.GetByEmployeeIdAsync(employeeId);
        }
        else if (month.HasValue && year.HasValue)
        {
            payrolls = await _payrollService.GetByPayPeriodAsync(month.Value, year.Value);
        }
        else
        {
            payrolls = await _payrollService.GetAllAsync();
        }

        ViewBag.Employees = await _employeeService.GetAllAsync();
        ViewBag.SelectedEmployeeId = employeeId;
        ViewBag.SelectedMonth = month ?? DateTime.Now.Month;
        ViewBag.SelectedYear = year ?? DateTime.Now.Year;

        return View(payrolls);
    }

    public async Task<IActionResult> Details(string id)
    {
        var payroll = await _payrollService.GetByIdAsync(id);
        if (payroll == null)
        {
            return NotFound();
        }
        return View(payroll);
    }

    public async Task<IActionResult> Create(string? employeeId)
    {
        ViewBag.Employees = await _employeeService.GetAllAsync();
        var payroll = new Payroll
        {
            PayPeriodMonth = DateTime.Now.Month,
            PayPeriodYear = DateTime.Now.Year,
            EmployeeId = employeeId ?? string.Empty
        };

        if (!string.IsNullOrEmpty(employeeId))
        {
            var employee = await _employeeService.GetByIdAsync(employeeId);
            if (employee != null)
            {
                payroll.BaseSalary = employee.Salary;
            }
        }

        return View(payroll);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Payroll payroll)
    {
        if (ModelState.IsValid)
        {
            await _payrollService.AddAsync(payroll);
            TempData["SuccessMessage"] = "Payroll record created successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(payroll);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var payroll = await _payrollService.GetByIdAsync(id);
        if (payroll == null)
        {
            return NotFound();
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(payroll);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Payroll payroll)
    {
        if (id != payroll.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _payrollService.UpdateAsync(payroll);
            TempData["SuccessMessage"] = "Payroll record updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(payroll);
    }

    public async Task<IActionResult> Delete(string id)
    {
        var payroll = await _payrollService.GetByIdAsync(id);
        if (payroll == null)
        {
            return NotFound();
        }
        return View(payroll);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _payrollService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Payroll record deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}

