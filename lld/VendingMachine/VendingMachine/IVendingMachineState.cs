namespace VendingMachine;

internal enum MachineState { Idle, HasMoney, Dispensing }

internal interface IVendingMachineState
{
      string Name();
      void InsertMoney(VendingMachine machine, decimal amount);
      void SelectProduct(VendingMachine machine, Guid productId);
      decimal Cancel(VendingMachine machine);
      DispenseResult Dispense(VendingMachine machine);
      void Refill(VendingMachine machine, Guid productId, int quantity, decimal price);
}

internal abstract class VendingMachineState : IVendingMachineState
{
      public virtual string Name() => "Abstract State";
      public virtual decimal Cancel(VendingMachine machine) => throw new InvalidOperationException();
      public virtual DispenseResult Dispense(VendingMachine machine) => throw new InvalidOperationException();
      public virtual void InsertMoney(VendingMachine machine, decimal amount) => throw new InvalidOperationException();
      public virtual void Refill(VendingMachine machine, Guid productId, int quantity, decimal price) => throw new InvalidOperationException();
      public virtual void SelectProduct(VendingMachine machine, Guid productId) => throw new InvalidOperationException();
}