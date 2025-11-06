namespace vhsuite.common.services.Keycloak.Models
{
    public class KeycloakUserCreateModel
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool Enabled { get; set; } = true;
        public bool EmailVerified { get; set; } = false;
        public string? GroupName { get; set; }
    }
}
