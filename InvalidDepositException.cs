using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task10
{
    internal class InvalidDepositException : Exception
    {
        public InvalidDepositException(string message) : base(message)
        {
        }
    }
}
