using Microsoft.EntityFrameworkCore;
using MyApp.Server.Models;

namespace MyApp.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, CurrentUser currentUser) : DbContext(options)
{
    private int? CurrentCompanyId => currentUser.CompanyId;

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyLogo> CompanyLogos => Set<CompanyLogo>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(company =>
        {
            company.Property(c => c.Name).HasMaxLength(150);
            company.Property(c => c.GstNumber).HasMaxLength(15);
            company.Property(c => c.Phone).HasMaxLength(10);
            company.HasIndex(c => c.Name).IsUnique();
            company.Property(c => c.OrderPrefix).HasMaxLength(15).HasDefaultValue("PO-");
            company.Property(c => c.OrderSuffix).HasMaxLength(15).HasDefaultValue("");
            company.Property(c => c.OrderDigits).HasDefaultValue(4);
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

        modelBuilder.Entity<Item>(item =>
        {
            item.HasQueryFilter(i => i.CompanyId == CurrentCompanyId);

            item.HasOne<Company>().WithMany().HasForeignKey(i => i.CompanyId).OnDelete(DeleteBehavior.Restrict);
            item.Property(i => i.Code).HasMaxLength(30);
            item.Property(i => i.Name).HasMaxLength(150);
            item.Property(i => i.Unit).HasMaxLength(10);
            item.Property(i => i.Rate).HasPrecision(18, 2);
            item.Property(i => i.GstPercent).HasPrecision(5, 2);

            // Item code company ke andar unique hai. Do companies ek hi code rakh sakti hain.
            item.HasIndex(i => new { i.CompanyId, i.Code }).IsUnique();
        });

        modelBuilder.Entity<Unit>(unit =>
        {
            unit.HasQueryFilter(u => u.CompanyId == CurrentCompanyId);

            unit.HasOne<Company>().WithMany().HasForeignKey(u => u.CompanyId).OnDelete(DeleteBehavior.Restrict);
            unit.Property(u => u.Name).HasMaxLength(10);
            unit.HasIndex(u => new { u.CompanyId, u.Name }).IsUnique();
        });

        modelBuilder.Entity<PurchaseOrder>(order =>
        {
            order.HasQueryFilter(p => p.CompanyId == CurrentCompanyId);

            order.HasOne<Company>().WithMany().HasForeignKey(p => p.CompanyId).OnDelete(DeleteBehavior.Restrict);
            order.HasOne<Supplier>().WithMany().HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
            order.HasOne<AppUser>().WithMany().HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Restrict);
            order.HasOne<AppUser>().WithMany().HasForeignKey(p => p.CurrentApproverId).OnDelete(DeleteBehavior.Restrict);

            // PO delete ho to uski lines aur approvals bhi
            order.HasMany(p => p.Lines).WithOne().HasForeignKey(l => l.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
            order.HasMany(p => p.Approvals).WithOne().HasForeignKey(a => a.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);

            order.Property(p => p.Notes).HasMaxLength(500);
            order.Property(p => p.SubTotal).HasPrecision(18, 2);
            order.Property(p => p.GstTotal).HasPrecision(18, 2);
            order.Property(p => p.Total).HasPrecision(18, 2);
            order.Property(p => p.Code).HasMaxLength(40);
            order.HasIndex(p => new { p.CompanyId, p.Code }).IsUnique();
        });

        modelBuilder.Entity<PurchaseOrderLine>(line =>
        {
            line.HasOne<Item>().WithMany().HasForeignKey(l => l.ItemId).OnDelete(DeleteBehavior.Restrict);
            line.Property(l => l.ItemCode).HasMaxLength(30);
            line.Property(l => l.ItemName).HasMaxLength(150);
            line.Property(l => l.Unit).HasMaxLength(10);
            line.Property(l => l.Quantity).HasPrecision(18, 3);
            line.Property(l => l.Rate).HasPrecision(18, 2);
            line.Property(l => l.GstPercent).HasPrecision(5, 2);
            line.Property(l => l.Amount).HasPrecision(18, 2);
            line.Property(l => l.GstAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<PurchaseOrderApproval>(approval =>
        {
            approval.HasOne<AppUser>().WithMany().HasForeignKey(a => a.ApproverId).OnDelete(DeleteBehavior.Restrict);
            approval.Property(a => a.Comment).HasMaxLength(200);
        });

        modelBuilder.Entity<ApprovalStep>(step =>
        {
            step.HasQueryFilter(s => s.CompanyId == CurrentCompanyId);
            step.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.Restrict);
            step.HasOne<AppUser>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Notification>(notification =>
        {
            notification.HasQueryFilter(n => n.CompanyId == CurrentCompanyId);
            notification.HasOne<Company>().WithMany().HasForeignKey(n => n.CompanyId).OnDelete(DeleteBehavior.Restrict);
            notification.HasOne<AppUser>().WithMany().HasForeignKey(n => n.RecipientId).OnDelete(DeleteBehavior.Restrict);
            notification.HasOne<AppUser>().WithMany().HasForeignKey(n => n.ActorId).OnDelete(DeleteBehavior.Restrict);

            // PO delete ho to uski notifications bhi
            notification.HasOne(n => n.PurchaseOrder).WithMany().HasForeignKey(n => n.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);

            notification.Property(n => n.Reason).HasMaxLength(200);
            notification.HasIndex(n => new { n.RecipientId, n.Id });
        });

        modelBuilder.Entity<NotificationTemplate>(template =>
        {
            template.HasQueryFilter(t => t.CompanyId == CurrentCompanyId);
            template.HasOne<Company>().WithMany().HasForeignKey(t => t.CompanyId).OnDelete(DeleteBehavior.Restrict);
            template.Property(t => t.Text).HasMaxLength(200);
            template.HasIndex(t => new { t.CompanyId, t.Event }).IsUnique();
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
            user.Property(u => u.CanUseItems).HasDefaultValue(true);
            user.Property(u => u.Theme).HasMaxLength(20);
        });
    }
}
