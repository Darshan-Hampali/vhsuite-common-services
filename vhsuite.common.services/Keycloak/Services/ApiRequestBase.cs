

using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using vhsuite.common.services.Keycloak.Models;

namespace vhsuite.common.services.Keycloak.Services
{
    public abstract class ApiRequestBase
    {
        protected readonly HttpClient _httpClient;

        protected ApiRequestBase(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        protected async Task<KeycloakResponse<T>> PostAsync<T>(string relativeUrl, object body)
        {
            var resp = await _httpClient.PostAsJsonAsync(relativeUrl, body);
            return await BuildResponse<T>(resp);
        }


        protected async Task<KeycloakResponse<T>> PutAsync<T>(string relativeUrl, object body)
        {
            var resp = await _httpClient.PutAsJsonAsync(relativeUrl, body);
            return await BuildResponse<T>(resp);
        }


        protected async Task<KeycloakResponse<T>> GetAsync<T>(string relativeUrl)
        {
            var resp = await _httpClient.GetAsync(relativeUrl);
            return await BuildResponse<T>(resp);
        }


        protected async Task<KeycloakResponse<T>> DeleteAsync<T>(string relativeUrl)
        {
            var resp = await _httpClient.DeleteAsync(relativeUrl);
            return await BuildResponse<T>(resp);
        }


        private static async Task<KeycloakResponse<T>> BuildResponse<T>(HttpResponseMessage httpResponse)
        {

            var response = new KeycloakResponse<T>
            {
                Success = httpResponse.IsSuccessStatusCode,
                StatusCode = (int)httpResponse.StatusCode
            };

            string content = string.Empty;
            try
            {
                content = await httpResponse.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(content))
                {
                    if (typeof(T) == typeof(string))
                    {
                        response.Data = (T)(object)content!;
                    }
                    else
                    {
                        response.Data = JsonSerializer.Deserialize<T>(content,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }
            }
            catch { }

            if (!httpResponse.IsSuccessStatusCode)
            {
                response.Message = string.IsNullOrWhiteSpace(content) ? httpResponse.ReasonPhrase : content;
            }
            else
            {
                response.Message ??= "Success";
            }

            return response;
        }
    }
}