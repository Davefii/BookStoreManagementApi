using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string FullName { get; init; } = "";

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = "";

        [Required, RegularExpression(@"^(\+213|0)\d{8,9}$", ErrorMessage = "Invalid Algerian phone number.")]
        public string Phone { get; init; } = "";

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; init; } = "";
    }
}
