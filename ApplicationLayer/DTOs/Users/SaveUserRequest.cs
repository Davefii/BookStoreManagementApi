using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class SaveUserRequest
    {
        [Required]
        public string Email { get; init; } = null!;

        [Required, StringLength(200)]
        public string PasswordHash { get; set; } = null!;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
