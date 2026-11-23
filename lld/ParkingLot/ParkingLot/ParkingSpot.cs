namespace ParkingLot;

public enum SpotType { Motor = 0, Car = 1, Truck = 2 }

public class ParkingSpot(Guid spotId, SpotType spotType)
{
    private readonly Lock _lock = new();
    private Vehicle? _vehicle;

    public Guid SpotId { get; } = spotId;
    public SpotType SpotType { get; } = spotType;

    public bool IsAvailable
    {
        get
        {
            lock (_lock)
            {
                return _vehicle is null;
            }
        }
    }

    public bool TryPark(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        lock (_lock)
        {
            if (_vehicle is not null || !CanPark(vehicle))
                return false;

            _vehicle = vehicle;
            return true;
        }
    }

    public void Release()
    {
        lock (_lock)
        {
            _vehicle = null;
        }
    }

    public bool CanPark(Vehicle vehicle) => (SpotType, vehicle.VehicleType) switch
    {
        (SpotType.Motor, VehicleType.Motor) => true,
        (SpotType.Car, VehicleType.Motor or VehicleType.Car) => true,
        (SpotType.Truck, VehicleType.Motor or VehicleType.Car or VehicleType.Truck) => true,
        _ => false
    };
}
