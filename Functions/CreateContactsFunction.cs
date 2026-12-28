using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using D365SalesAgent_Functions.Services;

namespace D365SalesAgent_Functions.Functions
{
    public class CreateContactsFunction
    {
        private readonly ILogger<CreateContactsFunction> _logger;
        private readonly DataverseService _dataverseService;

        public CreateContactsFunction(ILogger<CreateContactsFunction> logger, DataverseService dataverseService)
        {
            _logger = logger;
            _dataverseService = dataverseService;
        }
        [Function("CreateContact")]
        public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route ="contacts"
        )] HttpRequest req)
        {
            try
            {
                using var reader = new StreamReader(req.Body);
                string jsonBody = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(jsonBody))
                {
                    return new BadRequestObjectResult("Request body cannot be empty.");
                }
                string result = await _dataverseService.CreateRecordAsync("contacts", jsonBody);

                return new ContentResult
                {
                    StatusCode = 201,
                    Content = result,
                    ContentType = "application/json"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating contact.");
                return new ObjectResult(new
                {
                    success = false,
                    message = "Failed to create contact record."
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
