using System.Collections.Concurrent;

namespace ParkingLot;

public interface ISpotFinderStrategy
{
    ParkingSpot? FindSpot(
          IReadOnlyList<ParkingFloor> floors,
          Vehicle vehicle,
          ISet<Guid>? excludedSpotIds = null);
}

public interface IPricingStrategy
{
    decimal CalculateTotal(
          Ticket ticket,
          DateTimeOffset exitTime);
}

public class ParkingLot
{
    private readonly ISpotFinderStrategy _spotFinder;
    private readonly IPricingStrategy _pricingStrategy;
    private readonly List<ParkingFloor> _floors;
    private readonly ConcurrentDictionary<Guid, (Ticket Ticket, ParkingSpot ParkingSpot)> _activeTickets = [];

    public IReadOnlyList<ParkingFloor> Floors => _floors.AsReadOnly();

    public ParkingLot(
        IEnumerable<ParkingFloor> parkingFloors,
        ISpotFinderStrategy spotFinder,
        IPricingStrategy pricingStrategy)
    {
        ArgumentNullException.ThrowIfNull(parkingFloors);
        ArgumentNullException.ThrowIfNull(spotFinder);
        ArgumentNullException.ThrowIfNull(pricingStrategy);

        _spotFinder = spotFinder;
        _pricingStrategy = pricingStrategy;
        _floors = [.. parkingFloors];
    }

    public Ticket ParkVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        HashSet<Guid>? triedSpotIds = null;

        while (true)
        {
            var spot = _spotFinder.FindSpot(_floors, vehicle, triedSpotIds)
                ?? throw new InvalidOperationException("No available spots");

            if (spot.TryPark(vehicle))
            {
                var ticket = new Ticket(vehicle);
                _activeTickets[ticket.TicketId] = (ticket, spot);
                return ticket;
            }

            // Another thread beat us to this spot—exclude it and retry finding another.
            triedSpotIds ??= [];
            triedSpotIds.Add(spot.SpotId);
        }
    }

    public decimal UnParkVehicle(Guid ticketId, DateTimeOffset? exitTime = null)
    {
        var effectiveExit = exitTime ?? DateTimeOffset.UtcNow;

        if (!_activeTickets.TryGetValue(ticketId, out var entry))
            throw new KeyNotFoundException($"Active ticket with id {ticketId} not found");

        if (effectiveExit < entry.Ticket.EntryTime)
            throw new ArgumentException("Exit time cannot be earlier than entry time", nameof(exitTime));

        var total = _pricingStrategy.CalculateTotal(entry.Ticket, effectiveExit);

        if (!_activeTickets.TryRemove(ticketId, out entry))
            throw new KeyNotFoundException($"Active ticket with id {ticketId} not found");

        var (ticket, spot) = entry;
        spot.Release();
        ticket.Close(effectiveExit);
        return total;
    }
}
