using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Exceptions
{
    public class OverCapacityException : Exception
    {
        public OverCapacityException(string message) : base(message) { }
    }
}
