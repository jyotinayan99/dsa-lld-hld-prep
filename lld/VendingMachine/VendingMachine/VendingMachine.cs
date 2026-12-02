namespace VendingMachine;

public sealed record DispenseResult(Guid ProductId, decimal Price, decimal Change);

public class VendingMachine
{
      internal IVendingMachineState IdleState { get; private set; } = new IdleState();
      internal IVendingMachineState HasMoneyState { get; private set; } = new HasMoneyState();
      internal IVendingMachineState DispensingState { get; private set; } = new DispensingState();

      private IVendingMachineState _currentState;
      private readonly Dictionary<Guid, ProductInfo> _slots = [];
      internal decimal Balance { get; private set; }
      internal Guid? SelectedProductId { get; private set; }

      public VendingMachine() => _currentState = IdleState;

      internal void SetState(IVendingMachineState state) => _currentState = state;
      internal void AddBalance(decimal amount)
      {
            if (amount <= 0)
                  throw new ArgumentOutOfRangeException(nameof(amount), $"Inserted amount must be positive");
            Balance += amount;
      }
      internal void SetSelectedProduct(Guid productId)
      {
            if (productId == Guid.Empty)
                  throw new ArgumentException("Invalid product ID");

            if (!_slots.TryGetValue(productId, out var productInfo))
                  throw new InvalidOperationException("Product not found");

            if (productInfo.Quantity <= 0)
                  throw new InvalidOperationException("Out of stock");

            if (Balance < productInfo.Price)
                  throw new InvalidOperationException("Insufficient balance");

            SelectedProductId = productId;
      }
      internal void AddItem(Guid id, int quantity, decimal price)
      {
            if (id == Guid.Empty)
                  throw new ArgumentOutOfRangeException(nameof(id), $"Invalid product Id supplied");
            if (quantity <= 0)
                  throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive");
            if (price <= 0)
                  throw new ArgumentOutOfRangeException(nameof(price), $"Price must be positive");

            if (_slots.TryGetValue(id, out var productInfo))
            {
                  if (productInfo.Price != price)
                        throw new InvalidOperationException("Refill price differs from existing product price");
                  productInfo.IncrementCount(quantity);
            }
            else
                  _slots.Add(id, new ProductInfo(id, quantity, price));

      }
      internal decimal RefundBalance()
      {
            var refund = Balance;
            Balance = 0;
            SelectedProductId = null;
            return refund;
      }
      internal DispenseResult DispenseSelectedProduct()
      {
            if (SelectedProductId is not Guid productId)
                  throw new InvalidOperationException("No product selected");
            if (!_slots.TryGetValue(productId, out var productInfo))
                  throw new InvalidOperationException("Product not available");
            if (productInfo.Quantity <= 0)
                  throw new InvalidOperationException("Product out of stock");
            if (Balance < productInfo.Price)
                  throw new InvalidOperationException("Insufficient balance");

            decimal price = productInfo.Price;
            decimal change = Balance - price;
            productInfo.DecrementCountByOne();
            Balance = 0;
            SelectedProductId = null;

            return new DispenseResult(productId, price, change);
      }

      public void InsertMoney(decimal amount) => _currentState.InsertMoney(this, amount);
      public void SelectProduct(Guid productId) => _currentState.SelectProduct(this, productId);
      public decimal Cancel() => _currentState.Cancel(this);
      public DispenseResult Dispense() => _currentState.Dispense(this);
      public void Refill(Guid productId, int quantity, decimal price) => _currentState.Refill(this, productId, quantity, price);
}
