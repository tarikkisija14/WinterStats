namespace WinterStats.Services.Database.Entities;

public class SeriesStanding
{
    public int Id { get; set; }
    public int SeriesClassificationId { get; set; }
    public int AthleteId { get; set; }
    public int Rank { get; set; }
    public decimal? TotalPoints { get; set; }
    public int? TotalTimeSeconds { get; set; }
    public int RacesScored { get; set; } = 0;

    public SeriesClassification SeriesClassification { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
}
