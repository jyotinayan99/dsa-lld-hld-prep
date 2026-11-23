namespace ParkingLot;

public enum TicketStatus { Active = 0, Closed = 1 }

public class Ticket(Vehicle vehicle)
{
    public Guid TicketId { get; } = Guid.NewGuid();
    public DateTimeOffset EntryTime { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExitTime { get; private set; }
    public TicketStatus TicketStatus { get; private set; } = TicketStatus.Active;
    public Vehicle Vehicle { get; } = vehicle;

    public void Close(DateTimeOffset? exitTime)
    {
        if (TicketStatus == TicketStatus.Closed)
            return;

        ExitTime = exitTime ?? DateTimeOffset.UtcNow;
        TicketStatus = TicketStatus.Closed;
    }
}
