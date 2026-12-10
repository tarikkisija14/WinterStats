using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class AgeCategorySearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public string? Code { get; set; }
}

public class AgeCategoryInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
}

public class AgeCategoryUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
}
