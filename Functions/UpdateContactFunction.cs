using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using D365SalesAgent_Functions.Services;

namespace D365SalesAgent_Functions.Functions
{
    public class UpdateContactFunction
    {
        private readonly ILogger<UpdateContactFunction> _logger;
        private readonly DataverseService _dataverseService;

        public UpdateContactFunction(ILogger<UpdateContactFunction> logger, DataverseService dataverseService)
        {
            _logger = logger;
            _dataverseService = dataverseService;
        }
        [Function("UpdateContact")]
        public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "patch",
            Route ="contacts/{contactid}"
        )] HttpRequest req, string contactId)
        {
            try
            {
                if (!Guid.TryParse(contactId, out _))
                {
                    return new BadRequestObjectResult("Invalid contact GUID.");
                }
                using var reader = new StreamReader(req.Body);
                string jsonBody = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(jsonBody))
                {
                    return new BadRequestObjectResult("Request body cannot be empty.");
                }
                await _dataverseService.UpdateRecordAsync("contacts", contactId, jsonBody);

                return new OkObjectResult(new
                {
                    success = true,
                    message = "Contact record updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating contact.");
                return new ObjectResult(new
                {
                    success = false,
                    message = "Failed to update contact record."
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
