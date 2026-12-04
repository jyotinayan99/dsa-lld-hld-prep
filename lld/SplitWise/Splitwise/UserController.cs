namespace SplitWise;

public class UserController
{
      private readonly Dictionary<Guid, User> _users = [];

      public void AddUser(User user)
      {
            ArgumentNullException.ThrowIfNull(user);
            _users[user.Id] = user;
      }

      public User? GetUserById(Guid id) => _users.GetValueOrDefault(id);
}
