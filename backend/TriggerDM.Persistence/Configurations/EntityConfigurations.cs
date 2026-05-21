namespace TriggerDM.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TriggerDM.Core.Entities;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.ProfileImageUrl)
            .HasMaxLength(500);
        
        builder.HasIndex(u => u.Email)
            .IsUnique();
        
        // Relationships
        builder.HasMany(u => u.InstagramAccounts)
            .WithOne(ia => ia.User)
            .HasForeignKey(ia => ia.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(u => u.Automations)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(u => u.UsageTrackings)
            .WithOne(ut => ut.User)
            .HasForeignKey(ut => ut.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(u => u.Subscription)
            .WithMany(s => s.Users)
            .HasForeignKey(u => u.SubscriptionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class InstagramAccountConfiguration : IEntityTypeConfiguration<InstagramAccount>
{
    public void Configure(EntityTypeBuilder<InstagramAccount> builder)
    {
        builder.HasKey(ia => ia.Id);
        
        builder.Property(ia => ia.InstagramUserId)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(ia => ia.Username)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(ia => ia.DisplayName)
            .HasMaxLength(200);
        
        builder.Property(ia => ia.AccessToken)
            .IsRequired()
            .HasMaxLength(1000);
        
        builder.Property(ia => ia.RefreshToken)
            .HasMaxLength(1000);
        
        builder.HasIndex(ia => ia.InstagramUserId)
            .IsUnique();
        
        // Relationships
        builder.HasMany(ia => ia.Automations)
            .WithOne(a => a.InstagramAccount)
            .HasForeignKey(a => a.InstagramAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AutomationConfiguration : IEntityTypeConfiguration<Automation>
{
    public void Configure(EntityTypeBuilder<Automation> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(a => a.Description)
            .HasMaxLength(1000);
        
        builder.Property(a => a.AutoReplyMessage)
            .IsRequired()
            .HasMaxLength(5000);
        
        builder.Property(a => a.OptionalLink)
            .HasMaxLength(500);
        
        builder.HasIndex(a => new { a.UserId, a.InstagramAccountId });
        
        // Relationships
        builder.HasMany(a => a.Keywords)
            .WithOne(k => k.Automation)
            .HasForeignKey(k => k.AutomationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(a => a.DmLogs)
            .WithOne(d => d.Automation)
            .HasForeignKey(d => d.AutomationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AutomationKeywordConfiguration : IEntityTypeConfiguration<AutomationKeyword>
{
    public void Configure(EntityTypeBuilder<AutomationKeyword> builder)
    {
        builder.HasKey(k => k.Id);
        
        builder.Property(k => k.Keyword)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.HasIndex(k => new { k.AutomationId, k.Keyword })
            .IsUnique();
    }
}

public class DmLogConfiguration : IEntityTypeConfiguration<DmLog>
{
    public void Configure(EntityTypeBuilder<DmLog> builder)
    {
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.InstaUserIdFrom)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(d => d.InstaUsernameFrom)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(d => d.MessageSent)
            .IsRequired()
            .HasMaxLength(5000);
        
        builder.Property(d => d.ErrorMessage)
            .HasMaxLength(1000);
        
        builder.HasIndex(d => new { d.UserId, d.SentAt });
        builder.HasIndex(d => new { d.AutomationId, d.SentAt });
    }
}

public class WebhookEventConfiguration : IEntityTypeConfiguration<WebhookEvent>
{
    public void Configure(EntityTypeBuilder<WebhookEvent> builder)
    {
        builder.HasKey(w => w.Id);
        
        builder.Property(w => w.EventType)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(w => w.PayloadJson)
            .IsRequired();
        
        builder.HasIndex(w => new { w.UserId, w.ReceivedAt });
    }
}

public class UsageTrackingConfiguration : IEntityTypeConfiguration<UsageTracking>
{
    public void Configure(EntityTypeBuilder<UsageTracking> builder)
    {
        builder.HasKey(u => u.Id);
        
        builder.HasIndex(u => u.UserId)
            .IsUnique();
    }
}

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.PlanName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(s => s.RazorpayPlanId)
            .HasMaxLength(100);
        
        builder.HasIndex(s => s.PlanName)
            .IsUnique();
        
        builder.HasMany(s => s.Payments)
            .WithOne(p => p.Subscription)
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.RazorpayOrderId)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(p => p.RazorpayPaymentId)
            .HasMaxLength(100);
        
        builder.Property(p => p.Currency)
            .IsRequired()
            .HasMaxLength(10);
        
        builder.Property(p => p.Status)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.HasIndex(p => p.RazorpayOrderId)
            .IsUnique();
    }
}
