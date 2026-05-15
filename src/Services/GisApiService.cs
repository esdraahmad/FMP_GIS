using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using UnifierGISModule.Models;

namespace UnifierGISModule.Services
{
    public class GisApiService
    {
        private readonly HttpClient   _http;
        private readonly GisApiConfig _config;
        private readonly ILogger<GisApiService> _logger;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy        = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition      = JsonIgnoreCondition.WhenWritingNull,
        };

        public GisApiService(HttpClient http, GisApiConfig config, ILogger<GisApiService> logger)
        {
            _http   = http;
            _config = config;
            _logger = logger;

            var creds = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{config.IntegrationUser}:{config.IntegrationPassword}"));
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", creds);
            _http.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _http.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);
        }

        public async Task<GisExchangeResponse?> ExchangeTokenAsync(
            GisExchangeRequest request, string correlationId)
        {
            var url     = $"{_config.BaseUrl}/api/v1/token/exchange";
            var json    = JsonSerializer.Serialize(request, JsonOpts);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Remove("X-Request-ID");
            _http.DefaultRequestHeaders.Add("X-Request-ID", correlationId);

            _logger.LogInformation("GIS exchange: {Email} project {Project}",
                request.UserDetails.Email, request.ProjectId);
            try
            {
                var response = await _http.PostAsync(url, content);
                var body     = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("GIS exchange failed {Status}: {Body}", response.StatusCode, body);
                    return null;
                }
                return JsonSerializer.Deserialize<GisExchangeResponse>(body, JsonOpts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GIS exchange exception: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<bool> HealthCheckAsync()
        {
            try { return (await _http.GetAsync($"{_config.BaseUrl}/api/v1/health")).IsSuccessStatusCode; }
            catch { return false; }
        }
    }
}
