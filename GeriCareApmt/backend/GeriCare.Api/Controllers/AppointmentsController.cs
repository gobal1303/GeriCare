using GeriCare.Api.Data; using GeriCare.Api.Models; using GeriCare.Api.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace GeriCare.Api.Controllers;
[ApiController,Route("api/appointments")]
public class AppointmentsController(AppDbContext db, AppointmentService service):ControllerBase {
 public record BookingDto(int DoctorId,DateTime StartsAt,string? Reason,string PatientId);
 [HttpGet("availability")] public async Task<IActionResult> Availability(int doctorId,DateTime date) {
   var slots=Enumerable.Range(9,9).Select(h=>new DateTime(date.Year,date.Month,date.Day,h,0,0,DateTimeKind.Local)).ToList();
   var result=new List<object>(); foreach(var s in slots) result.Add(new { startsAt=s, available=await service.IsAvailable(doctorId,s) });
   return Ok(result);
 }
 [HttpPost] public async Task<IActionResult> Book(BookingDto dto) {
   if(dto.StartsAt<=DateTime.Now) return BadRequest(new { message="Choose a future appointment time." });
   if(!await db.Doctors.AnyAsync(d=>d.Id==dto.DoctorId && d.IsActive)) return NotFound(new {message="Doctor not found."});
   if(!await service.IsAvailable(dto.DoctorId,dto.StartsAt)) return Conflict(new {message="This slot is no longer available."});
   var appt=new Appointment { PatientId=dto.PatientId,DoctorId=dto.DoctorId,StartsAt=dto.StartsAt,Reason=dto.Reason,Status="Confirmed" };
   db.Appointments.Add(appt); await db.SaveChangesAsync(); return Created($"/api/appointments/{appt.Id}",appt);
 }
 [HttpGet("mine")] public async Task<IActionResult> Mine([FromQuery]string patientId) =>
 Ok(await db.Appointments.Where(a=>a.PatientId==patientId).OrderByDescending(a=>a.StartsAt).ToListAsync());
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id,[FromQuery]string patientId) {
   var a=await db.Appointments.FirstOrDefaultAsync(x=>x.Id==id && x.PatientId==patientId);
   return a is null?NotFound():Ok(a);
 }
}
