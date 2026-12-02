namespace VendingMachine;

internal sealed class HasMoneyState : VendingMachineState
{
      public override string Name() => "HasMoney";

      public override void InsertMoney(VendingMachine machine, decimal amount)
      {
            machine.AddBalance(amount);
            machine.SetState(machine.HasMoneyState);
      }

      public override void SelectProduct(VendingMachine machine, Guid productId)
      {
            machine.SetSelectedProduct(productId);
            machine.SetState(machine.DispensingState);
      }

      public override decimal Cancel(VendingMachine machine)
      {
            var refund = machine.RefundBalance();
            machine.SetState(machine.IdleState);
            return refund;
      }
}