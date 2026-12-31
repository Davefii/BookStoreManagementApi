using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.CustomerAddresses
{
    public class SaveCustomerAddressRequest
    {
        [Range(1, int.MaxValue)]
        public int WilayaId { get; init; }

        [Range(1, int.MaxValue)]
        public int CommuneId { get; init; }

        [StringLength(50)]
        public string? Label { get; init; }

        [Required, StringLength(300, MinimumLength = 5)]
        public string AddressLine { get; init; } = "";

        public bool IsDefault { get; init; }
    }
}
