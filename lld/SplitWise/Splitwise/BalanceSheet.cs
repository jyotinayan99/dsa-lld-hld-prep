namespace SplitWise;

public class BalanceSheet
{
      // Invariant: _debts[debtorId][creditorId] > 0, and reverse direction never coexists.
      private readonly Dictionary<Guid, Dictionary<Guid, decimal>> _debts = [];

      public decimal GetBalance(Guid debtorId, Guid creditorId)
      {
            if (debtorId == creditorId) return 0m;
            return _debts.TryGetValue(debtorId, out var debts)
                  ? debts.GetValueOrDefault(creditorId, 0m)
                  : 0m;
      }

      public void AddExpense(Expense expense)
      {
            ArgumentNullException.ThrowIfNull(expense);

            var creditorId = expense.PaidBy.Id;
            foreach (var split in expense.Splits)
            {
                  if (split.User.Id == creditorId || split.Amount <= 0m)
                        continue;

                  AddDirectedDebt(debtorId: split.User.Id, creditorId: creditorId, amount: split.Amount);
            }
      }

      public void SettleDebt(Guid paidBy, Guid paidTo, decimal amount)
      {
            if (amount <= 0m)
                  throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            if (paidBy == paidTo)
                  throw new ArgumentException("Cannot settle debt with oneself.", nameof(paidTo));

            var currentDebt = GetBalance(paidBy, paidTo);
            if (amount > currentDebt)
                  throw new InvalidOperationException($"Settlement amount ({amount}) exceeds owed balance ({currentDebt}).");

            SetBalance(paidBy, paidTo, currentDebt - amount);
      }

      private void AddDirectedDebt(Guid debtorId, Guid creditorId, decimal amount)
      {
            if (debtorId == creditorId || amount <= 0m)
                  return;

            var reverseDebt = GetBalance(creditorId, debtorId);
            if (reverseDebt > 0m)
            {
                  if (amount < reverseDebt)
                  {
                        SetBalance(creditorId, debtorId, reverseDebt - amount);
                        return;
                  }

                  if (amount == reverseDebt)
                  {
                        SetBalance(creditorId, debtorId, 0m);
                        return;
                  }

                  // Cancel reverse debt completely and flip remainder
                  SetBalance(creditorId, debtorId, 0m);
                  amount -= reverseDebt;
            }

            var currentDebt = GetBalance(debtorId, creditorId);
            SetBalance(debtorId, creditorId, currentDebt + amount);
      }

      private void SetBalance(Guid debtorId, Guid creditorId, decimal amount)
      {
            if (amount <= 0m)
            {
                  if (_debts.TryGetValue(debtorId, out var debts))
                  {
                        debts.Remove(creditorId);
                        if (debts.Count == 0)
                              _debts.Remove(debtorId);
                  }
                  return;
            }

            if (!_debts.TryGetValue(debtorId, out var creditorMap))
            {
                  creditorMap = [];
                  _debts[debtorId] = creditorMap;
            }

            creditorMap[creditorId] = amount;
      }
}