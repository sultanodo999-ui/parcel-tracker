using Microsoft.EntityFrameworkCore;
using Npgsql;
using ParcelTracker.Api.Data;
using ParcelTracker.Api.Dtos;
using ParcelTracker.Api.Models;

namespace ParcelTracker.Api.Services;

public class ParcelService(AppDbContext db, TimeProvider clock) : IParcelService
{
    public async Task<PagedResult<ParcelResponse>> GetAsync(ParcelQuery query, CancellationToken ct)
    {
        var parcels = db.Parcels.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            parcels = parcels.Where(p =>
                p.TrackingNumber.ToLower().Contains(search) ||
                p.SenderName.ToLower().Contains(search) ||
                p.RecipientName.ToLower().Contains(search));
        }

        if (query.Status is { } status)
        {
            parcels = parcels.Where(p => p.Status == status);
        }

        var total = await parcels.CountAsync(ct);
        var items = await parcels
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ParcelResponse>(items.Select(ToResponse).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<ParcelResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        var parcel = await db.Parcels.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        return parcel is null ? null : ToResponse(parcel);
    }

    public async Task<ParcelResponse> CreateAsync(ParcelRequest request, CancellationToken ct)
    {
        await EnsureTrackingNumberIsFreeAsync(request.TrackingNumber, excludeId: null, ct);

        var now = clock.GetUtcNow().UtcDateTime;
        var parcel = new Parcel
        {
            TrackingNumber = request.TrackingNumber,
            SenderName = request.SenderName,
            RecipientName = request.RecipientName,
            RecipientAddress = request.RecipientAddress,
            WeightKg = request.WeightKg,
            Status = request.Status,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Parcels.Add(parcel);
        await SaveAsync(request.TrackingNumber, ct);

        return ToResponse(parcel);
    }

    public async Task<ParcelResponse?> UpdateAsync(int id, ParcelRequest request, CancellationToken ct)
    {
        var parcel = await db.Parcels.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (parcel is null)
        {
            return null;
        }

        await EnsureTrackingNumberIsFreeAsync(request.TrackingNumber, excludeId: id, ct);

        parcel.TrackingNumber = request.TrackingNumber;
        parcel.SenderName = request.SenderName;
        parcel.RecipientName = request.RecipientName;
        parcel.RecipientAddress = request.RecipientAddress;
        parcel.WeightKg = request.WeightKg;
        parcel.Status = request.Status;
        parcel.UpdatedAt = clock.GetUtcNow().UtcDateTime;

        await SaveAsync(request.TrackingNumber, ct);

        return ToResponse(parcel);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var parcel = await db.Parcels.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (parcel is null)
        {
            return false;
        }

        db.Parcels.Remove(parcel);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private async Task EnsureTrackingNumberIsFreeAsync(string trackingNumber, int? excludeId, CancellationToken ct)
    {
        var taken = await db.Parcels.AnyAsync(
            p => p.TrackingNumber == trackingNumber && (excludeId == null || p.Id != excludeId),
            ct);

        if (taken)
        {
            throw new DuplicateTrackingNumberException(trackingNumber);
        }
    }

    private async Task SaveAsync(string trackingNumber, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new DuplicateTrackingNumberException(trackingNumber);
        }
    }

    private static ParcelResponse ToResponse(Parcel p) => new(
        p.Id,
        p.TrackingNumber,
        p.SenderName,
        p.RecipientName,
        p.RecipientAddress,
        p.WeightKg,
        p.Status,
        p.CreatedAt,
        p.UpdatedAt);
}
