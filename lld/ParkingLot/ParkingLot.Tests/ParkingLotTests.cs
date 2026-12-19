using System.Collections.Concurrent;

namespace ParkingLot.Tests;

public class ParkingLotTests
{
    private static ParkingLot CreateLot(
        int motorSpots = 1,
        int carSpots = 1,
        int truckSpots = 1,
        decimal hourlyRate = 20m)
    {
        var spots = new List<ParkingSpot>();

        for (var i = 0; i < motorSpots; i++)
            spots.Add(new ParkingSpot(Guid.NewGuid(), SpotType.Motor));
        for (var i = 0; i < carSpots; i++)
            spots.Add(new ParkingSpot(Guid.NewGuid(), SpotType.Car));
        for (var i = 0; i < truckSpots; i++)
            spots.Add(new ParkingSpot(Guid.NewGuid(), SpotType.Truck));

        var floor = new ParkingFloor(spots, floorNum: 1);
        return new ParkingLot(
            [floor],
            new NearestSpotFinderStrategy(),
            new HourlyPricingStrategy(hourlyRate));
    }

    [Fact]
    public void ParkAndUnpark_HappyPath_FreesSpotClosesTicketAndCalculatesFee()
    {
        var lot = CreateLot(motorSpots: 0, carSpots: 1, truckSpots: 0, hourlyRate: 25m);
        var car = new Vehicle("KA-01-AB-1234", VehicleType.Car);

        var ticket = lot.ParkVehicle(car);
        var exit = ticket.EntryTime.AddHours(2).AddMinutes(15); // 2.25h -> 3 billable hours
        var fee = lot.UnParkVehicle(ticket.TicketId, exit);

        Assert.Equal(TicketStatus.Closed, ticket.TicketStatus);
        Assert.Equal(exit, ticket.ExitTime);
        Assert.Equal(75m, fee);
        Assert.All(lot.Floors.SelectMany(f => f.Spots), s => Assert.True(s.IsAvailable));
    }

    [Fact]
    public void UnParkVehicle_InvalidExitTime_DoesNotConsumeTicketOrReleaseSpot()
    {
        var lot = CreateLot(motorSpots: 0, carSpots: 1, truckSpots: 0);
        var ticket = lot.ParkVehicle(new Vehicle("CAR-INVALID-EXIT", VehicleType.Car));

        Assert.Throws<ArgumentException>(() =>
            lot.UnParkVehicle(ticket.TicketId, ticket.EntryTime.AddTicks(-1)));

        Assert.Equal(TicketStatus.Active, ticket.TicketStatus);
        Assert.False(lot.Floors.SelectMany(f => f.Spots).Single().IsAvailable);
        Assert.Equal(20m, lot.UnParkVehicle(ticket.TicketId, ticket.EntryTime.AddHours(1)));
    }

    [Fact]
    public void ParkVehicle_RespectsSpotCompatibility_AndThrowsWhenFull()
    {
        var lot = CreateLot(motorSpots: 1, carSpots: 0, truckSpots: 0);
        var truck = new Vehicle("TRK-99", VehicleType.Truck);
        var bike1 = new Vehicle("BIKE-1", VehicleType.Motor);
        var bike2 = new Vehicle("BIKE-2", VehicleType.Motor);

        // Truck cannot fit in a Motor spot
        Assert.Throws<InvalidOperationException>(() => lot.ParkVehicle(truck));

        // First bike takes the only spot; second bike fails
        var ticket = lot.ParkVehicle(bike1);
        Assert.NotEqual(Guid.Empty, ticket.TicketId);
        Assert.Throws<InvalidOperationException>(() => lot.ParkVehicle(bike2));
    }

    [Fact]
    public void UnParkVehicle_DuplicateOrUnknownTicket_ThrowsKeyNotFoundException()
    {
        var lot = CreateLot(carSpots: 1);
        var ticket = lot.ParkVehicle(new Vehicle("CAR-1", VehicleType.Car));

        _ = lot.UnParkVehicle(ticket.TicketId, DateTimeOffset.UtcNow.AddHours(1));

        // Second unpark with same ticket should fail cleanly
        Assert.Throws<KeyNotFoundException>(() =>
            lot.UnParkVehicle(ticket.TicketId, DateTimeOffset.UtcNow.AddHours(2)));

        Assert.Throws<KeyNotFoundException>(() =>
            lot.UnParkVehicle(Guid.NewGuid(), DateTimeOffset.UtcNow));
    }

    [Fact]
    public void ParkingFloor_DuplicateSpotIds_ThrowsArgumentException()
    {
        var duplicateId = Guid.NewGuid();
        var spots = new List<ParkingSpot>
        {
            new(duplicateId, SpotType.Car),
            new(duplicateId, SpotType.Car)
        };

        Assert.Throws<ArgumentException>(() => new ParkingFloor(spots, floorNum: 1));
    }

    [Fact]
    public void HourlyPricingStrategy_ZeroDuration_ChargesMinimumOneHour()
    {
        var pricing = new HourlyPricingStrategy(hourlyRate: 30m);
        var ticket = new Ticket(new Vehicle("CAR-ZERO", VehicleType.Car));
        var sameTime = ticket.EntryTime;

        var fee = pricing.CalculateTotal(ticket, sameTime);

        Assert.Equal(30m, fee);
    }

    [Fact]
    public void ParkVehicle_HighContention_NeverDoubleBooksSpots()
    {
        const int totalSpots = 10;
        const int threadsCount = 40;

        var lot = CreateLot(motorSpots: 0, carSpots: totalSpots, truckSpots: 0);
        var issuedTickets = new ConcurrentBag<Ticket>();
        var outOfSpotsCount = 0;

        Parallel.For(0, threadsCount, i =>
        {
            var vehicle = new Vehicle($"V-{i}", VehicleType.Car);
            try
            {
                var ticket = lot.ParkVehicle(vehicle);
                issuedTickets.Add(ticket);
            }
            catch (InvalidOperationException)
            {
                Interlocked.Increment(ref outOfSpotsCount);
            }
        });

        Assert.Equal(totalSpots, issuedTickets.Count);
        Assert.Equal(threadsCount - totalSpots, outOfSpotsCount);

        var occupiedCount = lot.Floors
            .SelectMany(f => f.Spots)
            .Count(s => !s.IsAvailable);
        Assert.Equal(totalSpots, occupiedCount);

        // Concurrent unpark of all issued tickets
        Parallel.ForEach(issuedTickets, t =>
            lot.UnParkVehicle(t.TicketId, DateTimeOffset.UtcNow.AddHours(1)));

        Assert.All(lot.Floors.SelectMany(f => f.Spots), s => Assert.True(s.IsAvailable));
    }
}