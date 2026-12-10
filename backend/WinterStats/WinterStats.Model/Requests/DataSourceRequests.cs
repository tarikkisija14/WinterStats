using WinterStats.Model.Enums;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class DataSourceSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public DataSourceType? SourceType { get; set; }
    public bool? IsActive { get; set; }
}

public class DataSourceInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public DataSourceType SourceType { get; set; }
    public string? BaseUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DataSourceUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public DataSourceType SourceType { get; set; }
    public string? BaseUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
