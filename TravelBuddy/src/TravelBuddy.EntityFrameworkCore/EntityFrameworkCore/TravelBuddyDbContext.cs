using Microsoft.EntityFrameworkCore;
using TravelBuddy.Destinations;
using TravelBuddy.Notifications;
using TravelBuddy.Metricas;
using TravelBuddy.TravelExperiences;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.ObjectExtending;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Volo.Abp.Users.EntityFrameworkCore;
using TravelBuddy.Califications;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.Metricas.Events;

namespace TravelBuddy.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class TravelBuddyDbContext :
    AbpDbContext<TravelBuddyDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Calification> Califications { get; set; }

    public DbSet<FavDestination> FavDestinations { get; set; }

    public DbSet<TravelExperience> TravelExperiences { get; set; }

    public DbSet<TravelExperienceImage> TravelExperienceImages { get; set; }

    public DbSet<KeyWord> KeyWords { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public DbSet<NotificationUser> NotificationUsers { get; set; }

    public DbSet<DestinationApiSearchMetrica> DestinationApiSearchMetricas { get; set; }

    public DbSet<EventsApiSearchMetrica> EventsApiSearchMetricas { get; set; }

    public DbSet<SearchCityRequest> SearchCityRequests { get; set; }

    public DbSet<SearchEventRequest> SearchEventRequests { get; set; }
    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public TravelBuddyDbContext(DbContextOptions<TravelBuddyDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        builder.Entity<Destination>(d =>
        {
            d.ToTable(TravelBuddyConsts.DbTablePrefix + "Destinations", TravelBuddyConsts.DbSchema);
            d.ConfigureByConvention();

            d.Property(d => d.Name).IsRequired();
            d.Property(d => d.Population).IsRequired();
            d.Property(d => d.Country).IsRequired();
            d.Property(d => d.Image).IsRequired();
            d.Property(d => d.ApiId).IsRequired();

            d.OwnsOne(d => d.Coordinates, coord =>
            {
                coord.Property(c => c.Latitude)
                    .HasColumnName("Latitude")
                    .IsRequired();

                coord.Property(c => c.Longitude)
                    .HasColumnName("Longitude")
                    .IsRequired();
            });
        });

        builder.Entity<TravelExperience>(t =>
        {
            t.ToTable(TravelBuddyConsts.DbTablePrefix + "TravelExperiences", TravelBuddyConsts.DbSchema);
            t.ConfigureByConvention();

            t.Property(t => t.Comment)
                .HasMaxLength(2200);
            t.Property(t => t.Appreciation)
                .IsRequired();

            t.HasOne<Destination>()
                .WithMany()
                .HasForeignKey(t => t.DestinationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            t.HasMany(t => t.Images)
                .WithOne()
                .HasForeignKey(i => i.TravelExperienceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            t.HasMany(t => t.KeyWords)
                .WithOne()
                .HasForeignKey(i => i.TravelExperienceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TravelExperienceImage>(i =>
        {
            i.ToTable(TravelBuddyConsts.DbTablePrefix + "TravelExperienceImages", TravelBuddyConsts.DbSchema);
            i.ConfigureByConvention();

            i.Property(i => i.ImageUrl)
                .IsRequired();
        });

        builder.Entity<KeyWord>(k =>
        {
            k.ToTable(TravelBuddyConsts.DbTablePrefix + "KeyWords", TravelBuddyConsts.DbSchema);
            k.ConfigureByConvention();

            k.Property(k => k.Word)
                .IsRequired();
        });

        builder.Entity<Calification>(c =>
        {
            c.ToTable(TravelBuddyConsts.DbTablePrefix + "Califications", TravelBuddyConsts.DbSchema);
            c.ConfigureByConvention();

            c.Property(c => c.Rating).IsRequired();
            c.Property(c => c.Comment).HasMaxLength(255);

            c.HasOne<Destination>()
                .WithMany()
                .HasForeignKey(c => c.DestinationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<FavDestination>(f =>
        {
            f.ToTable(TravelBuddyConsts.DbTablePrefix + "FavDestinations", TravelBuddyConsts.DbSchema);
            f.ConfigureByConvention();

            f.HasOne<Destination>()
                .WithMany()
                .HasForeignKey(f => f.DestinationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Notification>(n =>
        {
            n.ToTable(TravelBuddyConsts.DbTablePrefix + "Notifications", TravelBuddyConsts.DbSchema);
            n.ConfigureByConvention();

            n.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            n.Property(x => x.Message)
                .IsRequired();

            n.HasMany(n => n.NotificationUsers)
                .WithOne()
                .HasForeignKey(n => n.NotificationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            n.HasOne<Destination>()
                .WithMany()
                .HasForeignKey(n => n.DestinationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<NotificationUser>(b =>
        {
            b.ToTable(TravelBuddyConsts.DbTablePrefix + "NotificationUsers", TravelBuddyConsts.DbSchema);
            b.ConfigureByConvention();

            b.HasKey(x => new { x.UserId, x.NotificationId });

            b.Property(x => x.IsRead)
                .IsRequired();

            b.HasOne<Notification>()
                .WithMany(n => n.NotificationUsers)
                .HasForeignKey(x => x.NotificationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DestinationApiSearchMetrica>(m =>
        {
            m.ToTable(TravelBuddyConsts.DbTablePrefix + "DestinationApiSearchMetricas", TravelBuddyConsts.DbSchema);
            m.ConfigureByConvention();

            m.Property(m => m.ResponseTimeMs).IsRequired();
            m.Property(m => m.IsSuccess).IsRequired();

            m.HasOne<SearchCityRequest>()
                .WithMany()
                .HasForeignKey(m => m.SearchCityRequestId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EventsApiSearchMetrica>(m =>
        {
            m.ToTable(TravelBuddyConsts.DbTablePrefix + "EventsApiSearchMetricas", TravelBuddyConsts.DbSchema);
            m.ConfigureByConvention();

            m.Property(m => m.ResponseTimeMs).IsRequired();
            m.Property(m => m.IsSuccess).IsRequired();

            m.HasOne<SearchEventRequest>()
                .WithMany()
                .HasForeignKey(m => m.SearchEventRequestId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SearchEventRequest>(s =>
        {
            s.ToTable(TravelBuddyConsts.DbTablePrefix + "SearchEventsRequests", TravelBuddyConsts.DbSchema);
            s.Property(s => s.Latitude).IsRequired();
            s.Property(s => s.Longitude).IsRequired();
            s.ConfigureByConvention();
        });

        builder.Entity<SearchCityRequest>(s =>
        {
            s.ToTable(TravelBuddyConsts.DbTablePrefix + "SearchCityRequests", TravelBuddyConsts.DbSchema);
            s.ConfigureByConvention();
        });
    }
}
