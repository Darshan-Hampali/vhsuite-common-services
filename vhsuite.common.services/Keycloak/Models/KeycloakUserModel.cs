

using System.Collections.Generic;

namespace vhsuite.common.services.Keycloak.Models
{
    public class KeycloakUserModel
    {
        public string Id { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        //public Dictionary<string, List<string>>? Attributes { get; set; }

       
        //public List<string>? Groups { get; set; }

        public bool EmailVerified { get; set; }

        //public List<string>? RealmRoles { get; set; }

        //public Dictionary<string, List<string>>? ClientRoles { get; set; }
    }
}