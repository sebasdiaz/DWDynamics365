namespace Api.Models;

public class EntityInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Source { get; set; } = string.Empty; // "FnO" or "Dataverse"
}
