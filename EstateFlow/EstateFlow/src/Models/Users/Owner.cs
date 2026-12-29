using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;

namespace EstateFlow.src.Models.Users
{
    public class Owner : User
    {
        private static readonly IReadOnlyCollection<UserPermission>
            _permissions = Array.AsReadOnly(new[]
            {
                UserPermission.BrowseProperties,
                UserPermission.ManageOwnProperties
            });

        private readonly List<Property> _properties = new();

        public IReadOnlyCollection<Property> Properties => _properties;

        private Owner() { }

        public Owner(string userId, string fullName) : base(userId, fullName)
        {
        }

        public override IReadOnlyCollection<UserPermission> Permissions
        {
            get { return _permissions; }
        }

        public override string GetRoleName()
        {
            return "Owner";
        }
    }
}
