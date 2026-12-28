using Microsoft.EntityFrameworkCore;
using MyApp.Server.Models;

namespace MyApp.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, CurrentUser currentUser) : DbContext(options)
{
    private int? CurrentCompanyId => currentUser.CompanyId;

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyLogo> CompanyLogos => Set<CompanyLogo>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(company =>
        {
            company.Property(c => c.Name).HasMaxLength(150);
            company.Property(c => c.GstNumber).HasMaxLength(15);
            company.Property(c => c.Phone).HasMaxLength(10);
            company.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<CompanyLogo>(logo =>
        {
            logo.HasKey(l => l.CompanyId);
            logo.HasOne(l => l.Company).WithOne().HasForeignKey<CompanyLogo>(l => l.CompanyId);
            logo.Property(l => l.Version).HasMaxLength(32);
        });

        modelBuilder.Entity<Supplier>(supplier =>
        {
            // Global filter: Suppliers ki har query mein sirf login user ki company ka data aata hai.
            // Company ke data wali har nayi table (Item, PurchaseOrder) par bhi yahi lagana hai.
            supplier.HasQueryFilter(s => s.CompanyId == CurrentCompanyId);

            supplier.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.Restrict);
            supplier.Property(s => s.Name).HasMaxLength(150);
            supplier.Property(s => s.ContactPerson).HasMaxLength(100);
            supplier.Property(s => s.Phone).HasMaxLength(10);
            supplier.Property(s => s.Email).HasMaxLength(150);
            supplier.Property(s => s.GstNumber).HasMaxLength(15);
            supplier.Property(s => s.City).HasMaxLength(100);

            supplier.HasOne<AppUser>().WithMany().HasForeignKey(s => s.OwnerId).OnDelete(DeleteBehavior.Restrict);

            // Ek user ke paas ek naam ka supplier do baar nahi ban sakta
            supplier.HasIndex(s => new { s.OwnerId, s.Name }).IsUnique();
        });

        modelBuilder.Entity<AppUser>(user =>
        {
            user.Property(u => u.Username).HasMaxLength(50);
            user.Property(u => u.FullName).HasMaxLength(100);
            user.Property(u => u.Role).HasMaxLength(20);
            user.HasIndex(u => u.Username).IsUnique();
            user.HasOne(u => u.Company).WithMany().HasForeignKey(u => u.CompanyId).OnDelete(DeleteBehavior.Restrict);

            // Purane users migration ke baad bhi Active rahenge
            user.Property(u => u.IsActive).HasDefaultValue(true);
        });
    }
}
