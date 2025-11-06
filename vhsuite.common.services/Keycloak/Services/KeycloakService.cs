
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using vhsuite.common.services.Keycloak.Models;

namespace vhsuite.common.services.Keycloak.Services
{
    

    public interface IKeycloakService
    {
        Task<KeycloakResponse<UserInfoModel>> GetUserInfoAsync(string accessToken);

        Task<KeycloakResponse<string>> CreateUserAsync(KeycloakUserCreateModel model);
        Task<KeycloakResponse<bool>> AssignUserToGroupAsync(string userId, string groupId);

        Task<KeycloakResponse<bool>> SendPasswordSetupEmailAsync(string userId);
        Task<KeycloakResponse<bool>> DeactivateUserAsync(string userId);
        Task<KeycloakResponse<string>> VerifyUserCredentialsAsync(string username, string password);
        Task<KeycloakResponse<List<KeycloakUserModel>>> SearchUserByEmailAsync(string email);

        Task<KeycloakResponse<bool>> UpdateUserAsync(string userId, KeycloakUserModel userDetails);

        Task<KeycloakResponse<List<KeycloakGroupModel>>> SearchGroupByNameAsync(string groupName);

        
        Task<KeycloakResponse<List<KeycloakUserModel>>> GetGroupMembersAsync(string groupId, int first = 0, int max = 100);

        Task<KeycloakResponse<bool>> RemoveUserFromGroupAsync(string userId, string groupId);
    }

    public class KeycloakService : ApiRequestBase, IKeycloakService
    {
        private readonly KeycloakSettings _settings;

        //  Assume ApiRequestBase has a constructor that accepts HttpClient
        public KeycloakService(HttpClient httpClient, KeycloakSettings settings) : base(httpClient)
        {
            _settings = settings;
        }

        private async Task<string> GetAdminTokenAsync()
        {
            var tokenEndpoint = $"{_settings.BaseUrl}/realms/{_settings.Realm}/protocol/openid-connect/token";
            var formData = new Dictionary<string, string>
            {
                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret,
                ["grant_type"] = "client_credentials"
            };

            var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(formData));
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("access_token").GetString()!;
        }

        

