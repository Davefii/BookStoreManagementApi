using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Exceptions
{
    public class NotFoundException(string message) : Exception(message);
}
