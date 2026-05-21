// Seed data script for initial database setup
// Run with: dotnet run -- --seed

using TriggerDM.Core.Entities;
using TriggerDM.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace TriggerDM.API;

public class DataSeeder
{
    public static async Task SeedDataAsync(TriggerDMDbContext context)
    {
        try
        {
            // Seed Subscriptions
            if (!context.Subscriptions.Any())
            {
                var subscriptions = new List<Subscription>
                {
                    new Subscription
                    {
                        Id = Guid.NewGuid(),
                        PlanName = "Starter",
                        MaxDmsPerMonth = 500,
                        MaxAutomations = 3,
                        PriceInPaise = 29900,
                        IsActive = true,
                        RazorpayPlanId = "plan_starter_001",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Subscription
                    {
                        Id = Guid.NewGuid(),
                        PlanName = "Pro",
                        MaxDmsPerMonth = 5000,
                        MaxAutomations = 20,
                        PriceInPaise = 99900,
                        IsActive = true,
                        RazorpayPlanId = "plan_pro_001",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Subscription
                    {
                        Id = Guid.NewGuid(),
                        PlanName = "Enterprise",
                        MaxDmsPerMonth = 50000,
                        MaxAutomations = 100,
                        PriceInPaise = 299900,
                        IsActive = true,
                        RazorpayPlanId = "plan_enterprise_001",
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Subscriptions.AddRangeAsync(subscriptions);
                await context.SaveChangesAsync();
                Console.WriteLine("✓ Subscriptions seeded successfully");
            }

            // Seed Demo User
            var starterPlan = await context.Subscriptions.FirstOrDefaultAsync(s => s.PlanName == "Starter");
            
            if (starterPlan != null && !context.Users.Any(u => u.Email == "demo@triggerdm.app"))
            {
                var demoUser = new User
                {
                    Id = Guid.NewGuid(),
                    Email = "demo@triggerdm.app",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo@123456"),
                    FirstName = "Demo",
                    LastName = "User",
                    IsEmailVerified = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    SubscriptionId = starterPlan.Id
                };

                await context.Users.AddAsync(demoUser);
                await context.SaveChangesAsync();
                Console.WriteLine("✓ Demo user seeded successfully");
            }

            Console.WriteLine("✓ All seed data applied successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error seeding data: {ex.Message}");
            throw;
        }
    }
}
