using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class CreateUserRequest
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = "";

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; init; } = "";

        [MinLength(1, ErrorMessage = "A user needs at least one role.")]
        public List<string> Roles { get; init; } = [];

        // Required only when the roles include "Customer" (the service checks this)
        [StringLength(150)]
        public string? FullName { get; init; }

        [RegularExpression(@"^(\+213|0)\d{8,9}$", ErrorMessage = "Invalid Algerian phone number.")]
        public string? Phone { get; init; }
    }
}
