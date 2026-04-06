namespace EnYakin360.Domain.Entities;

public abstract class AuditableEntity : BaseEntity
{
    public Guid? CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
}

public abstract class AuditableEntity<TKey> : AuditableEntity
{
    public TKey Id { get; set; } = default!;
}
