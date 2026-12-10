namespace WinterStats.Services.Database.Entities;

public class RaceWeather
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public decimal? AirTempC { get; set; }
    public decimal? SnowTempC { get; set; }
    public string? WindDescription { get; set; }
    public decimal? WindSpeedMs { get; set; }
    public string? SnowCondition { get; set; }
    public string? WeatherCondition { get; set; }

    public Race Race { get; set; } = null!;
}
