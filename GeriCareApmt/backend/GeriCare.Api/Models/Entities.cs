using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GeriCare.Api.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(120)] public string FullName { get; set; } = "";
    public DateOnly? DateOfBirth { get; set; }
    [MaxLength(30)] public string? PreferredLanguage { get; set; }
}
public class Doctor
{
    public int Id { get; set; }
    [MaxLength(120)] public string Name { get; set; } = "";
    [MaxLength(100)] public string Specialty { get; set; } = "";
    [MaxLength(120)] public string Location { get; set; } = "T. Nagar, Chennai";
    public int ConsultationMinutes { get; set; } = 20;
    public bool IsActive { get; set; } = true;
}
public class Appointment
{
    public int Id { get; set; }
    public string PatientId { get; set; } = "";
    public int DoctorId { get; set; }
    public DateTime StartsAt { get; set; }
    [MaxLength(30)] public string Status { get; set; } = "Requested";
    [MaxLength(500)] public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class SubscriptionPlan
{
    public int Id { get; set; }
    [MaxLength(80)] public string Name { get; set; } = "";
    [MaxLength(500)] public string Description { get; set; } = "";
    public decimal PriceInr { get; set; }
    public int DurationMonths { get; set; } = 12;
}
public class MemberSubscription
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int PlanId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    [MaxLength(30)] public string Status { get; set; } = "PendingPayment";
    [MaxLength(100)] public string? PaymentReference { get; set; }
}
