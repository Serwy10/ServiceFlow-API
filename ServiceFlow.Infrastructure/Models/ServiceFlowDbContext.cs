using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ServiceFlow.Infrastructure.Models;

public partial class ServiceFlowDbContext : DbContext
{
    public ServiceFlowDbContext(DbContextOptions<ServiceFlowDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Estimate> Estimates { get; set; }

    public virtual DbSet<EstimatePart> EstimateParts { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<RequestService> RequestServices { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ServiceType> ServiceTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCA2CE56FA9C");

            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.AssignedByEmployeeId).HasColumnName("assignedByEmployeeID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("createdAT");
            entity.Property(e => e.ServiceRequestId).HasColumnName("serviceRequestID");
            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1)
                .HasColumnName("status");
            entity.Property(e => e.TechnicanId).HasColumnName("TechnicanID");
            entity.Property(e => e.VisitFee)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("visitFee");

            entity.HasOne(d => d.AssignedByEmployee).WithMany(p => p.AppointmentAssignedByEmployees)
                .HasForeignKey(d => d.AssignedByEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__assig__59FA5E80");

            entity.HasOne(d => d.ServiceRequest).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ServiceRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__servi__59063A47");

            entity.HasOne(d => d.Technican).WithMany(p => p.AppointmentTechnicans)
                .HasForeignKey(d => d.TechnicanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Techn__5AEE82B9");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK__Customer__AA2FFB85C18A4D59");

            entity.Property(e => e.PersonId)
                .ValueGeneratedNever()
                .HasColumnName("PersonID");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Person).WithOne(p => p.Customer)
                .HasForeignKey<Customer>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Customers_People");
        });

        modelBuilder.Entity<Estimate>(entity =>
        {
            entity.HasKey(e => e.EstimateId).HasName("PK__Estimate__ABEBF4D5375E88EA");

            entity.HasIndex(e => e.AppointmentId, "UX_Estimates_Approved")
                .IsUnique()
                .HasFilter("([status]=(2))");

            entity.HasIndex(e => e.AppointmentId, "ux_Estimate_status")
                .IsUnique()
                .HasFilter("([status]=(1))");

            entity.Property(e => e.EstimateId).HasColumnName("EstimateID");
            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("createdAT");
            entity.Property(e => e.Diagnosis).HasMaxLength(2000);
            entity.Property(e => e.LaborCost)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("laborCost");
            entity.Property(e => e.RespondedAt).HasColumnName("RespondedAT");
            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1)
                .HasColumnName("status");

            entity.HasOne(d => d.Appointment).WithOne(p => p.Estimate)
                .HasForeignKey<Estimate>(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Estimates__Appoi__5CD6CB2B");
        });

        modelBuilder.Entity<EstimatePart>(entity =>
        {
            entity.HasKey(e => e.EstimatePartId).HasName("PK__Estimate__A9FC3871335E976D");

            entity.Property(e => e.EstimatePartId).HasColumnName("EstimatePartID");
            entity.Property(e => e.EstimateId).HasColumnName("EstimateID");
            entity.Property(e => e.PartName)
                .HasMaxLength(150)
                .HasColumnName("partName");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("unitPrice");

            entity.HasOne(d => d.Estimate).WithMany(p => p.EstimateParts)
                .HasForeignKey(d => d.EstimateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EstimateP__Estim__5BE2A6F2");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK__People__EC7D7D6D5C5FA217");

            entity.HasIndex(e => e.PhoneNumber, "UQ__People__4849DA01A057327F").IsUnique();

            entity.HasIndex(e => e.Email, "UX_people_email")
                .IsUnique()
                .HasFilter("([email] IS NOT NULL)");

            entity.Property(e => e.PersonId).HasColumnName("personID");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("firstName");
            entity.Property(e => e.Lastname).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phoneNumber");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.RefreshTokenId).HasName("PK__RefreshT__F5845E5923717F1F");

            entity.HasIndex(e => e.UserId, "IX_RefreshTokens_UserID");

            entity.HasIndex(e => e.TokenHash, "UQ_RefreshTokens_TokenHash").IsUnique();

            entity.HasIndex(e => e.UserId, "UX_RefreshTokens_UserId")
                .IsUnique()
                .HasFilter("([RevokedAt] IS NULL)");

            entity.Property(e => e.RefreshTokenId).HasColumnName("RefreshTokenID");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_RefreshTokens_CreatedAt");
            entity.Property(e => e.TokenHash)
                .HasMaxLength(32)
                .IsFixedLength();
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.RefreshToken)
                .HasForeignKey<RefreshToken>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<RequestService>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__RequestS__4550733FDA55237F");

            entity.Property(e => e.ServiceId).HasColumnName("serviceID");
            entity.Property(e => e.CustomerId).HasColumnName("customerID");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.PreferredVisitEnd).HasColumnName("preferredVisitEnd");
            entity.Property(e => e.PreferredVisitStart).HasColumnName("preferredVisitStart");
            entity.Property(e => e.RequestedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("requestedAT");
            entity.Property(e => e.ServiceAddress)
                .HasMaxLength(255)
                .HasColumnName("serviceAddress");
            entity.Property(e => e.ServiceCity)
                .HasMaxLength(100)
                .HasColumnName("serviceCity");
            entity.Property(e => e.ServiceTypeId).HasColumnName("serviceTypeID");
            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1)
                .HasColumnName("status");

