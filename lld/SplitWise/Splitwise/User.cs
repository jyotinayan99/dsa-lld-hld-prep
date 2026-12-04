namespace SplitWise;

public class User(string name)
{
      public Guid Id { get; private set; } = Guid.NewGuid();
      public string Name { get; private set; } = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentOutOfRangeException(nameof(name), "Name must be present")
            : name;
}
