using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Auth
{
    public class LoginRequest
    {
        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; init; } = "";

        [Required, StringLength(50)]
        public string Password { get; init; } = "";
    }
}
