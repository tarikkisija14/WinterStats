namespace WinterStats.Services.Database.Entities;

public class Hill
{
    public int Id { get; set; }
    public int VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public HillCategory Category { get; set; }
    public decimal HillSize { get; set; }
    public decimal KPoint { get; set; }
    public decimal? MeterValue { get; set; }
    public decimal? GateFactorK { get; set; }
    public decimal? WindFactorK { get; set; }
    public string? FisHomologationNumber { get; set; }

    public Venue Venue { get; set; } = null!;
    public ICollection<HillProfileHistory> ProfileHistories { get; set; } = new List<HillProfileHistory>();
    public ICollection<RaceSjMetadata> RaceSjMetadatas { get; set; } = new List<RaceSjMetadata>();
}
