using GeriCare.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace GeriCare.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<MemberSubscription> MemberSubscriptions => Set<MemberSubscription>();
    protected override void OnModelCreating(ModelBuilder b) {
        base.OnModelCreating(b);
        b.Entity<SubscriptionPlan>().HasData(
            new SubscriptionPlan { Id=1, Name="Care Essential", Description="Annual member support and priority appointment assistance.", PriceInr=2999, DurationMonths=12 },
            new SubscriptionPlan { Id=2, Name="Care Plus", Description="Enhanced family coordination and preventive-care reminders.", PriceInr=5999, DurationMonths=12 },
            new SubscriptionPlan { Id=3, Name="Care Premium", Description="Premium care coordination and dedicated assistance.", PriceInr=9999, DurationMonths=12 });
        b.Entity<Doctor>().HasData(
            new Doctor { Id=1, Name="Dr. Meera Krishnan", Specialty="Geriatric Medicine", Location="T. Nagar, Chennai" },
            new Doctor { Id=2, Name="Dr. Arvind Raman", Specialty="Geriatric Cardiology", Location="Adambakkam, Chennai" },
            new Doctor { Id=3, Name="Dr. Nisha Varadarajan", Specialty="Neurology", Location="T. Nagar, Chennai" },
            new Doctor { Id=4, Name="Dr. Karthik Subramanian", Specialty="Orthopaedics", Location="Adambakkam, Chennai" });
    }
}
