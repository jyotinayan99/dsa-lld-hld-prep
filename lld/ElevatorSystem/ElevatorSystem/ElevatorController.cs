namespace ElevatorSystem;

public record HallRequest(int Floor, Direction Direction);

public enum Direction { Up, Down }

public class ElevatorController
{
      private readonly List<Elevator> _elevators;
      private readonly IElevatorFinderStrategy _strategy;
      private readonly HashSet<HallRequest> _pendingRequests = [];

      public ElevatorController(List<Elevator> elevators, IElevatorFinderStrategy finderStrategy)
      {
            _elevators = elevators;
            _strategy = finderStrategy;
      }

      public void AddHallRequest(int floor, Direction direction)
      {
            _pendingRequests.Add(new HallRequest(floor, direction));
      }

      public void SimulateStep()
      {
            _pendingRequests.RemoveWhere(request =>
            {
                  var elevator = _strategy.FindElevator(_elevators,
                                                        request.Floor,
                                                        request.Direction);

                  if (elevator == null)
                        return false;

                  elevator.AddHallStop(request.Floor, request.Direction);
                  return true;
            });

            foreach (var elevator in _elevators)
                  elevator.SimulateStep();
      }

}