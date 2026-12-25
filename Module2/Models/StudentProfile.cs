using System.ComponentModel.DataAnnotations;
namespace Module2.Models;

public class StudentProfile
{
    public int UserId { get; set; }
    public string StudentName { get; set; } = "";
    [Required, StringLength(100)] public string FatherName { get; set; } = "";
    [Required, RegularExpression(@"\d{5}-\d{7}-\d", ErrorMessage = "CNIC format: 12345-1234567-1")]
    public string Cnic { get; set; } = "";
    [Required, StringLength(250)] public string Address { get; set; } = "";
    [Required, StringLength(150)] public string Institution { get; set; } = "";
    [Required, StringLength(100)] public string Degree { get; set; } = "";
    [Range(1, 12)] public int Semester { get; set; }
    [Range(0, 4)] public decimal Cgpa { get; set; }
    [Range(0, 100)] public decimal Attendance { get; set; }
    [Range(0, 100000000)] public decimal FamilyIncome { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Remarks { get; set; }
    public bool IsVerified => Status == "Approved";
}
