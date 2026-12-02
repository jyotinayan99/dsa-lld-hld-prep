namespace VendingMachine;

internal sealed class DispensingState : VendingMachineState
{
      public override string Name() => "Dispensing";

      public override DispenseResult Dispense(VendingMachine machine)
      {
            var result = machine.DispenseSelectedProduct();
            machine.SetState(machine.IdleState);
            return result;
      }
}