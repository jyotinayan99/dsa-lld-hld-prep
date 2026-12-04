namespace SplitWise;

public class GroupController
{
      private readonly Dictionary<Guid, Group> _groups = [];

      public Guid CreateGroup(IEnumerable<User> users, string? name, string? description)
      {
            var group = new Group(users, name, description);
            _groups.Add(group.Id, group);
            return group.Id;
      }

      public Group? GetGroupById(Guid id) => _groups.GetValueOrDefault(id);
}
