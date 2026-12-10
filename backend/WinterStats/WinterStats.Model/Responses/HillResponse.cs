
namespace WinterStats.Model.Responses;

public class HillResponse
{
    public int Id { get; set; }
    public int VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public HillCategory Category { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? FisHomologationNumber { get; set; }
}
