using VendingMachine;

var machine = new VendingMachine.VendingMachine();

var cokeId = Guid.NewGuid();
var chipsId = Guid.NewGuid();
var waterId = Guid.NewGuid();

// ==================== Setup ====================

machine.Refill(cokeId, 3, 40m);
machine.Refill(chipsId, 2, 30m);
machine.Refill(waterId, 1, 20m);

Console.WriteLine("Vending Machine initialized");
Console.WriteLine("Coke  : Rs.40 | Quantity: 3");
Console.WriteLine("Chips : Rs.30 | Quantity: 2");
Console.WriteLine("Water : Rs.20 | Quantity: 1");


// ==================== Scenario 1 ====================

RunScenario("Successful purchase with change", () =>
{
    machine.InsertMoney(50m);
    machine.InsertMoney(20m);

    PrintStatus();

    machine.SelectProduct(cokeId);

    var result = machine.Dispense();

    PrintResult(result);
    PrintStatus();
});


// ==================== Scenario 2 ====================

RunScenario("Purchase with exact balance", () =>
{
    machine.InsertMoney(30m);
    machine.SelectProduct(chipsId);

    PrintResult(machine.Dispense());
    PrintStatus();
});


// ==================== Scenario 3 ====================

RunScenario("Cancel and refund", () =>
{
    machine.InsertMoney(100m);

    var refund = machine.Cancel();

    Console.WriteLine($"Refund received: Rs.{refund}");

    PrintStatus();
});


// ==================== Scenario 4 ====================

RunScenario("Insufficient balance and recovery", () =>
{
    machine.InsertMoney(10m);

    ExpectFailure(() => machine.SelectProduct(cokeId));

    // Balance should remain unchanged
    PrintStatus();

    machine.InsertMoney(30m);
    machine.SelectProduct(cokeId);

    PrintResult(machine.Dispense());
    PrintStatus();
});


// ==================== Scenario 5 ====================

RunScenario("Invalid product selection", () =>
{
    machine.InsertMoney(100m);

    ExpectFailure(() =>
        machine.SelectProduct(Guid.NewGuid()));

    PrintStatus();

    Console.WriteLine($"Refund: Rs.{machine.Cancel()}");
});


// ==================== Scenario 6 ====================

RunScenario("Out of stock", () =>
{
    // Purchase the only available water bottle
    machine.InsertMoney(20m);
    machine.SelectProduct(waterId);

    PrintResult(machine.Dispense());

    // Attempt another purchase
    machine.InsertMoney(20m);

    ExpectFailure(() => machine.SelectProduct(waterId));

    Console.WriteLine($"Refund: Rs.{machine.Cancel()}");
});


// ==================== Scenario 7 ====================

RunScenario("Refill existing product", () =>
{
    machine.Refill(waterId, 5, 20m);

    Console.WriteLine("Water refilled successfully");

    machine.InsertMoney(50m);
    machine.SelectProduct(waterId);

    PrintResult(machine.Dispense());
});


// ==================== Scenario 8 ====================

RunScenario("Conflicting refill price", () =>
{
    ExpectFailure(() =>
        machine.Refill(cokeId, 5, 100m));

    PrintStatus();
});


// ==================== Scenario 9 ====================

RunScenario("Invalid operations in Idle state", () =>
{
    ExpectFailure(() => machine.SelectProduct(cokeId));
    ExpectFailure(() => machine.Dispense());
    ExpectFailure(() => machine.Cancel());

    PrintStatus();
});


// ==================== Scenario 10 ====================

RunScenario("Invalid operations in HasMoney state", () =>
{
    machine.InsertMoney(100m);

    ExpectFailure(() => machine.Dispense());

    ExpectFailure(() =>
        machine.Refill(cokeId, 5, 40m));

    PrintStatus();

    Console.WriteLine($"Refund: Rs.{machine.Cancel()}");
});


// ==================== Scenario 11 ====================

RunScenario("Invalid operations in Dispensing state", () =>
{
    machine.InsertMoney(100m);
    machine.SelectProduct(cokeId);

    ExpectFailure(() => machine.InsertMoney(20m));
    ExpectFailure(() => machine.SelectProduct(chipsId));
    ExpectFailure(() => machine.Cancel());

    ExpectFailure(() =>
        machine.Refill(cokeId, 5, 40m));

    PrintStatus();

    // Original transaction should still be valid
    PrintResult(machine.Dispense());
    PrintStatus();
});


// ==================== Scenario 12 ====================

RunScenario("Invalid input validations", () =>
{
    ExpectFailure(() => machine.InsertMoney(0m));
    ExpectFailure(() => machine.InsertMoney(-50m));

    ExpectFailure(() =>
        machine.Refill(Guid.Empty, 5, 40m));

    ExpectFailure(() =>
        machine.Refill(cokeId, -5, 40m));

    ExpectFailure(() =>
        machine.Refill(cokeId, 5, -40m));

    PrintStatus();
});


// ==================== Helper Methods ====================

void RunScenario(string name, Action action)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine(name);
    Console.WriteLine(new string('=', 60));

    try
    {
        action();
        Console.WriteLine("Scenario completed successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected failure: {ex.Message}");
        throw;
    }
}

void ExpectFailure(Action action)
{
    try
    {
        action();
    }
    catch (Exception ex) when (
        ex is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine(
            $"Expected failure: {ex.GetType().Name} - {ex.Message}");

        return;
    }

    throw new Exception("Expected operation to fail, but it succeeded");
}

void PrintStatus()
{
    Console.WriteLine($"Balance: Rs.{machine.Balance}");

    Console.WriteLine(
        $"Selected Product: " +
        $"{machine.SelectedProductId?.ToString() ?? "None"}");
}

void PrintResult(DispenseResult result)
{
    var productName = result.ProductId == cokeId ? "Coke"
        : result.ProductId == chipsId ? "Chips"
        : result.ProductId == waterId ? "Water"
        : "Unknown";

    Console.WriteLine($"Dispensed: {productName}");
    Console.WriteLine($"Price: Rs.{result.Price}");
    Console.WriteLine($"Change: Rs.{result.Change}");
}