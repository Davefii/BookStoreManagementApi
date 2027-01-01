using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.DeliveryFee;

public class UpdateDeliveryFeeRequest
{
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Fee { get; init; }

    public bool IsActive { get; init; }
}
