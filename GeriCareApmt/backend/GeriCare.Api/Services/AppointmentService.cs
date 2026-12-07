using GeriCare.Api.Data;
using GeriCare.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace GeriCare.Api.Services;
public class AppointmentService(AppDbContext db)
{
    public async Task<bool> IsAvailable(int doctorId, DateTime startsAt) =>
        !await db.Appointments.AnyAsync(a => a.DoctorId == doctorId && a.StartsAt == startsAt && a.Status != "Cancelled");
}
public interface IChatAssistant { Task<string> Reply(string userId, string message); }
public class DemoChatAssistant(AppDbContext db, AppointmentService availability) : IChatAssistant
{
    public async Task<string> Reply(string userId, string message)
    {
        var q = message.ToLowerInvariant();
        if (q.Contains("doctor") || q.Contains("available") || q.Contains("availability"))
        {
            var doctors = await db.Doctors.Where(d => d.IsActive).Select(d => new { d.Name, d.Specialty, d.Location }).ToListAsync();
            return "Here are our currently listed specialists: " + string.Join("; ", doctors.Select(d => $"{d.Name} ({d.Specialty}) – {d.Location}")) + ". Ask for a date and preferred doctor to check appointment slots.";
        }
        if (q.Contains("status") || q.Contains("appointment"))
        {
            var items = await db.Appointments.Where(a => a.PatientId == userId).OrderByDescending(a => a.StartsAt).Take(5).ToListAsync();
            return items.Count == 0 ? "I could not find appointments on your signed-in account. You can book a new appointment or contact the care team." :
                "Your recent appointments: " + string.Join("; ", items.Select(a => $"#{a.Id}: {a.StartsAt:g}, {a.Status}"));
        }
        if (q.Contains("book"))
            return "I can help you book. Please choose a specialty, doctor, hospital location and preferred date/time. I will show available slots before asking you to confirm.";
        return "Welcome to GERI Care. I can help check appointment status, find specialists, explore availability and guide you through booking. For emergencies, call your local emergency number or contact the hospital directly.";
    }
}
