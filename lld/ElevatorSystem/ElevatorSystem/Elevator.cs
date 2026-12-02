namespace ElevatorSystem;

public enum ElevatorState { MovingUp, MovingDown, Idle }

public class Elevator
{
      private readonly SortedSet<int> _upStops = [];
      private readonly SortedSet<int> _downStops = [];
      private readonly ElevatorDoor _door;
      private int _currentFloor;

      public Guid Id { get; private set; }
      public ElevatorState State { get; private set; }
      public int CurrentFloor => _currentFloor;

      public Elevator(Guid id, ElevatorState state, ElevatorDoor door, int initialFloor = 0)
      {
            Id = id;
            State = state;
            _door = door;
            _currentFloor = initialFloor;
      }

      internal void AddHallStop(int targetFloor, Direction direction)
      {
            _ = (direction == Direction.Up ? _upStops : _downStops).Add(targetFloor);
      }

      public void AddCabinRequest(int targetFloor)
      {
            if (targetFloor == _currentFloor)
                  (State == ElevatorState.MovingDown ? _downStops : _upStops).Add(targetFloor);
            else
                  (targetFloor < _currentFloor ? _downStops : _upStops).Add(targetFloor);
      }

      public void SimulateStep()
      {
            if (_door.State != DoorState.Closed)
            {
                  _door.Close();
                  return;
            }

            UpdateDirection();

            switch (State)
            {
                  case ElevatorState.MovingUp:
                        if (_upStops.Remove(_currentFloor))
                        {
                              _door.Open();
                              return;
                        }

                        _currentFloor++;
                        break;

                  case ElevatorState.MovingDown:
                        if (_downStops.Remove(_currentFloor))
                        {
                              _door.Open();
                              return;
                        }

                        _currentFloor--;
                        break;

                  case ElevatorState.Idle:
                        break;
            }
      }

      private void UpdateDirection()
      {
            if (_upStops.Count == 0 && _downStops.Count == 0)
            {
                  State = ElevatorState.Idle;
                  return;
            }

            bool hasRequestsAbove =
                (_upStops.Count > 0 && _upStops.Max > _currentFloor)
                || (_downStops.Count > 0 && _downStops.Max > _currentFloor);

            bool hasRequestsBelow =
                (_upStops.Count > 0 && _upStops.Min < _currentFloor)
                || (_downStops.Count > 0 && _downStops.Min < _currentFloor);

            switch (State)
            {
                  case ElevatorState.MovingUp:
                        if (_upStops.Contains(_currentFloor) || hasRequestsAbove)
                              return;

                        State = ElevatorState.MovingDown;
                        break;

                  case ElevatorState.MovingDown:
                        if (_downStops.Contains(_currentFloor) || hasRequestsBelow)
                              return;

                        State = ElevatorState.MovingUp;
                        break;

                  case ElevatorState.Idle:
                        if (_upStops.Contains(_currentFloor))
                        {
                              State = ElevatorState.MovingUp;
                              return;
                        }
                        if (_downStops.Contains(_currentFloor))
                        {
                              State = ElevatorState.MovingDown;
                              return;
                        }

                        int nearestFloor = _upStops
                            .Concat(_downStops)
                            .MinBy(f => Math.Abs(f - _currentFloor));

                        State = nearestFloor > _currentFloor
                            ? ElevatorState.MovingUp
                            : ElevatorState.MovingDown;

                        break;
            }
      }
}