using LibraryManagementSystem.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Core.Exceptions
{
    public class BorrowNotFoundException : LibraryException
    {
        public BorrowNotFoundException(string message) : base(message, statusCode: 404)
        {
        }
    }
}
