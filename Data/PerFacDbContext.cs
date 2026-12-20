using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data;

public class PerFacDbContext : DbContext
{
    public PerFacDbContext(DbContextOptions<PerFacDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(d => d.Name).HasMaxLength(Department.MaxNameLength);
            entity.HasIndex(d => d.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            // Tek tablo kalıtımı: Admin ve Employee aynı Users tablosunda, Role sütunuyla ayrılır.
            entity.HasDiscriminator(u => u.Role)
                .HasValue<Admin>(UserRole.Admin)
                .HasValue<Employee>(UserRole.Employee);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

            entity.Property(u => u.Username).HasMaxLength(User.MaxUsernameLength);
            entity.Property(u => u.PasswordHash).HasMaxLength(100);
            entity.Property(u => u.FirstName).HasMaxLength(User.MaxNameLength);
            entity.Property(u => u.LastName).HasMaxLength(User.MaxNameLength);
            entity.Property(u => u.Email).HasMaxLength(User.MaxEmailLength);
            entity.Property(u => u.Phone).HasMaxLength(User.MaxPhoneLength);
            entity.Property(u => u.HireDate).HasColumnType("date");
            entity.Ignore(u => u.HasPasswordRequest); // PasswordRequestedAt'tan hesaplanır.
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Department).WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            // Tek tablo kalıtımı: izin türleri LeaveKind sütunuyla ayrılır.
            entity.HasDiscriminator(l => l.LeaveKind)
                .HasValue<AnnualLeave>(LeaveKind.Annual)
                .HasValue<SickLeave>(LeaveKind.Sick);
            entity.Property(l => l.LeaveKind).HasConversion<string>().HasMaxLength(20);

            entity.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(l => l.StartDate).HasColumnType("date");
            entity.Property(l => l.EndDate).HasColumnType("date");
            entity.Property(l => l.Reason).HasMaxLength(LeaveRequest.MaxReasonLength);
            entity.Property(l => l.AdminComment).HasMaxLength(LeaveRequest.MaxCommentLength);

            entity.HasOne(l => l.Employee).WithMany(e => e.LeaveRequests)
                .HasForeignKey(l => l.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(l => l.DecidedByAdmin).WithMany()
                .HasForeignKey(l => l.DecidedByAdminId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(d => d.DocumentType).HasConversion<string>().HasMaxLength(20);
            entity.Property(d => d.FileName).HasMaxLength(255);
            entity.Property(d => d.StoredPath).HasMaxLength(500);

            entity.HasOne(d => d.Employee).WithMany(e => e.Documents)
                .HasForeignKey(d => d.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(d => d.LeaveRequest).WithOne(l => l.Document)
                .HasForeignKey<Document>(d => d.LeaveRequestId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(l => l.Action).HasConversion<string>().HasMaxLength(30);
            entity.Property(l => l.Target).HasMaxLength(AuditLog.MaxTargetLength);
            entity.Property(l => l.Description).HasMaxLength(AuditLog.MaxDescriptionLength);
            entity.HasIndex(l => l.OccurredAt); // Ekran her zaman tarih aralığıyla sorgular.

            entity.HasOne(l => l.User).WithMany()
                .HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
