using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class UpdateUserRequest
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = "";

        public bool IsActive { get; init; }

        [MinLength(1, ErrorMessage = "A user needs at least one role.")]
        public List<string> Roles { get; init; } = [];
    }
}
