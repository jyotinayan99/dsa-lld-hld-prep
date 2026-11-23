namespace ParkingLot;

public enum VehicleType { Motor = 0, Car = 1, Truck = 2 }

public class Vehicle(string license, VehicleType type)
{
      public string LicensePlate { get; private set; } = license;
      public VehicleType VehicleType { get; private set; } = type;
}