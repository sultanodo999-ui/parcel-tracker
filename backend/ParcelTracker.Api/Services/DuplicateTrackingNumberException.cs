namespace ParcelTracker.Api.Services;

public class DuplicateTrackingNumberException(string trackingNumber)
    : Exception($"Parcel with tracking number {trackingNumber} already exists.");
