namespace ParcelTracker.Api.Models;

public class Parcel
{
    public int Id { get; set; }
    public required string TrackingNumber { get; set; }
    public required string SenderName { get; set; }
    public required string RecipientName { get; set; }
    public required string RecipientAddress { get; set; }
    public decimal WeightKg { get; set; }
    public ParcelStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
