using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.Exceptions
{
    public class ConflictException : DomainException
    {
        public ConflictException(string message)
            : base(message, 409) { }
    }
}
