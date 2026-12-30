using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Customers
{
    public class CustomerDto
    {
        public int Id { get; init; }
        public int UserId { get; init; }
        public string FullName { get; init; } = "";
        public string Phone { get; init; } = "";
        public string? Email { get; init; }
        public bool IsActive { get; init; }
        public int OrdersCount { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
