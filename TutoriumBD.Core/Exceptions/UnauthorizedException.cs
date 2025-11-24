using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.Exceptions
{
    public class UnauthorizedException : DomainException
    {
        public UnauthorizedException(string message)
            : base(message, 401) { }
    }
}
