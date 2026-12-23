using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Wilaya;

public class SaveWilayaRequest
{
    [Required, StringLength(10)]
    public string Code { get; init; } = "";

    [Required, StringLength(100)]
    public string NameAr { get; init; } = "";

    [Required, StringLength(100)]
    public string NameFr { get; init; } = "";
}
