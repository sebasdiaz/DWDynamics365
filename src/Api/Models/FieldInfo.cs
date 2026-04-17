namespace Api.Models;

public class FieldInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsKey { get; set; }
    public bool IsRequired { get; set; }
    public int? MaxLength { get; set; }
    public string? Description { get; set; }
}
