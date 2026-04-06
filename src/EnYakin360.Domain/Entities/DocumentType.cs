namespace EnYakin360.Domain.Entities;

public class DocumentType : BaseEntity<int>
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsRequired { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<ServiceProviderDocument> Documents { get; set; } = new List<ServiceProviderDocument>();
}
