namespace WinterStats.Services.Database.Entities;

public class AgeCategory
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }

    public ICollection<Race> Races { get; set; } = new List<Race>();
}
