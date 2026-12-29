using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IPasswordService
    {
        string Hash(string password);
        bool Verify(string hash, string password);
    }
}
