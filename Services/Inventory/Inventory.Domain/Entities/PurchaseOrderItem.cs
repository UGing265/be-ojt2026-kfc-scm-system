using System;
using System.Collections.Generic;

namespace Inventory.Domain.Entities;

public partial class PurchaseOrderItem
{
    public int Id { get; set; }

    public int? PurchaseOrderId { get; set; }

    public int? ProductId { get; set; }

    public decimal? OrderedQty { get; set; }

    public decimal? ReceivedQty { get; set; }

    public virtual Product? Product { get; set; }

    public virtual PurchaseOrder? PurchaseOrder { get; set; }
}
