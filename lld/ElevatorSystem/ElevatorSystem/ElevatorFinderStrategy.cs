namespace ElevatorSystem;

public interface IElevatorFinderStrategy
{
      Elevator? FindElevator(IReadOnlyList<Elevator> elevators, int floor, Direction direction);
}

public class NearestElevatorFinderStrategy : IElevatorFinderStrategy
{
      public Elevator? FindElevator(IReadOnlyList<Elevator> elevators, int floor, Direction direction)
      {
            return elevators.Where(e =>
                        e.State == ElevatorState.Idle
                        || (e.State == ElevatorState.MovingUp && direction == Direction.Up && e.CurrentFloor <= floor)
                        || (e.State == ElevatorState.MovingDown && direction == Direction.Down && e.CurrentFloor >= floor))
                        .MinBy(e => Math.Abs(e.CurrentFloor - floor));
      }
}