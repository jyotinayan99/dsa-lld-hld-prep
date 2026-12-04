namespace SplitWise;

public class Expense
{
      private readonly List<Split> _splits;

      public Guid Id { get; private set; } = Guid.NewGuid();
      public string? Description { get; set; }
      public User PaidBy { get; private set; }
      public decimal Amount { get; private set; }
      public IReadOnlyList<Split> Splits => _splits.AsReadOnly();

      public Expense(User paidBy, decimal amount, string? description, IEnumerable<Split> splits)
      {
            PaidBy = paidBy ?? throw new ArgumentNullException(nameof(paidBy), "User making the payment must be mentioned");
            if (amount <= 0)
                  throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");

            ArgumentNullException.ThrowIfNull(splits);
            _splits = [.. splits];

            Amount = amount;
            Description = description;
      }
}
