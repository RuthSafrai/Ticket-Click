using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    // הזמנה כפי שהיא מוחזרת ללקוח
    public class Order
    {
        public int Id { get; set; }

        // מספר ההזמנה שמוצג ללקוח, לדוגמה KB-123456
        public string OrderNumber { get; set; } = null!;

        public int EventId { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public bool NeedsAccessibility { get; set; }

        public bool TermsAccepted { get; set; }

        // המחיר הכולל של כל המושבים, מחושב בשרת
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        // מזהי המושבים בהזמנה
        public List<int> SeatIds { get; set; } = new List<int>();
    }
}
