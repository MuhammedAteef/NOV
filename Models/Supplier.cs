using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SystemManagementSystem.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = new();
    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
}
