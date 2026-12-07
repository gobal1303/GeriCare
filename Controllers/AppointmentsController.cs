using GeriCare.Models;
using GeriCare.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeriCare.Controllers;

public class AppointmentsController(ClinicStore store) : Controller
{
    [HttpGet]
    public IActionResult Book(int? doctorId) => View(new BookingForm { DoctorId = doctorId });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Book(BookingForm f)
    {
        if (f.DoctorId is { } id && ClinicStore.FindDoctor(id) is null) ModelState.AddModelError(nameof(f.DoctorId), "Choose a doctor.");
        if (f.LocationId is { } loc && ClinicStore.FindLocation(loc) is null) ModelState.AddModelError(nameof(f.LocationId), "Choose a hospital.");
        if (f.Department is { } dep && !ClinicStore.Departments.Contains(dep)) ModelState.AddModelError(nameof(f.Department), "Choose a department.");
        if (f.Date is { } d && (d < ClinicStore.Today || d > ClinicStore.Today.AddDays(60)))
            ModelState.AddModelError(nameof(f.Date), "Choose a date within the next 60 days.");
        if (!ModelState.IsValid) return View(f);

        var booked = store.TryBook(new Appointment
        {
            DoctorId = f.DoctorId!.Value, LocationId = f.LocationId!.Value, Department = f.Department!,
            Date = f.Date!.Value, Time = f.Time!.Value, PatientName = f.PatientName!.Trim(),
            Age = f.Age!.Value, Phone = f.Phone!, Notes = f.Notes?.Trim(),
        });
        if (booked is null)
        {
            ModelState.AddModelError(nameof(f.Time), "That time is no longer available. Please choose another.");
            return View(f);
        }
        return RedirectToAction(nameof(Confirmation), new { reference = booked.Reference });
    }

    [HttpGet]
    public IActionResult Slots(int doctorId, DateOnly date) =>
        Json(store.FreeSlots(doctorId, date).Select(t => t.ToString("HH:mm")));

    [HttpGet]
    public IActionResult Confirmation(string reference) =>
        store.Find(reference) is { } a ? View(a) : NotFound();
}
