using Microsoft.EntityFrameworkCore;
using ParcelTracker.Api.Models;

namespace ParcelTracker.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var parcel = modelBuilder.Entity<Parcel>();

        parcel.ToTable("parcels");
        parcel.HasKey(p => p.Id);
        parcel.HasIndex(p => p.TrackingNumber).IsUnique();
        parcel.HasIndex(p => p.Status);

        parcel.Property(p => p.TrackingNumber).HasMaxLength(13).IsRequired();
        parcel.Property(p => p.SenderName).HasMaxLength(200).IsRequired();
        parcel.Property(p => p.RecipientName).HasMaxLength(200).IsRequired();
        parcel.Property(p => p.RecipientAddress).HasMaxLength(500).IsRequired();
        parcel.Property(p => p.WeightKg).HasPrecision(8, 3);
        parcel.Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
    }
}
