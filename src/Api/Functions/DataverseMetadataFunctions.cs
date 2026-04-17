using Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Api.Functions;

public class DataverseMetadataFunctions
{
    private readonly IDataverseMetadataService _dvService;
    private readonly ILogger<DataverseMetadataFunctions> _logger;

    public DataverseMetadataFunctions(IDataverseMetadataService dvService, ILogger<DataverseMetadataFunctions> logger)
    {
        _dvService = dvService;
        _logger = logger;
    }

    [Function("GetDataverseEntities")]
    public async Task<IActionResult> GetEntities(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "dv/entities")] HttpRequest req)
    {
        try
        {
            var entities = await _dvService.GetEntitiesAsync();
            return new OkObjectResult(entities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Dataverse entities");
            return new ObjectResult(new { error = "Failed to fetch Dataverse entities", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetDataverseFields")]
    public async Task<IActionResult> GetFields(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "dv/fields/{entityName}")] HttpRequest req,
        string entityName)
    {
        try
        {
            var fields = await _dvService.GetFieldsAsync(entityName);
            if (fields.Count == 0)
                return new NotFoundObjectResult(new { error = $"Entity '{entityName}' not found in Dataverse" });

            return new OkObjectResult(fields);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Dataverse fields for {Entity}", entityName);
            return new ObjectResult(new { error = $"Failed to fetch fields for {entityName}", details = ex.Message })
            {
                StatusCode = 500
            };
        }
    }
}
