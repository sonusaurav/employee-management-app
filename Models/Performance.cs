using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EmployeeManagementApp.Models;

public class Performance
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Employee is required")]
    [Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [BsonIgnore]
    public Employee? Employee { get; set; }

    [Required(ErrorMessage = "Review Date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Review Date")]
    public DateTime ReviewDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Review Period is required")]
    [StringLength(100, ErrorMessage = "Review Period cannot exceed 100 characters")]
    [Display(Name = "Review Period")]
    public string ReviewPeriod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Overall Rating is required")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    [Display(Name = "Overall Rating")]
    public int OverallRating { get; set; }

    [StringLength(1000, ErrorMessage = "Goals cannot exceed 1000 characters")]
    [Display(Name = "Goals")]
    public string Goals { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Achievements cannot exceed 1000 characters")]
    [Display(Name = "Achievements")]
    public string Achievements { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Feedback cannot exceed 2000 characters")]
    [Display(Name = "Manager Feedback")]
    public string ManagerFeedback { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Comments cannot exceed 2000 characters")]
    [Display(Name = "Employee Comments")]
    public string EmployeeComments { get; set; } = string.Empty;

    [Display(Name = "Status")]
    public string Status { get; set; } = "Draft";
}

