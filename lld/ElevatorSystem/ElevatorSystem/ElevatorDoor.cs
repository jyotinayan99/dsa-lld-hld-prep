namespace ElevatorSystem;

public enum DoorState { Open, Closed }

public class ElevatorDoor
{
    public DoorState State { get; private set; } = DoorState.Closed;

    public void Open() => State = DoorState.Open;

    public void Close() => State = DoorState.Closed;
}