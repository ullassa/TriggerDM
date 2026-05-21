namespace TriggerDM.Persistence.Data;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Persistence.Configurations;

public class TriggerDMDbContext : DbContext
{
    public TriggerDMDbContext(DbContextOptions<TriggerDMDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<User> Users { get; set; }
    public DbSet<InstagramAccount> InstagramAccounts { get; set; }
    public DbSet<Automation> Automations { get; set; }
    public DbSet<AutomationKeyword> AutomationKeywords { get; set; }
    public DbSet<DmLog> DmLogs { get; set; }
    public DbSet<WebhookEvent> WebhookEvents { get; set; }
    public DbSet<UsageTracking> UsageTrackings { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply all configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TriggerDMDbContext).Assembly);
    }
}
