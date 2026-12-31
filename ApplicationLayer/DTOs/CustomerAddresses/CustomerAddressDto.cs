using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.CustomerAddresses
{
    public class CustomerAddressDto
    {
        public int Id { get; init; }
        public int CustomerId { get; init; }
        public int WilayaId { get; init; }
        public string WilayaNameAr { get; init; } = "";
        public string WilayaNameFr { get; init; } = "";
        public int CommuneId { get; init; }
        public string CommuneNameAr { get; init; } = "";
        public string CommuneNameFr { get; init; } = "";
        public string? Label { get; init; }
        public string AddressLine { get; init; } = "";
        public bool IsDefault { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
