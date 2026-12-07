using GeriCare.Api.Data; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace GeriCare.Api.Controllers;
[ApiController,Route("api/doctors")]
public class DoctorsController(AppDbContext db):ControllerBase {
 [HttpGet] public async Task<IActionResult> Get([FromQuery]string? specialty=null) =>
 Ok(await db.Doctors.Where(d=>d.IsActive && (specialty==null || d.Specialty.Contains(specialty))).ToListAsync());
}
