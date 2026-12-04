namespace SplitWise;

public class Group(IEnumerable<User> users, string? name, string? description)
{
      private readonly List<User> _users = [.. users ?? throw new ArgumentNullException(nameof(users))];
      private readonly List<Expense> _expenses = [];
      private readonly BalanceSheet _balanceSheet = new();

      public Guid Id { get; private set; } = Guid.NewGuid();
      public string? Name { get; private set; } = name;
      public string? Description { get; private set; } = description;

      public IReadOnlyList<User> Users => _users.AsReadOnly();
      public IReadOnlyList<Expense> Expenses => _expenses.AsReadOnly();

      public void AddUser(User user)
      {
            ArgumentNullException.ThrowIfNull(user);
            if (_users.All(u => u.Id != user.Id))
                  _users.Add(user);
      }

      public decimal GetBalance(Guid debtorId, Guid creditorId) =>
            _balanceSheet.GetBalance(debtorId, creditorId);

      public void SettleBalance(Guid paidBy, Guid paidTo, decimal amount) =>
            _balanceSheet.SettleDebt(paidBy, paidTo, amount);

      public void AddExpense(
            User paidBy,
            decimal amount,
            string? description,
            ISplitStrategy strategy,
            IReadOnlyList<User>? participants = null)
      {
            ArgumentNullException.ThrowIfNull(paidBy);
            ArgumentNullException.ThrowIfNull(strategy);

            if (amount <= 0)
                  throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");

            if (_users.All(u => u.Id != paidBy.Id))
                  throw new InvalidOperationException("Payer must be a member of the group.");

            var targetUsers = participants ?? _users.AsReadOnly();
            if (targetUsers.Count == 0)
                  throw new ArgumentException("At least one participant is required.", nameof(participants));

            foreach (var participant in targetUsers)
            {
                  if (_users.All(u => u.Id != participant.Id))
                        throw new InvalidOperationException($"Participant '{participant.Name}' is not a member of the group.");
            }

            var splits = strategy.CalculateSplits(amount, targetUsers);
            var expense = new Expense(paidBy, amount, description, splits);

            _expenses.Add(expense);
            _balanceSheet.AddExpense(expense);
      }
}