            entity.HasOne(d => d.Customer).WithMany(p => p.RequestServices)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RequestSe__custo__72C60C4A");

            entity.HasOne(d => d.ServiceType).WithMany(p => p.RequestServices)
                .HasForeignKey(d => d.ServiceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RequestSe__servi__571DF1D5");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__CD98460A67BEABC1");

            entity.HasIndex(e => e.Role1, "UQ__Roles__DA15413E0A431B39").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("roleID");
            entity.Property(e => e.Role1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Role");
        });

        modelBuilder.Entity<ServiceType>(entity =>
        {
            entity.HasKey(e => e.ServiceTypeId).HasName("PK__serviceT__FB4CEA1976D56E85");

            entity.ToTable("serviceTypes");

            entity.HasIndex(e => e.ServiceType1, "UQ__serviceT__0E5C20131673A06A").IsUnique();

            entity.Property(e => e.ServiceTypeId).HasColumnName("serviceTypeID");
            entity.Property(e => e.DefaultVisitFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.ServiceType1)
                .HasMaxLength(100)
                .HasColumnName("ServiceType");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__users__CB9A1CDFB2C13AAE");

            entity.ToTable("users");

            entity.HasIndex(e => e.UserName, "UQ__users__66DCF95C287D24F8").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ__users__EC7D7D6C70D45524").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("userID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("createdAT");
            entity.Property(e => e.HashedPassword)
                .HasMaxLength(255)
                .HasColumnName("hashedPassword");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.PersonId).HasColumnName("personID");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("userName");

            entity.HasOne(d => d.Person).WithOne(p => p.User)
                .HasForeignKey<User>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__users__personID__5441852A");

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__userRoles__roleI__5629CD9C"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__userRoles__userI__5535A963"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("PK__userRole__774398BF12EF1341");
                        j.ToTable("userRoles");
                        j.IndexerProperty<int>("UserId").HasColumnName("userID");
                        j.IndexerProperty<int>("RoleId").HasColumnName("roleID");
                    });

            entity.HasMany(d => d.ServiceTypes).WithMany(p => p.TechnicianUsers)
                .UsingEntity<Dictionary<string, object>>(
                    "TechnicianSpecialization",
                    r => r.HasOne<ServiceType>().WithMany()
                        .HasForeignKey("ServiceTypeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Technicia__Servi__6C190EBB"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("TechnicianUserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Technicia__Techn__6B24EA82"),
                    j =>
                    {
                        j.HasKey("TechnicianUserId", "ServiceTypeId").HasName("PK__Technici__887B93C60249410B");
                        j.ToTable("TechnicianSpecializations");
                        j.IndexerProperty<int>("TechnicianUserId").HasColumnName("TechnicianUserID");
                        j.IndexerProperty<int>("ServiceTypeId").HasColumnName("ServiceTypeID");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
