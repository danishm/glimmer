using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Glimmer.Models;

namespace Glimmer.Services
{
    public class LLUHttpClient : IDisposable
    {
        private const string LLUUrl = "https://api.libreview.io";
        private const string LLULoginEndpoint = "llu/auth/login";
        private const string LLUConnectionsEndpoint = "llu/connections";
        private const string LLUGraphEndpoint = "llu/connections/{0}/graph";

        private readonly System.Net.Http.HttpClient _httpClient;
        private readonly string _email;
        private readonly string _password;

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

        public LLUHttpClient(string email, string password)
        {
            _email = email ?? throw new ArgumentNullException(nameof(email));
            _password = password ?? throw new ArgumentNullException(nameof(password));
            _httpClient = new System.Net.Http.HttpClient
            {
                BaseAddress = new Uri(LLUUrl)
            };
            AddCommonHeaders(_httpClient);
        }

        public async Task<LLULoginResponse> LoginAsync()
        {
            var loginData = new
            {
                email = _email,
                password = _password
            };

            using var response = await _httpClient.PostAsJsonAsync(LLULoginEndpoint, loginData).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new LibreLinkUpException($"Login failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {content}");
            }

            if (!string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("<"))
            {
                throw new LibreLinkUpException($"Login returned non-JSON response. Status {(int)response.StatusCode}. Body starts with '<'. Body: {content}");
            }

            var responseBody = JsonSerializer.Deserialize<LLULoginResponse>(content, JsonOptions);
            if (responseBody == null)
            {
                throw new LibreLinkUpException("Login returned empty or invalid JSON.");
            }

            if (responseBody.Error != null)
            {
                throw new LibreLinkUpException($"Login API error: {responseBody.Error.Message}");
            }

            return responseBody;
        }

        public async Task<LLUConnectionsResponse> GetConnectionsAsync(LLLULoginResponseAuthTicket ticket, string userId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, LLUConnectionsEndpoint);
            AddAuthenticationHeaders(request, ticket.Token, userId);

            using var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new LibreLinkUpException($"GetConnections failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {content}");
            }

            if (!string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("<"))
            {
                throw new LibreLinkUpException($"GetConnections returned non-JSON response. Status {(int)response.StatusCode}. Body starts with '<'. Body: {content}");
            }

            var result = JsonSerializer.Deserialize<LLUConnectionsResponse>(content, JsonOptions);
            return result ?? throw new LibreLinkUpException("Null or invalid JSON received from connections endpoint");
        }

        public async Task<LLUConnectionsGraphResponse> GetGraphAsync(LLLULoginResponseAuthTicket ticket, string patientId)
        {
            var endpoint = string.Format(LLUGraphEndpoint, patientId);
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            AddAuthenticationHeaders(request, ticket.Token, patientId);

            using var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new LibreLinkUpException($"GetGraph failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {content}");
            }

            if (!string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("<"))
            {
                throw new LibreLinkUpException($"GetGraph returned non-JSON response. Status {(int)response.StatusCode}. Body starts with '<'. Body: {content}");
            }

            var result = JsonSerializer.Deserialize<LLUConnectionsGraphResponse>(content, JsonOptions);
            return result ?? throw new LibreLinkUpException("Null or invalid JSON received from graph endpoint");
        }

        private static void AddCommonHeaders(System.Net.Http.HttpClient client)
        {
            // 'Content-Type' is a content header and must not be added to DefaultRequestHeaders.
            // Use Accept for desired response media type and CacheControl property for cache directives.
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue
            {
                NoCache = true
            };

            client.DefaultRequestHeaders.Add("product", "llu.android");
            client.DefaultRequestHeaders.Add("version", "4.16.0");

            // some servers return HTML error pages — having a user agent can reduce surprises from intermediate proxies
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Glimmer/1.0");
        }

        private static void AddAuthenticationHeaders(HttpRequestMessage request, string token, string userId)
        {
            request.Headers.Add("authorization", $"Bearer {token}");
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(userId));
            request.Headers.Add("account-id", Convert.ToHexString(hash).ToLower());
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }

    public class LibreLinkUpException : Exception
    {
        public LibreLinkUpException(string message) : base(message) { }
    }
}
