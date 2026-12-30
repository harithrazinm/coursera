using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public enum UpdateResult { Updated, NotFound, DuplicateEmail }

/// <summary>In-memory user storage. Data resets when the application restarts.</summary>
public class UserStore
{
    private readonly Dictionary<int, User> _users = new();
    private readonly object _gate = new();
    private int _nextId = 1;

    public IReadOnlyList<User> GetAll()
    {
        lock (_gate) return _users.Values.OrderBy(u => u.Id).ToList();
    }

    public User? Get(int id)
    {
        lock (_gate) return _users.GetValueOrDefault(id);
    }

    public bool TryAdd(UserRequest input, out User? user)
    {
        lock (_gate)
        {
            user = null;
            if (EmailTaken(input.Email!, exceptId: null)) return false;

            user = new User(_nextId++, input.Name!, input.Email!, input.Department!);
            _users[user.Id] = user;
            return true;
        }
    }

    public UpdateResult Update(int id, UserRequest input, out User? user)
    {
        lock (_gate)
        {
            user = null;
            if (!_users.ContainsKey(id)) return UpdateResult.NotFound;
            if (EmailTaken(input.Email!, exceptId: id)) return UpdateResult.DuplicateEmail;

            user = new User(id, input.Name!, input.Email!, input.Department!);
            _users[id] = user;
            return UpdateResult.Updated;
        }
    }

    public bool Delete(int id)
    {
        lock (_gate) return _users.Remove(id);
    }

    private bool EmailTaken(string email, int? exceptId) =>
        _users.Values.Any(u => u.Id != exceptId && u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}
