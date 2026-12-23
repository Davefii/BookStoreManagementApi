using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Authors
{
    public class AuthorDto
    {
        public int Id { get; init; }
        public string FirstName { get; init; } = "";
        public string LastName { get; init; } = "";
        public string? Biography { get; init; }
        public string? ImagePath { get; init; }
    }
}
