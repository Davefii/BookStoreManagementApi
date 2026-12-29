using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class ResetPasswordRequest
    {
        [Required, StringLength(100, MinimumLength = 8)]
        public string NewPassword { get; init; } = "";
    }
}
