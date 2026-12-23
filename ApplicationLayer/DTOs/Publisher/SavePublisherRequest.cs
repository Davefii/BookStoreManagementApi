using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Publisher;

public class SavePublisherRequest
{
    [Required, StringLength(150)]
    public string Name { get; init; } = "";

    [StringLength(1000)]
    public string? Description { get; init; }
}
