namespace ParkingLot;

public class HourlyPricingStrategy : IPricingStrategy
{
    private const decimal DefaultHourlyRate = 20m;
    private readonly decimal _effectiveHourlyRate;

    public HourlyPricingStrategy(decimal hourlyRate = DefaultHourlyRate)
    {
        if (hourlyRate <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(hourlyRate),
                "Hourly rate must be greater than zero.");

        _effectiveHourlyRate = hourlyRate;
    }

    public decimal CalculateTotal(Ticket ticket, DateTimeOffset exitTime)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        var elapsedTime = (ticket.ExitTime ?? exitTime) - ticket.EntryTime;
        if (elapsedTime < TimeSpan.Zero)
            throw new ArgumentException("Exit time cannot be earlier than entry time");

        var billableHours = (int)Math.Ceiling(elapsedTime.TotalHours);
        if (elapsedTime == TimeSpan.Zero)
            billableHours = 1;

        return billableHours * _effectiveHourlyRate;
    }
}

