using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using D365SalesAgent_Functions.Services;

namespace D365SalesAgent_Functions.Functions;

public class GetContactsFunction
{
    private readonly ILogger<GetContactsFunction> _logger;
    private readonly DataverseService _dataverseService;

    public GetContactsFunction(ILogger<GetContactsFunction> logger, DataverseService dataverseService)
    {
        _logger = logger;
        _dataverseService = dataverseService;
    }

    [Function("GetContactsFunction")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route ="contacts"
        )] HttpRequest req)
    {
        try
        {
            _logger.LogInformation("Connecting to Dataverse.");

            string contacts = await _dataverseService.GetRecordsAsync("contacts", "$select=fullname,contactid");
            return new ContentResult
            {
                Content = contacts,
                ContentType = "application/json",
                StatusCode = 200
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the Dataverse request.");
            return new ObjectResult(new
            {
                success = false,
                message = "Dataverse request failed."
            })
            {
                StatusCode = 500
            };
        }
    }
}