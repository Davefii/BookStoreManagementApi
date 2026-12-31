using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class Wilaya
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string NameAr { get; set; } = null!;

    public string NameFr { get; set; } = null!;

    public virtual ICollection<Commune> Communes { get; set; } = new List<Commune>();

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; } = new List<CustomerAddress>();

    public virtual DeliveryFee? DeliveryFee { get; set; }
}
