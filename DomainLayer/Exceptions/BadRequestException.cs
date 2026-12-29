using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Exceptions
{
    public class BadRequestException(string message) : Exception(message);
}
