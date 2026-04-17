using Api.Models;

namespace Api.Services;

public interface IDataverseMetadataService
{
    Task<List<EntityInfo>> GetEntitiesAsync();
    Task<List<FieldInfo>> GetFieldsAsync(string entityName);
}
