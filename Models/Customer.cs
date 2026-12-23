namespace SystemManagementSystem.Models;

public partial class Customer
{
    public int CustomerId { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = new();
    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}
