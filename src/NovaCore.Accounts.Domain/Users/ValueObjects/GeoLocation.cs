namespace NovaCore.Accounts.Domain.Users.ValueObjects;

/// <summary>
/// Point on the map.
/// </summary>
public sealed class GeoLocation : ValueObject
{
    /// <summary>Degrees north, from -90 to 90.</summary>
    public decimal Latitude { get; }
    /// <summary>Degrees east, from -180 to 180.</summary>
    public decimal Longitude { get; }

    private GeoLocation(
        decimal latitude,
        decimal longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Creates a point.
    /// </summary>
    /// <param name="latitude">Degrees north</param>
    /// <param name="longitude">Degrees east</param>
    /// <returns>The point</returns>
    public static GeoLocation Create(
        decimal latitude,
        decimal longitude)
    {
        if (latitude is < -90m or > 90m)
            throw ExceptionFactory.InvalidRange("Latitude must be between -90 and 90.");

        if (longitude is < -180m or > 180m)
            throw ExceptionFactory.InvalidRange("Longitude must be between -180 and 180.");

        return new GeoLocation(latitude, longitude);
    }

    /// <inheritdoc />
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Latitude}, {Longitude}";
}
