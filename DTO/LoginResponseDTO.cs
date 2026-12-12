using System.Text.Json.Serialization;

namespace StorySpoilTests.DTO
{
    public class LoginResponseDTO
    {
        [JsonPropertyName("userName")]
        public string? UserName { get; set; }

        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}   

