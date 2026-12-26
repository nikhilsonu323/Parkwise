using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Data.Configurations;

public class VehicleTypeConfiguration : IEntityTypeConfiguration<VehicleType>
{
    public void Configure(EntityTypeBuilder<VehicleType> builder)
    {
        builder.ToTable("vehicle_types");
        builder.HasKey(vt => vt.Id);
        builder.Property(vt => vt.Name).HasMaxLength(60).IsRequired();
        builder.Property(vt => vt.IconKey).HasMaxLength(60).IsRequired();
        builder.HasIndex(vt => vt.Name).IsUnique();
    }
}

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.RegistrationNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(v => v.RegistrationNumber).IsUnique();

        builder.HasOne(v => v.VehicleType)
            .WithMany(vt => vt.Vehicles)
            .HasForeignKey(v => v.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BillingConfigurationEntityConfig : IEntityTypeConfiguration<BillingConfiguration>
{
    public void Configure(EntityTypeBuilder<BillingConfiguration> builder)
    {
        builder.ToTable("billing_configurations");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.RateAmount).HasPrecision(12, 2);

        builder.HasOne(b => b.VehicleType)
            .WithMany(vt => vt.BillingConfigurations)
            .HasForeignKey(b => b.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new { b.VehicleTypeId, b.IsActive });
    }
}

public class ParkingSessionConfiguration : IEntityTypeConfiguration<ParkingSession>
{
    public void Configure(EntityTypeBuilder<ParkingSession> builder)
    {
        builder.ToTable("parking_sessions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ReceiptNumber).HasMaxLength(40).IsRequired();
        builder.Property(s => s.CalculatedAmount).HasPrecision(12, 2);
        builder.Property(s => s.FinalAmount).HasPrecision(12, 2);
        builder.Property(s => s.OverrideReason).HasMaxLength(500);
        builder.Property(s => s.Remarks).HasMaxLength(500);

        builder.HasIndex(s => s.ReceiptNumber).IsUnique();
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.EntryTime);

        builder.HasIndex(s => s.ExitTime)
            .HasDatabaseName("IX_parking_sessions_Completed_ExitTime")
            .IsDescending(true)
            .HasFilter($"\"Status\" = {(int)ParkingSessionStatus.Completed}");

        // Enforce at DB level: a vehicle can have at most ONE Active parking session at a time.
        builder.HasIndex(s => s.VehicleId)
            .IsUnique()
            .HasFilter($"\"Status\" = {(int)ParkingSessionStatus.Active}");

        builder.HasOne(s => s.Vehicle)
            .WithMany(v => v.ParkingSessions)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.VehicleType)
            .WithMany()
            .HasForeignKey(s => s.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.EntryEmployee)
            .WithMany()
            .HasForeignKey(s => s.EnteredBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ExitEmployee)
            .WithMany()
            .HasForeignKey(s => s.ExitedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.OverriddenByEmployee)
            .WithMany()
            .HasForeignKey(s => s.OverriddenBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasPrecision(12, 2);

        builder.HasIndex(p => p.ParkingSessionId).IsUnique();

        builder.HasOne(p => p.ParkingSession)
            .WithOne(s => s.Payment)
            .HasForeignKey<Payment>(p => p.ParkingSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.CollectedByEmployee)
            .WithMany()
            .HasForeignKey(p => p.CollectedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.EntityName).HasMaxLength(80).IsRequired();
        builder.Property(a => a.Action).HasMaxLength(80).IsRequired();
        builder.Property(a => a.OldValuesJson).HasColumnType("jsonb");
        builder.Property(a => a.NewValuesJson).HasColumnType("jsonb");
        builder.Property(a => a.Reason).HasMaxLength(500);

        builder.HasIndex(a => new { a.EntityName, a.EntityId });
        builder.HasIndex(a => a.CreatedAt);

        builder.HasOne(a => a.PerformedByEmployee)
            .WithMany()
            .HasForeignKey(a => a.PerformedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
