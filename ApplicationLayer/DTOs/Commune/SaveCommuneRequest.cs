using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Commune;

public class SaveCommuneRequest
{
    [Range(1, int.MaxValue)]
    public int WilayaId { get; init; }

    [Required, StringLength(150)]
    public string NameAr { get; init; } = "";

    [Required, StringLength(150)]
    public string NameFr { get; init; } = "";
}
