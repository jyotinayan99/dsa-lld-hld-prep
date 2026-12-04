namespace SplitWise;

public class EqualSplittingStrategy : ISplitStrategy
{
      public List<Split> CalculateSplits(decimal amount, IReadOnlyList<User> users)
      {
            ArgumentNullException.ThrowIfNull(users);
            if (users.Count == 0)
                  throw new ArgumentException("Users list cannot be empty.", nameof(users));
            if (amount <= 0)
                  throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

            var baseShare = Math.Floor((amount / users.Count) * 100m) / 100m;
            var remainderCents = (int)Math.Round((amount - (baseShare * users.Count)) * 100m, MidpointRounding.AwayFromZero);

            var splits = new List<Split>(users.Count);
            for (int i = 0; i < users.Count; i++)
            {
                  var share = baseShare + (i < remainderCents ? 0.01m : 0m);
                  splits.Add(new Split(users[i], share));
            }

            return splits;
      }
}