        public async Task<KeycloakResponse<string>> CreateUserAsync(KeycloakUserCreateModel model)
        {
            try
            {
                var token = await GetAdminTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users";
                var payload = new
                {
                    username = model.Username,
                    email = model.Email,
                    firstName = model.FirstName,
                    lastName = model.LastName,
                    enabled = model.Enabled,
                    emailVerified = model.EmailVerified,
                    attributes = new Dictionary<string, string?> { { "phoneNumber", model.PhoneNumber } }
                };

                var response = await _httpClient.PostAsJsonAsync(url, payload);

               
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new KeycloakResponse<string>($"Failed to create user: {response.ReasonPhrase}. Details: {errorContent}", false);
                }

                var location = response.Headers.Location?.ToString();
                var userId = location?.Split('/').Last() ?? string.Empty;

               
                if (!string.IsNullOrEmpty(model.GroupName))
                {
                   
                    var searchGroupResponse = await SearchGroupByNameAsync(model.GroupName);

                    if (searchGroupResponse.Success && searchGroupResponse.Data?.Count > 0)
                    {
                        
                        var targetGroup = searchGroupResponse.Data.FirstOrDefault(g =>
                            g.Name.Equals(model.GroupName, StringComparison.OrdinalIgnoreCase)
                        );

                        if (targetGroup != null)
                        {
                            await AssignUserToGroupAsync(userId, targetGroup.Id);
                        }
                        else
                        {
                            return new KeycloakResponse<string>(userId, $"User created, but group assignment failed: Exact group name '{model.GroupName}' not found.");
                        }
                    }
                    else if (!searchGroupResponse.Success)
                    {
                        return new KeycloakResponse<string>(userId, $"User created, but group assignment failed: Group search error: {searchGroupResponse.Message}");
                    }
                    else
                    {
                        return new KeycloakResponse<string>(userId, $"User created, but group '{model.GroupName}' not found.");
                    }
                }
               

                return new KeycloakResponse<string>(userId, "User created successfully");
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<string>(ex.Message, false);
            }
        }


        public async Task<KeycloakResponse<bool>> AssignUserToGroupAsync(string userId, string groupId)
        {
            try
            {
                var token = await GetAdminTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users/{userId}/groups/{groupId}";
                var resp = await _httpClient.PutAsync(url, null);


                return new KeycloakResponse<bool>(resp.IsSuccessStatusCode, resp.IsSuccessStatusCode ? "Group assigned" : "Failed");
            }
            catch (Exception ex)
            {

                return new KeycloakResponse<bool>(false, ex.Message);
            }
        }


        public async Task<KeycloakResponse<bool>> SendPasswordSetupEmailAsync(string userId)
        {
            try
            {
                var token = await GetAdminTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users/{userId}/execute-actions-email";
                var actions = new[] { "UPDATE_PASSWORD" };
                var resp = await _httpClient.PutAsJsonAsync(url, actions);

                return new KeycloakResponse<bool>(resp.IsSuccessStatusCode, resp.IsSuccessStatusCode ? "Password email sent" : "Failed to send email");
            }
            catch (Exception ex)
            {

                return new KeycloakResponse<bool>(false, ex.Message);
            }
        }


        public async Task<KeycloakResponse<bool>> DeactivateUserAsync(string userId)
        {
            try
            {
                var token = await GetAdminTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users/{userId}";
                var payload = new { enabled = false };
                var resp = await _httpClient.PutAsJsonAsync(url, payload);


                return new KeycloakResponse<bool>(resp.IsSuccessStatusCode, resp.IsSuccessStatusCode ? "User deactivated" : "Failed");
            }
            catch (Exception ex)
            {

                return new KeycloakResponse<bool>(false, ex.Message);
            }
        }

        public async Task<KeycloakResponse<string>> VerifyUserCredentialsAsync(string username, string password)
        {
            var tokenEndpoint = $"{_settings.BaseUrl}/realms/{_settings.Realm}/protocol/openid-connect/token";

            var formData = new Dictionary<string, string>
            {

                ["grant_type"] = "password",

                ["username"] = username,
                ["password"] = password,

                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret
            };

            try
            {
                var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(formData));

                if (response.IsSuccessStatusCode)
                {

                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                    string accessToken = json.GetProperty("access_token").GetString() ?? string.Empty;


                    return new KeycloakResponse<string>(accessToken, "Credentials verified successfully.");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                    response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {

                    return new KeycloakResponse<string>("Invalid username or password.", false);
                }


                return new KeycloakResponse<string>($"Keycloak server error: {response.StatusCode}", false);

            }
            catch (Exception ex)
            {

                return new KeycloakResponse<string>($"Verification failed due to error: {ex.Message}", false);
            }
        }

        public async Task<KeycloakResponse<UserInfoModel>> GetUserInfoAsync(string accessToken)
        {
            try
            {
                var userInfoEndpoint = $"{_settings.BaseUrl}/realms/{_settings.Realm}/protocol/openid-connect/userinfo";

                using var request = new HttpRequestMessage(HttpMethod.Get, userInfoEndpoint);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.SendAsync(request);


                var statusCode = (int)response.StatusCode;

                if (response.IsSuccessStatusCode)
                {
                    var userInfo = await response.Content.ReadFromJsonAsync<UserInfoModel>();

                    if (userInfo == null)
                    {
                        return new KeycloakResponse<UserInfoModel>(
                            data: null,
                            message: "Successfully reached Keycloak but received empty user info.",
                            statusCode: statusCode
                        )
                        { Success = false };
                    }


                    return new KeycloakResponse<UserInfoModel>(userInfo, "User info retrieved successfully.", statusCode);
                }
                else
                {

                    var errorContent = await response.Content.ReadAsStringAsync();


                    return new KeycloakResponse<UserInfoModel>(
                        data: default(UserInfoModel),
                        message: $"Failed to retrieve user info (HTTP {statusCode}): {errorContent}",
                        statusCode: statusCode
                    )
                    { Success = false };
                }
            }
            catch (Exception ex)
            {



                return new KeycloakResponse<UserInfoModel>(
                    data: default(UserInfoModel),
                    message: ex.Message,
                    statusCode: 500
                )
                { Success = false };
            }
        }


        public async Task<KeycloakResponse<List<KeycloakUserModel>>> SearchUserByEmailAsync(string email)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync();


                var encodedEmail = Uri.EscapeDataString(email);
                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users?email={encodedEmail}&exact=true";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return new KeycloakResponse<List<KeycloakUserModel>>(
                        data: default,
                        message: $"Failed to search user. Status: {response.StatusCode}",
                        statusCode: (int)response.StatusCode
                    )
                    { Success = false };
                }


                var users = await response.Content.ReadFromJsonAsync<List<KeycloakUserModel>>();

                return new KeycloakResponse<List<KeycloakUserModel>>(users!, "Search successful", (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<List<KeycloakUserModel>>(default, ex.Message, 500) { Success = false };
            }
        }


        public async Task<KeycloakResponse<bool>> UpdateUserAsync(string userId, KeycloakUserModel userDetails)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync();
                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users/{userId}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PutAsJsonAsync(url, userDetails);

                if (!response.IsSuccessStatusCode)
                {
                   
                    var errorContent = await response.Content.ReadAsStringAsync();

                    return new KeycloakResponse<bool>(
                        data: false,
                        message: $"Failed to update user. Status: {response.StatusCode}. Content: {errorContent}",
                        statusCode: (int)response.StatusCode
                    )
                    { Success = false };
                }

                return new KeycloakResponse<bool>(true, "User updated successfully.", (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<bool>(false, ex.Message, 500) { Success = false };
            }
        }

      
        public async Task<KeycloakResponse<List<KeycloakGroupModel>>> SearchGroupByNameAsync(string groupName)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync();

                var encodedGroupName = Uri.EscapeDataString(groupName);
                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/groups?search={encodedGroupName}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.GetAsync(url);
                var statusCode = (int)response.StatusCode;

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new KeycloakResponse<List<KeycloakGroupModel>>(
                        data: default,
                        message: $"Group search failed (HTTP {statusCode}). Content: {errorContent}",
                        statusCode: statusCode
                    )
                    { Success = false };
                }

                var groupModels = await response.Content.ReadFromJsonAsync<List<KeycloakGroupModel>>();

                return new KeycloakResponse<List<KeycloakGroupModel>>(groupModels!, "Group search successful.", statusCode);
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<List<KeycloakGroupModel>>(default, ex.Message, 500) { Success = false };
            }
        }

        public async Task<KeycloakResponse<List<KeycloakUserModel>>> GetGroupMembersAsync(string groupId, int first = 0, int max = 100)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync();

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/groups/{groupId}/members?first={first}&max={max}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.GetAsync(url);
                var statusCode = (int)response.StatusCode;

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new KeycloakResponse<List<KeycloakUserModel>>(
                        data: default,
                        message: $"Get group members failed (HTTP {statusCode}). Content: {errorContent}",
                        statusCode: statusCode
                    )
                    { Success = false };
                }

                var userModels = await response.Content.ReadFromJsonAsync<List<KeycloakUserModel>>();

                return new KeycloakResponse<List<KeycloakUserModel>>(userModels!, "Successfully retrieved group members.", statusCode);
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<List<KeycloakUserModel>>(default, ex.Message, 500) { Success = false };
            }
        }
       

        public async Task<KeycloakResponse<bool>> RemoveUserFromGroupAsync(string userId, string groupId)
        {
            try
            {
                var adminToken = await GetAdminTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var url = $"{_settings.BaseUrl}/admin/realms/{_settings.Realm}/users/{userId}/groups/{groupId}";

                var response = await _httpClient.DeleteAsync(url);

                var statusCode = (int)response.StatusCode;

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new KeycloakResponse<bool>(
                        data: false,
                        message: $"Failed to remove user from group (HTTP {statusCode}). Content: {errorContent}",
                        statusCode: statusCode
                    )
                    { Success = false };
                }

                return new KeycloakResponse<bool>(true, "User successfully removed from group.", statusCode);
            }
            catch (Exception ex)
            {
                return new KeycloakResponse<bool>(false, ex.Message, 500) { Success = false };
            }
        }
    }
}