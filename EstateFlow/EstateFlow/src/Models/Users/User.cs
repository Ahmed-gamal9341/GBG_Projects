using EstateFlow.src.Models.Enums;

namespace EstateFlow.src.Models.Users
{
    public abstract class User
    {
        private string _fullName = string.Empty;

        public string UserId { get; private set; } = string.Empty;

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");

                _fullName = value;
            }
        }

        public UserStatus Status { get; private set; }

        public abstract IReadOnlyCollection<UserPermission> Permissions
        {
            get;
        }

        // Used by EF Core when loading from the database.
        protected User() { }

        public User(string userId, string fullName)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            UserId = userId;
            FullName = fullName;
            Status = UserStatus.Active;
        }

        public bool HasPermission(UserPermission permission)
        {
            return Permissions.Contains(permission);
        }

        public virtual bool CanBeSuspended => true;

        public virtual void Activate()
        {
            Status = UserStatus.Active;
        }

        public void Suspend()
        {
            if (!CanBeSuspended)
                throw new InvalidOperationException($"The {GetRoleName()} account cannot be suspended.");

            Status = UserStatus.Suspended;
        }

        public abstract string GetRoleName();
    }
}
