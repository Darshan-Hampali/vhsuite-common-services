
namespace vhsuite.common.services.Keycloak.Models
{
  
    public class KeycloakResponse<T>
    {
        public KeycloakResponse()
        {
            Success = true;
        }

        public KeycloakResponse(string? message, bool success = true)
        {
            Success = success;
            Message = message;
        }

        public KeycloakResponse(T data, string? message = null, int statusCode = 200)
        {
            Success = true;
            Message = message;
            Data = data;
            StatusCode = statusCode;
        }

        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<string>? ValidationErrors { get; set; }
        public T? Data { get; set; }
        public int StatusCode { get; set; }
    }
}