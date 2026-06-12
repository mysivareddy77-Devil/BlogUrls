using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AadhakiloBackOffice.Services
{
    public class APIService
    {
        public string Host { get; private set; }
        public string LocalHost { get; private set; }

        public string APICred { get; private set; }

        private readonly IConfiguration _configuration;
        public static string JwtToken { get; set; }

        public APIService(IConfiguration configuration)
        {
            _configuration = configuration;
            Host = _configuration["BaseURL:Host"];
            LocalHost = _configuration["BaseURL:LocalHost"];
            APICred = _configuration["BaseURL:APICred"];

        }

        public async Task<string> GetAPI(string endpoint)
        {
            try
            {
                //JwtToken = await GetToken();

                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
                string url = $"{LocalHost}{endpoint}";

                // ✅ Add JWT Token to request header
                if (!string.IsNullOrEmpty(JwtToken))
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", JwtToken);
                }

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        public async Task<string> PostAPI<T>(string endpoint, T data)
        {
            try
            {
                JwtToken = await GetToken();

                string url = $"{LocalHost}{endpoint}";

                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

                // ✅ Add JWT Token to request header
                if (!string.IsNullOrEmpty(JwtToken))
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", JwtToken);
                }

                var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        public async Task<string> GetToken()
        {
            string url = $"{LocalHost}AadhakiloBackOffice/login";

            string base64Credentials = APICred;

            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

                // Corrected here: use empty string instead of null
                var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                // Step 2: Add Authorization header
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", base64Credentials);

                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var tokenResult = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                    return tokenResult.token;
                }
                else
                {
                    // Optionally log or handle error
                    return "";
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                return "";
            }
        }
    }

    public class TokenResponse
    {
        public string token { get; set; }
    }
}
