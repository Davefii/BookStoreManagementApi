namespace ApplicationLayer.DTOs.DeliveryFee;

public class DeliveryFeeDTO
{
    public int WilayaId { get; init; }
    public decimal Fee { get; init; }
    public bool IsActive { get; init; }
}
