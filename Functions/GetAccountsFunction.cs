using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using D365SalesAgent_Functions.Services;

namespace D365SalesAgent_Functions.Functions;

public class GetAccountsFunction
{
    private readonly ILogger<GetAccountsFunction> _logger;
    private readonly DataverseService _dataverseService;

    public GetAccountsFunction(ILogger<GetAccountsFunction> logger, DataverseService dataverseService)
    {
        _logger = logger;
        _dataverseService = dataverseService;
    }

    [Function("GetAccountsFunction")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route ="accounts"
        )] HttpRequest req)
    {
        try
        {
            _logger.LogInformation("Connecting to Dataverse.");

            string acocunts = await _dataverseService.GetRecordsAsync("accounts","$select=name,accountid");
            return new ContentResult
            {
                Content = acocunts,
                ContentType = "application/json",
                StatusCode = 200
            }; 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the Dataverse request.");
            return new ObjectResult(new{
                success = false,
                message = "Dataverse request failed."
            })
            {
                StatusCode = 500
            };
        }
    }
}