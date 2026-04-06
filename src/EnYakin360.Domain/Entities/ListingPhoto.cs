namespace EnYakin360.Domain.Entities;

public class ListingPhoto : BaseEntity<Guid>
{
    public Guid ListingId { get; set; }
    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public int SortOrder { get; set; }

    public Listing Listing { get; set; } = null!;
}
