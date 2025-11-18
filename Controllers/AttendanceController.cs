using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;

namespace EmployeeManagementApp.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;
    private readonly IEmployeeService _employeeService;

    public AttendanceController(IAttendanceService attendanceService, IEmployeeService employeeService)
    {
        _attendanceService = attendanceService;
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(string employeeId, DateTime? startDate, DateTime? endDate)
    {
        IEnumerable<Attendance> attendances;

        if (!string.IsNullOrEmpty(employeeId))
        {
            attendances = await _attendanceService.GetByEmployeeIdAsync(employeeId);
        }
        else if (startDate.HasValue && endDate.HasValue)
        {
            attendances = await _attendanceService.GetByDateRangeAsync(startDate.Value, endDate.Value);
        }
        else
        {
            attendances = await _attendanceService.GetAllAsync();
        }

        ViewBag.Employees = await _employeeService.GetAllAsync();
        ViewBag.SelectedEmployeeId = employeeId;
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;

        return View(attendances);
    }

    public async Task<IActionResult> Details(string id)
    {
        var attendance = await _attendanceService.GetByIdAsync(id);
        if (attendance == null)
        {
            return NotFound();
        }
        return View(attendance);
    }

    public async Task<IActionResult> Create(string? employeeId)
    {
        ViewBag.Employees = await _employeeService.GetAllAsync();
        var attendance = new Attendance
        {
            Date = DateTime.Today,
            EmployeeId = employeeId ?? string.Empty
        };
        return View(attendance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Attendance attendance)
    {
        if (ModelState.IsValid)
        {
            await _attendanceService.AddAsync(attendance);
            TempData["SuccessMessage"] = "Attendance record created successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(attendance);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var attendance = await _attendanceService.GetByIdAsync(id);
        if (attendance == null)
        {
            return NotFound();
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(attendance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Attendance attendance)
    {
        if (id != attendance.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _attendanceService.UpdateAsync(attendance);
            TempData["SuccessMessage"] = "Attendance record updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Employees = await _employeeService.GetAllAsync();
        return View(attendance);
    }

    public async Task<IActionResult> Delete(string id)
    {
        var attendance = await _attendanceService.GetByIdAsync(id);
        if (attendance == null)
        {
            return NotFound();
        }
        return View(attendance);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _attendanceService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Attendance record deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> CheckIn(string employeeId)
    {
        var todayAttendance = await _attendanceService.GetTodayAttendanceAsync(employeeId);
        
        if (todayAttendance == null)
        {
            todayAttendance = new Attendance
            {
                EmployeeId = employeeId,
                Date = DateTime.Today,
                CheckInTime = DateTime.Now,
                Status = "Present"
            };
            await _attendanceService.AddAsync(todayAttendance);
        }
        else if (!todayAttendance.CheckInTime.HasValue)
        {
            todayAttendance.CheckInTime = DateTime.Now;
            todayAttendance.Status = "Present";
            await _attendanceService.UpdateAsync(todayAttendance);
        }

        return Json(new { success = true, message = "Checked in successfully!" });
    }

    [HttpPost]
    public async Task<IActionResult> CheckOut(string employeeId)
    {
        var todayAttendance = await _attendanceService.GetTodayAttendanceAsync(employeeId);
        
        if (todayAttendance != null && todayAttendance.CheckInTime.HasValue && !todayAttendance.CheckOutTime.HasValue)
        {
            todayAttendance.CheckOutTime = DateTime.Now;
            await _attendanceService.UpdateAsync(todayAttendance);
            return Json(new { success = true, message = "Checked out successfully!" });
        }

        return Json(new { success = false, message = "No active check-in found!" });
    }
}

