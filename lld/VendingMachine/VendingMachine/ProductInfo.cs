namespace VendingMachine;

public class ProductInfo
{
      public Guid ProductId { get; private set;}
      public int Quantity { get; private set; }
      public decimal Price {get; private set;}

      public ProductInfo(Guid id, int quantity, decimal price)
      {
            ProductId = id;
            Quantity = quantity;
            Price = price;
      }
      
      public void IncrementCount(int quantity)
      {
            if (quantity <= 0)
                  throw new ArgumentOutOfRangeException(nameof(quantity), $"Cannot increment count by negative quantity");
            Quantity += quantity;
      }
      
      public void DecrementCountByOne()
      {
            if (Quantity <= 0)
                  throw new InvalidOperationException($"Product is out of stock");
            Quantity -= 1;
      }

}