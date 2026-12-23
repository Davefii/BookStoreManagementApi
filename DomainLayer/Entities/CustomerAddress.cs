using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class CustomerAddress
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int WilayaId { get; set; }

    public int CommuneId { get; set; }

    public string? Label { get; set; }

    public string AddressLine { get; set; } = null!;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Commune Commune { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Wilaya Wilaya { get; set; } = null!;
}
