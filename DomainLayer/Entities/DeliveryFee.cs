using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class DeliveryFee
{
    public int WilayaId { get; set; }

    public decimal Fee { get; set; }

    public bool IsActive { get; set; }

    public virtual Wilaya Wilaya { get; set; } = null!;
}
