using SplitWise;

// ==================== Setup ====================

var userController = new UserController();
var groupController = new GroupController();

var alice = new User("Alice");
var bob = new User("Bob");
var charlie = new User("Charlie");

userController.AddUser(alice);
userController.AddUser(bob);
userController.AddUser(charlie);

var groupId = groupController.CreateGroup(
    [alice, bob, charlie],
    "Goa Trip",
    "Trip expenses"
);

var group = groupController.GetGroupById(groupId)!;
var equalStrategy = new EqualSplittingStrategy();

Console.WriteLine($"Group: {group.Name}");
Console.WriteLine($"Members: {string.Join(", ", group.Users.Select(u => u.Name))}");


// ==================== Expense 1 ====================
// Alice pays 900 for everyone.
// Bob owes Alice 300.
// Charlie owes Alice 300.

group.AddExpense(
    alice,
    900m,
    "Dinner",
    equalStrategy
);

PrintLatestExpense(group);
PrintBalances(group);


// ==================== Expense 2 ====================
// Bob pays 600 for everyone.
// Alice's debt to Bob cancels 200 of Bob's existing debt.
// Bob now owes Alice 100.
// Charlie additionally owes Bob 200.

group.AddExpense(
    bob,
    600m,
    "Cab",
    equalStrategy
);

PrintLatestExpense(group);
PrintBalances(group);


// ==================== Expense 3 ====================
// Partial participation: Alice and Charlie.
// Charlie pays 1000.
// Alice owes Charlie 500.
// Existing reverse debt of 300 is cancelled.
// Alice now owes Charlie 200.

group.AddExpense(
    charlie,
    1000m,
    "Shopping",
    equalStrategy,
    [alice, charlie]
);

PrintLatestExpense(group);
PrintBalances(group);


// ==================== Settlement 1 ====================
// Bob partially settles his debt to Alice.

Console.WriteLine("\nBob pays Alice 50");

group.SettleBalance(bob.Id, alice.Id, 50m);

PrintBalances(group);


// ==================== Settlement 2 ====================
// Bob completely settles his remaining debt to Alice.

Console.WriteLine("\nBob pays Alice another 50");

group.SettleBalance(bob.Id, alice.Id, 50m);

PrintBalances(group);


// ==================== Expense 4 ====================
// Test rounding: 100 divided among three users.
// Alice:   33.34
// Bob:     33.33
// Charlie: 33.33

group.AddExpense(
    alice,
    100m,
    "Snacks",
    equalStrategy
);

PrintLatestExpense(group);
PrintBalances(group);


// ==================== Invalid Settlement ====================

Console.WriteLine("\nAttempting invalid settlement:");

try
{
      group.SettleBalance(bob.Id, alice.Id, 10000m);
}
catch (InvalidOperationException ex)
{
      Console.WriteLine($"Rejected: {ex.Message}");
}


// ==================== Final Summary ====================

Console.WriteLine("\n========== FINAL SUMMARY ==========");

Console.WriteLine($"Total expenses: {group.Expenses.Count}");
Console.WriteLine($"Total amount: {group.Expenses.Sum(e => e.Amount):F2}");

PrintBalances(group);


// ==================== Helper Methods ====================

static void PrintLatestExpense(Group group)
{
      var expense = group.Expenses.Last();

      Console.WriteLine("\n========================================");
      Console.WriteLine($"Expense: {expense.Description}");
      Console.WriteLine($"Paid by: {expense.PaidBy.Name}");
      Console.WriteLine($"Amount: {expense.Amount:F2}");

      Console.WriteLine("Splits:");

      foreach (var split in expense.Splits)
      {
            Console.WriteLine(
                $"  {split.User.Name}: {split.Amount:F2}");
      }

      Console.WriteLine(
          $"Total split amount: {expense.Splits.Sum(s => s.Amount):F2}");
}

static void PrintBalances(Group group)
{
      Console.WriteLine("\nOutstanding balances:");

      bool hasOutstandingDebt = false;

      foreach (var debtor in group.Users)
      {
            foreach (var creditor in group.Users)
            {
                  if (debtor.Id == creditor.Id)
                        continue;

                  var balance = group.GetBalance(
                      debtor.Id,
                      creditor.Id
                  );

                  if (balance <= 0m)
                        continue;

                  hasOutstandingDebt = true;

                  Console.WriteLine(
                      $"  {debtor.Name} owes {creditor.Name}: {balance:F2}");
            }
      }

      if (!hasOutstandingDebt)
            Console.WriteLine("  All balances settled.");

      Console.WriteLine("----------------------------------------");
}