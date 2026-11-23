namespace ParkingLot;

public class ParkingFloor
{
    private readonly List<ParkingSpot> _parkingSpots;

    public IReadOnlyList<ParkingSpot> Spots => _parkingSpots.AsReadOnly();
    public int FloorNumber { get; init; }

    public ParkingFloor(IEnumerable<ParkingSpot> parkingSpots, int floorNum)
    {
        FloorNumber = floorNum;
        _parkingSpots = BuildSpots(parkingSpots, floorNum);
    }

    private static List<ParkingSpot> BuildSpots(IEnumerable<ParkingSpot> parkingSpots, int floorNum)
    {
        ArgumentNullException.ThrowIfNull(parkingSpots);

        var results = new List<ParkingSpot>();
        var seenIds = new HashSet<Guid>();

        foreach (var spot in parkingSpots)
        {
            ArgumentNullException.ThrowIfNull(spot);
            if (!seenIds.Add(spot.SpotId))
                throw new ArgumentException(
                    $"Duplicate spot Id {spot.SpotId} for parking floor {floorNum}",
                    nameof(parkingSpots));

            results.Add(spot);
        }

        return results;
    }
}
