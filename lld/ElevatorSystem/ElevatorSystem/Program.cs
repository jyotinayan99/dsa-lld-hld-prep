using ElevatorSystem;

var elevators = new List<Elevator>
{
    new(Guid.NewGuid(), ElevatorState.Idle, new ElevatorDoor(), 0),
    new(Guid.NewGuid(), ElevatorState.Idle, new ElevatorDoor(), 5),
    new(Guid.NewGuid(), ElevatorState.Idle, new ElevatorDoor(), 10)
};

var controller = new ElevatorController(elevators, new NearestElevatorFinderStrategy());

controller.AddHallRequest(3, Direction.Up);
controller.AddHallRequest(7, Direction.Down);
controller.AddHallRequest(9, Direction.Up);

for (int tick = 1; tick <= 20; tick++)
{
      await Task.Delay(1000);

      if (tick == 3)
            elevators[0].AddCabinRequest(8);
      if (tick == 5)
            controller.AddHallRequest(4, Direction.Down);
      controller.SimulateStep();
      Console.WriteLine($"\nTick {tick}");
      for (int i = 0; i < elevators.Count; i++)
      {
            var e = elevators[i];
            Console.WriteLine($"E{i + 1} | Floor: {e.CurrentFloor:D2} | State: {e.State}");
      }
}