using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Exceptions
{
    // הופר חוק עסקי. הקונטרולר מחזיר 400
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }

    // הדבר המבוקש לא קיים. הקונטרולר מחזיר 404
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // מושבים כבר תפוסים. הקונטרולר מחזיר 409
    public class ConflictException : Exception
    {
        // מזהי המושבים שכבר תפוסים (יכול להיות ריק)
        public List<int> SeatIds { get; }

        public ConflictException(string message, List<int>? seatIds = null) : base(message)
        {
            SeatIds = seatIds ?? new List<int>();
        }
    }
}
