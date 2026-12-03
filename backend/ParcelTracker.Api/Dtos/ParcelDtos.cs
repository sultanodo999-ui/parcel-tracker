using System.ComponentModel.DataAnnotations;
using ParcelTracker.Api.Models;

namespace ParcelTracker.Api.Dtos;

public record ParcelResponse(
    int Id,
    string TrackingNumber,
    string SenderName,
    string RecipientName,
    string RecipientAddress,
    decimal WeightKg,
    ParcelStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public class ParcelRequest
{
    [Required]
    [RegularExpression(@"^[A-Z]{2}\d{9}[A-Z]{2}$", ErrorMessage = "Tracking number must look like KZ123456789KZ.")]
    public string TrackingNumber { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string SenderName { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string RecipientName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string RecipientAddress { get; set; } = string.Empty;

    [Range(0.001, 1000)]
    public decimal WeightKg { get; set; }

    [EnumDataType(typeof(ParcelStatus))]
    public ParcelStatus Status { get; set; }
}

public class ParcelQuery
{
    [StringLength(100)]
    public string? Search { get; set; }

    public ParcelStatus? Status { get; set; }

    [Range(1, 100_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
