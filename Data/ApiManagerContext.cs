using Microsoft.EntityFrameworkCore;
using ApiManager.Models;

namespace ApiManager.Data
{
    public class ApiManagerContext : DbContext
    {
        public ApiManagerContext(DbContextOptions<ApiManagerContext> options)
            : base(options)
        {
        }

        public DbSet<ApiDefinition> ApiDefinitions { get; set; }
        public DbSet<ApiEndpoint> ApiEndpoints { get; set; }
        public DbSet<ApiParameter> ApiParameters { get; set; }
        public DbSet<ApiResponse> ApiResponses { get; set; }
        public DbSet<Developer> Developers { get; set; }
        public DbSet<ApiKey> ApiKeys { get; set; }
        public DbSet<ApiKeyPermission> ApiKeyPermissions { get; set; }
        public DbSet<ApiUsage> ApiUsages { get; set; }
        public DbSet<ApiSubscription> ApiSubscriptions { get; set; }
        public DbSet<BillingRecord> BillingRecords { get; set; }
        public DbSet<BillingLineItem> BillingLineItems { get; set; }
        public DbSet<PaymentAttempt> PaymentAttempts { get; set; }
        public DbSet<SubscriptionChange> SubscriptionChanges { get; set; }
        public DbSet<DeveloperNotification> DeveloperNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints
            modelBuilder.Entity<ApiDefinition>()
                .HasMany(a => a.Endpoints)
                .WithOne(e => e.ApiDefinition)
                .HasForeignKey(e => e.ApiDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiDefinition>()
                .HasMany(a => a.Subscriptions)
                .WithOne(s => s.ApiDefinition)
                .HasForeignKey(s => s.ApiDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiDefinition>()
                .HasMany(a => a.UsageLogs)
                .WithOne(u => u.ApiDefinition)
                .HasForeignKey(u => u.ApiDefinitionId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApiDefinition>()
                .HasMany(a => a.ApiKeys)
                .WithOne(k => k.ApiDefinition)
                .HasForeignKey(k => k.ApiDefinitionId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApiEndpoint>()
                .HasMany(e => e.Parameters)
                .WithOne(p => p.ApiEndpoint)
                .HasForeignKey(p => p.ApiEndpointId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiEndpoint>()
                .HasMany(e => e.Responses)
                .WithOne(r => r.ApiEndpoint)
                .HasForeignKey(r => r.ApiEndpointId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiEndpoint>()
                .HasMany(e => e.UsageLogs)
                .WithOne(u => u.ApiEndpoint)
                .HasForeignKey(u => u.ApiEndpointId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Developer>()
                .HasMany(d => d.ApiKeys)
                .WithOne(k => k.Developer)
                .HasForeignKey(k => k.DeveloperId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Developer>()
                .HasMany(d => d.Subscriptions)
                .WithOne(s => s.Developer)
                .HasForeignKey(s => s.DeveloperId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Developer>()
                .HasMany(d => d.UsageLogs)
                .WithOne(u => u.Developer)
                .HasForeignKey(u => u.DeveloperId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Developer>()
                .HasMany(d => d.BillingRecords)
                .WithOne(b => b.Developer)
                .HasForeignKey(b => b.DeveloperId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Developer>()
                .HasMany(d => d.Notifications)
                .WithOne(n => n.Developer)
                .HasForeignKey(n => n.DeveloperId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiKey>()
                .HasMany(k => k.UsageLogs)
                .WithOne(u => u.ApiKey)
                .HasForeignKey(u => u.ApiKeyId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApiKey>()
                .HasMany(k => k.Permissions)
                .WithOne(p => p.ApiKey)
                .HasForeignKey(p => p.ApiKeyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApiSubscription>()
                .HasMany(s => s.BillingRecords)
                .WithOne(b => b.ApiSubscription)
                .HasForeignKey(b => b.ApiSubscriptionId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApiSubscription>()
                .HasMany(s => s.Changes)
                .WithOne(c => c.ApiSubscription)
                .HasForeignKey(c => c.ApiSubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BillingRecord>()
                .HasMany(b => b.LineItems)
                .WithOne(l => l.BillingRecord)
                .HasForeignKey(l => l.BillingRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BillingRecord>()
                .HasMany(b => b.PaymentAttempts)
                .WithOne(p => p.BillingRecord)
                .HasForeignKey(p => p.BillingRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure JSON columns for .NET 7
            modelBuilder.Entity<ApiDefinition>()
                .Property(a => a.Tags)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiEndpoint>()
                .Property(e => e.Tags)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiEndpoint>()
                .Property(e => e.AllowedOrigins)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiEndpoint>()
                .Property(e => e.BlockedOrigins)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.AllowedIps)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.BlockedIps)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.AllowedReferrers)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.BlockedReferrers)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.AllowedUserAgents)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.BlockedUserAgents)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.GrantedPermissions)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiKey>()
                .Property(k => k.DeniedPermissions)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiParameter>()
                .Property(p => p.Tags)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiResponse>()
                .Property(r => r.Tags)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiResponse>()
                .Property(r => r.ContentTypes)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiResponse>()
                .Property(r => r.RequiredPermissions)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiSubscription>()
                .Property(s => s.AllowedEndpoints)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<ApiSubscription>()
                .Property(s => s.BlockedEndpoints)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<DeveloperNotification>()
                .Property(n => n.Tags)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

            // Configure indexes for performance
            modelBuilder.Entity<ApiUsage>()
                .HasIndex(u => u.Timestamp);

            modelBuilder.Entity<ApiUsage>()
                .HasIndex(u => u.DeveloperId);

            modelBuilder.Entity<ApiUsage>()
                .HasIndex(u => u.ApiDefinitionId);

            modelBuilder.Entity<ApiUsage>()
                .HasIndex(u => u.Status);

            modelBuilder.Entity<ApiUsage>()
                .HasIndex(u => u.HttpStatusCode);

            modelBuilder.Entity<ApiKey>()
                .HasIndex(k => k.Key)
                .IsUnique();

            modelBuilder.Entity<Developer>()
                .HasIndex(d => d.Email)
                .IsUnique();

            modelBuilder.Entity<BillingRecord>()
                .HasIndex(b => b.InvoiceNumber)
                .IsUnique();
        }
    }
}
