using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Users
{
    public class UserQuery
    {
        private int _page = 1;
        private int _pageSize = 20;

        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value switch { < 1 => 20, > 100 => 100, _ => value };
        }

        public string? Search { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}
