using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; init; } = "";
        public DateTime ExpiresAtUtc { get; init; }
        public string Email { get; init; } = "";
        public List<string> Roles { get; init; } = [];
    }
}
