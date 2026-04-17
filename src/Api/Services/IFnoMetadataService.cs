using Api.Models;

namespace Api.Services;

public interface IFnoMetadataService
{
    Task<List<EntityInfo>> GetEntitiesAsync();
    Task<List<FieldInfo>> GetFieldsAsync(string entityName);
}
