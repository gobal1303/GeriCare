using System.ComponentModel.DataAnnotations;

namespace GeriCare.Models;

public record Doctor(int Id, string Name, string Title);
public record Location(int Id, string Name, string Address);

public class Appointment
{
    public string Reference { get; set; } = "";
    public int DoctorId { get; set; }
    public int LocationId { get; set; }
    public string Department { get; set; } = "";
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public string PatientName { get; set; } = "";
    public int Age { get; set; }
    public string Phone { get; set; } = "";
    public string? Notes { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public class BookingForm
{
    [Required(ErrorMessage = "Choose a hospital.")] public int? LocationId { get; set; }
    [Required(ErrorMessage = "Choose a department.")] public string? Department { get; set; }
    [Required(ErrorMessage = "Choose a doctor.")] public int? DoctorId { get; set; }
    [Required(ErrorMessage = "Choose a date.")] public DateOnly? Date { get; set; }
    [Required(ErrorMessage = "Choose a time.")] public TimeOnly? Time { get; set; }
    [Required(ErrorMessage = "Enter the patient's name."), StringLength(80)] public string? PatientName { get; set; }
    [Required(ErrorMessage = "Enter the patient's age."), Range(1, 120, ErrorMessage = "Enter an age between 1 and 120.")] public int? Age { get; set; }
    [Required(ErrorMessage = "Enter a mobile number."), RegularExpression(@"^(\+91)?[6-9]\d{9}$", ErrorMessage = "Enter a 10-digit Indian mobile number.")] public string? Phone { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
}
