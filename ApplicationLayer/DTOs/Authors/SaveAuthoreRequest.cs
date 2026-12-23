using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Authors
{
    public class SaveAuthorRequest
    {
        [Required, StringLength(100)]
        public string FirstName { get; init; } = "";

        [Required, StringLength(100)]
        public string LastName { get; init; } = "";

        [StringLength(4000)]
        public string? Biography { get; init; }
    }
}
