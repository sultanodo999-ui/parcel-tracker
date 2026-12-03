using ParcelTracker.Api.Dtos;

namespace ParcelTracker.Api.Services;

public interface IParcelService
{
    Task<PagedResult<ParcelResponse>> GetAsync(ParcelQuery query, CancellationToken ct);
    Task<ParcelResponse?> GetByIdAsync(int id, CancellationToken ct);
    Task<ParcelResponse> CreateAsync(ParcelRequest request, CancellationToken ct);
    Task<ParcelResponse?> UpdateAsync(int id, ParcelRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
