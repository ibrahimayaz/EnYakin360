namespace EnYakin360.Domain.Entities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int PlateCode { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<District> Districts { get; set; } = new List<District>();
}
