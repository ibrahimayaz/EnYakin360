namespace EnYakin360.Domain.Entities;

public class CustomerProfile : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public int? CityId { get; set; }
    public int? DistrictId { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public City? City { get; set; }
    public District? District { get; set; }
    public ICollection<ServiceHistory> ServiceHistories { get; set; } = new List<ServiceHistory>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
