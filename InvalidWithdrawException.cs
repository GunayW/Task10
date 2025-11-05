using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task10
{
    internal class InvalidWithdrawException : Exception
    {
        public InvalidWithdrawException(string message) : base(message)
        {
        }
    }
}
