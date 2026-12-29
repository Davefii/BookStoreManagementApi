using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class UserDto
    {
        public int Id { get; init; }
        public string Email { get; init; } = "";
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public List<string> Roles { get; init; } = [];
        public int? CustomerId { get; init; }
    }
}
