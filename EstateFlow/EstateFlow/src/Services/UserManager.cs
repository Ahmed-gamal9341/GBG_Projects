using EstateFlow.src.Models.Users;
namespace EstateFlow.src.Services
{
    public class UserManager
    {
        private readonly List<User> _users;

        public UserManager()
        {
            _users = new List<User>();
        }
        public IReadOnlyList<User> Users => _users.AsReadOnly();
        public void AddUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            if (_users.Any(u => string.Equals(u.UserId, user.UserId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("A user with this ID already exists.");
            }

            _users.Add(user);
        }

        public User? FindUserById(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID is required.");
            }

            return _users.FirstOrDefault(u => string.Equals(u.UserId, userId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
