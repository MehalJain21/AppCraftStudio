using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Invite> Invites => Set<Invite>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<AppTable> AppTables => Set<AppTable>();
    public DbSet<AppField> AppFields => Set<AppField>();
    public DbSet<AppLink> AppLinks => Set<AppLink>();
    public DbSet<AppPage> AppPages => Set<AppPage>();
    public DbSet<AppVersion> AppVersions => Set<AppVersion>();

        public DbSet<AppRow> AppRows => Set<AppRow>();

    public DbSet<PublishFailure> PublishFailures => Set<PublishFailure>();

        public DbSet<AppAction> AppActions => Set<AppAction>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(u => u.Email).IsUnique();

        model.Entity<TeamMember>(e =>
        {
            e.HasKey(m => new { m.TeamId, m.UserId });
            e.HasOne<Team>().WithMany().HasForeignKey(m => m.TeamId);
            e.HasOne<User>().WithMany().HasForeignKey(m => m.UserId);
        });

        model.Entity<Invite>().HasOne<Team>().WithMany().HasForeignKey(i => i.TeamId);

        model.Entity<RefreshToken>().HasOne<User>().WithMany().HasForeignKey(t => t.UserId);

        model.Entity<Project>(e =>
        {
            e.HasOne<Team>().WithMany().HasForeignKey(p => p.TeamId);
            e.HasOne<User>().WithMany().HasForeignKey(p => p.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<AppTable>(e =>
        {
            e.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId);
            e.HasMany(t => t.Fields).WithOne().HasForeignKey(f => f.TableId);
            e.HasIndex(t => new { t.ProjectId, t.Name }).IsUnique();
        });

        model.Entity<AppField>().HasIndex(f => new { f.TableId, f.Name }).IsUnique();

        model.Entity<AppLink>(e =>
        {
            e.HasOne<AppTable>().WithMany().HasForeignKey(l => l.FromTableId);
            e.HasOne<AppTable>().WithMany().HasForeignKey(l => l.ToTableId);
        });

        model.Entity<AppPage>(e =>
        {
            e.HasOne<Project>().WithMany().HasForeignKey(p => p.ProjectId);
            e.HasIndex(p => new { p.ProjectId, p.Name }).IsUnique();
            e.Property(p => p.Layout).HasColumnType("jsonb");
        });

                model.Entity<AppVersion>(e =>
        {
            e.HasOne<Project>().WithMany().HasForeignKey(v => v.ProjectId);
            e.HasIndex(v => new { v.ProjectId, v.Number }).IsUnique();
            e.Property(v => v.Snapshot).HasColumnType("jsonb");
        });

                model.Entity<AppAction>(e =>
        {
            e.HasOne<Project>().WithMany().HasForeignKey(a => a.ProjectId);
            e.Property(a => a.Fields).HasColumnType("jsonb");
        });

      model.Entity<PublishFailure>(e =>
{
    e.HasOne<Project>().WithMany().HasForeignKey(f => f.ProjectId);
});

        model.Entity<AppRow>(e =>
        {
            e.HasOne<Project>().WithMany().HasForeignKey(r => r.ProjectId);
            e.HasIndex(r => new { r.ProjectId, r.TableName });
            e.Property(r => r.Data).HasColumnType("jsonb");
        });
    }
}