namespace WinterStats.Services.Database.Entities;

public class DataSource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DataSourceType SourceType { get; set; }
    public string? BaseUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
