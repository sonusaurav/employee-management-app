using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EmployeeManagementApp.Models;

public class Payroll
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Employee is required")]
    [Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [BsonIgnore]
    public Employee? Employee { get; set; }

    [Required(ErrorMessage = "Pay Period is required")]
    [Display(Name = "Pay Period Month")]
    public int PayPeriodMonth { get; set; } = DateTime.Now.Month;

    [Required(ErrorMessage = "Pay Period Year is required")]
    [Display(Name = "Pay Period Year")]
    [Range(2020, 2100, ErrorMessage = "Invalid year")]
    public int PayPeriodYear { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Base Salary is required")]
    [Range(0, 999999.99, ErrorMessage = "Base Salary must be between 0 and 999999.99")]
    [Display(Name = "Base Salary")]
    public decimal BaseSalary { get; set; }

    [Range(0, 999999.99, ErrorMessage = "Bonus must be between 0 and 999999.99")]
    [Display(Name = "Bonus")]
    public decimal Bonus { get; set; }

    [Range(0, 999999.99, ErrorMessage = "Deductions must be between 0 and 999999.99")]
    [Display(Name = "Deductions")]
    public decimal Deductions { get; set; }

    [Display(Name = "Net Pay")]
    public decimal NetPay => BaseSalary + Bonus - Deductions;

    [DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime? PaymentDate { get; set; }

    [Display(Name = "Status")]
    public string Status { get; set; } = "Pending";

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string Notes { get; set; } = string.Empty;
}

