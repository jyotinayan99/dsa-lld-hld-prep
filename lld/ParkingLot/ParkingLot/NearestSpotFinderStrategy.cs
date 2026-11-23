namespace ParkingLot;

public class NearestSpotFinderStrategy : ISpotFinderStrategy
{
    public ParkingSpot? FindSpot(
        IReadOnlyList<ParkingFloor> parkingFloors,
        Vehicle vehicle,
        ISet<Guid>? excludedSpotIds = null)
    {
        return parkingFloors
            .Where(pf => pf is not null)
            .SelectMany(pf => pf.Spots)
            .FirstOrDefault(sp =>
                (excludedSpotIds is null || !excludedSpotIds.Contains(sp.SpotId)) &&
                sp.IsAvailable &&
                sp.CanPark(vehicle));
    }
}
