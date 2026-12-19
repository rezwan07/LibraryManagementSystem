using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Core.Exceptions
{
    public class UnauthorizedBorrowAccessException : LibraryException
    {
        public UnauthorizedBorrowAccessException(string message) : base(message, statusCode: 403)
        {
        }
    }
}
