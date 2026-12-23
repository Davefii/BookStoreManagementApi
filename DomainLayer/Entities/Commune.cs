using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class Commune
{
    public int Id { get; set; }

    public int WilayaId { get; set; }

    public string NameAr { get; set; } = null!;

    public string NameFr { get; set; } = null!;

    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; } = new List<CustomerAddress>();

    public virtual Wilaya Wilaya { get; set; } = null!;
}
