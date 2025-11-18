using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EmployeeManagementApp.Models;

public class Attendance
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Employee is required")]
    [Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [BsonIgnore]
    public Employee? Employee { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime Date { get; set; } = DateTime.Today;

    [DataType(DataType.Time)]
    [Display(Name = "Check In Time")]
    public DateTime? CheckInTime { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Check Out Time")]
    public DateTime? CheckOutTime { get; set; }

    [Display(Name = "Status")]
    public string Status { get; set; } = "Present";

    [Display(Name = "Hours Worked")]
    [Range(0, 24, ErrorMessage = "Hours worked must be between 0 and 24")]
    public decimal? HoursWorked { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string Notes { get; set; } = string.Empty;
}

