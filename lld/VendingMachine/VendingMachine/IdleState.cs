namespace VendingMachine;

internal sealed class IdleState : VendingMachineState
{
      public override string Name() => "Idle";

      public override void InsertMoney(VendingMachine machine, decimal amount)
      {
            machine.AddBalance(amount);
            machine.SetState(machine.HasMoneyState);
      }

      public override void Refill(VendingMachine machine, Guid productId, int quantity, decimal price)
      {
            machine.AddItem(productId, quantity, price);
            machine.SetState(machine.IdleState);
      }
}