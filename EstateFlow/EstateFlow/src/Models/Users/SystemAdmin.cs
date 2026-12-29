using EstateFlow.src.Models.Enums;

namespace EstateFlow.src.Models.Users
{
    public class SystemAdmin : User
    {
        private static readonly IReadOnlyCollection<UserPermission>
            _permissions = Array.AsReadOnly(new[]
            {
                UserPermission.BrowseProperties,
                UserPermission.ManageAllProperties
            });

        private SystemAdmin() { }

        public SystemAdmin(string userId, string fullName) : base(userId, fullName)
        {
        }

        public override IReadOnlyCollection<UserPermission> Permissions
        {
            get { return _permissions; }
        }

        public override string GetRoleName()
        {
            return "System Admin";
        }

        public override bool CanBeSuspended => false;
    }
}
