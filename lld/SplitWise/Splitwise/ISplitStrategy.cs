namespace SplitWise;

public interface ISplitStrategy
{
      List<Split> CalculateSplits(decimal amount, IReadOnlyList<User> users);
}
