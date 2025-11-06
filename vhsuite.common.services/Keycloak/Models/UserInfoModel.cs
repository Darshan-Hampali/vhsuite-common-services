using System.Text.Json.Serialization;

namespace vhsuite.common.services.Keycloak.Models
{
    public class UserInfoModel
    {

        [JsonPropertyName("sub")]
        public string UserID { get; set; } = string.Empty;


        [JsonPropertyName("email_verified")]
        public bool EmailVerified { get; set; }

        [JsonPropertyName("preferred_username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;


        [JsonPropertyName("given_name")]
        public string FirstName { get; set; } = string.Empty;


        [JsonPropertyName("family_name")]
        public string LastName { get; set; } = string.Empty;
    }
}