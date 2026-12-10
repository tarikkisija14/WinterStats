
namespace WinterStats.Model.Requests;

public class HillSearchObject : BaseSearchObject
{
    public int? VenueId { get; set; }
    public string? Name { get; set; }
    public HillCategory? Category { get; set; }
}

public class HillInsertRequest
{
    public int VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public HillCategory Category { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? FisHomologationNumber { get; set; }
}

public class HillUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public HillCategory Category { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? FisHomologationNumber { get; set; }
}
