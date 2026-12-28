using Microsoft.Identity.Client;

namespace D365SalesAgent_Functions.Services
{
    public class DataverseAuthService
    {
        private readonly string _tenantId;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _dataverseUrl;

        public DataverseAuthService()
        {
            _tenantId = Environment.GetEnvironmentVariable("TenantId")!;
            _clientId = Environment.GetEnvironmentVariable("ClientId")!;
            _clientSecret = Environment.GetEnvironmentVariable("ClientSecret")!;
            _dataverseUrl = Environment.GetEnvironmentVariable("DataverseUrl")!.TrimEnd('/');
        }
        public async Task<string> GetAccesssTokenAsync()
        {
            var app = ConfidentialClientApplicationBuilder.Create(_clientId)
            .WithClientSecret(_clientSecret)
            .WithAuthority($"https://login.microsoftonline.com/{_tenantId}")
            .Build();

            var result = await app.AcquireTokenForClient(new[] { $"{_dataverseUrl}/.default" }).ExecuteAsync();
            return result.AccessToken;
        }
    }
}
