namespace EnYakin360.Domain.Entities;

public class District
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public string Name { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public City City { get; set; } = null!;
}
