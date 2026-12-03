using Microsoft.EntityFrameworkCore;
using ParcelTracker.Api.Data;
using ParcelTracker.Api.Dtos;
using ParcelTracker.Api.Models;
using ParcelTracker.Api.Services;

namespace ParcelTracker.Api.Tests;

public class ParcelServiceTests
{
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero));
    private readonly AppDbContext _db;
    private readonly ParcelService _service;

    public ParcelServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _service = new ParcelService(_db, _clock);
    }

    [Fact]
    public async Task Create_SavesParcelWithTimestamps()
    {
        var created = await _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None);

        Assert.True(created.Id > 0);
        Assert.Equal("KZ000000001KZ", created.TrackingNumber);
        Assert.Equal(_clock.Now.UtcDateTime, created.CreatedAt);
        Assert.Equal(created.CreatedAt, created.UpdatedAt);
        Assert.Equal(1, await _db.Parcels.CountAsync());
    }

    [Fact]
    public async Task Create_ThrowsWhenTrackingNumberExists()
    {
        await _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateTrackingNumberException>(() =>
            _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None));
    }

    [Fact]
    public async Task Get_FiltersBySearchAndStatus()
    {
        await _service.CreateAsync(Request("KZ000000001KZ", recipient: "Aigerim", status: ParcelStatus.Delivered), CancellationToken.None);
        await _service.CreateAsync(Request("KZ000000002KZ", recipient: "Aigerim", status: ParcelStatus.InTransit), CancellationToken.None);
        await _service.CreateAsync(Request("KZ000000003KZ", recipient: "Daniyar", status: ParcelStatus.Delivered), CancellationToken.None);

        var result = await _service.GetAsync(
            new ParcelQuery { Search = "aiger", Status = ParcelStatus.Delivered },
            CancellationToken.None);

        var parcel = Assert.Single(result.Items);
        Assert.Equal("KZ000000001KZ", parcel.TrackingNumber);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task Get_ReturnsRequestedPageNewestFirst()
    {
        for (var i = 1; i <= 5; i++)
        {
            await _service.CreateAsync(Request($"KZ00000000{i}KZ"), CancellationToken.None);
            _clock.Advance(TimeSpan.FromMinutes(1));
        }

        var result = await _service.GetAsync(new ParcelQuery { Page = 2, PageSize = 2 }, CancellationToken.None);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(["KZ000000003KZ", "KZ000000002KZ"], result.Items.Select(p => p.TrackingNumber));
    }

    [Fact]
    public async Task Update_ChangesFieldsAndUpdatedAt()
    {
        var created = await _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None);
        _clock.Advance(TimeSpan.FromHours(1));

        var updated = await _service.UpdateAsync(
            created.Id,
            Request("KZ000000001KZ", status: ParcelStatus.Delivered),
            CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal(ParcelStatus.Delivered, updated.Status);
        Assert.Equal(created.CreatedAt, updated.CreatedAt);
        Assert.Equal(_clock.Now.UtcDateTime, updated.UpdatedAt);
    }

    [Fact]
    public async Task Update_ThrowsWhenTrackingNumberBelongsToAnotherParcel()
    {
        await _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None);
        var second = await _service.CreateAsync(Request("KZ000000002KZ"), CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateTrackingNumberException>(() =>
            _service.UpdateAsync(second.Id, Request("KZ000000001KZ"), CancellationToken.None));
    }

    [Fact]
    public async Task Update_ReturnsNullWhenParcelMissing()
    {
        var updated = await _service.UpdateAsync(42, Request("KZ000000001KZ"), CancellationToken.None);

        Assert.Null(updated);
    }

    [Fact]
    public async Task Delete_RemovesParcel()
    {
        var created = await _service.CreateAsync(Request("KZ000000001KZ"), CancellationToken.None);

        Assert.True(await _service.DeleteAsync(created.Id, CancellationToken.None));
        Assert.False(await _service.DeleteAsync(created.Id, CancellationToken.None));
        Assert.Null(await _service.GetByIdAsync(created.Id, CancellationToken.None));
    }

    private static ParcelRequest Request(
        string trackingNumber,
        string recipient = "Recipient",
        ParcelStatus status = ParcelStatus.Accepted) => new()
    {
        TrackingNumber = trackingNumber,
        SenderName = "Sender",
        RecipientName = recipient,
        RecipientAddress = "Astana, Kabanbay Batyr 1",
        WeightKg = 1.5m,
        Status = status
    };

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; private set; } = now;

        public void Advance(TimeSpan by) => Now += by;

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
