using GeriCare.Api.Data; using GeriCare.Api.Models; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace GeriCare.Api.Controllers;
[ApiController,Route("api/subscriptions")]
public class SubscriptionsController(AppDbContext db):ControllerBase {
 [HttpGet("plans")] public async Task<IActionResult> Plans()=>Ok(await db.SubscriptionPlans.ToListAsync());
 public record SubscribeDto(string UserId,int PlanId);
 [HttpPost] public async Task<IActionResult> Subscribe(SubscribeDto dto) {
   var plan=await db.SubscriptionPlans.FindAsync(dto.PlanId); if(plan is null)return NotFound();
   var s=new MemberSubscription { UserId=dto.UserId,PlanId=plan.Id,StartsAt=DateTime.UtcNow,EndsAt=DateTime.UtcNow.AddMonths(plan.DurationMonths),Status="PendingPayment" };
   db.MemberSubscriptions.Add(s); await db.SaveChangesAsync();
   return Ok(new { subscriptionId=s.Id,status=s.Status,message="Subscription created. Complete payment through the configured payment provider." });
 }
}
