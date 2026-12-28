using System.Net.Http.Headers;
using System.Text;

namespace D365SalesAgent_Functions.Services
{
    public class DataverseService
    {
        private readonly HttpClient _httpClient;
        private readonly DataverseAuthService _authService;
        private readonly string _dataverseUrl;

        public DataverseService(HttpClient httpClient, DataverseAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
            _dataverseUrl = Environment.GetEnvironmentVariable("DataverseUrl")!.TrimEnd('/');
        }
        public async Task<string> GetRecordsAsync(string entitySetName, string query = "")
        {
            string accessToken = await _authService.GetAccesssTokenAsync();
            string url = $"{_dataverseUrl}/api/data/v9.2/{entitySetName}";

            if (!string.IsNullOrWhiteSpace(query))
            {
                url += $"?{query}";
            }
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("OData-Version", "4.0");
            request.Headers.Add("OData-MaxVersion", "4.0");

            using var response = await _httpClient.SendAsync(request);

            string responseBody = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            return responseBody;
        }

        public async Task<string> CreateRecordAsync(string entitySetName, string jsonBody)
        {
            string accessToken = await _authService.GetAccesssTokenAsync();
            string url = $"{_dataverseUrl}/api/data/v9.2/{entitySetName}";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("OData-Version", "4.0");
            request.Headers.Add("OData-MaxVersion", "4.0");

            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);

            string responseBody = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            return responseBody;
        }
        public async Task UpdateRecordAsync(string entitySetName, string recordId,string jsonBody)
        {
            string accessToken = await _authService.GetAccesssTokenAsync();
            string url = $"{_dataverseUrl}/api/data/v9.2/{entitySetName}({recordId})";

            using var request = new HttpRequestMessage(HttpMethod.Patch, url);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("OData-Version", "4.0");
            request.Headers.Add("OData-MaxVersion", "4.0");

            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

    }
}
