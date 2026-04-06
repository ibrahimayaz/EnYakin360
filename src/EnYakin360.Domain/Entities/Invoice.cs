namespace EnYakin360.Domain.Entities;

public class Invoice : BaseEntity<Guid>
{
    public Guid SubscriptionId { get; set; }
    public string InvoiceNumber { get; set; } = null!;
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Description { get; set; } = null!;
    public string? PdfUrl { get; set; }
    public DateTime IssuedAt { get; set; }

    public Subscription Subscription { get; set; } = null!;
}
