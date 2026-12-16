using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace DTO
    {
        // מושב באולם עבור הצגה מסוימת: מיקום, אזור, מחיר והאם תפוס
        // מוחזר מ-GET api/Events/{eventId}/seats
        public class EventSeat
        {
            public int SeatId { get; set; }

            public int RowNumber { get; set; }

            public int SeatNumber { get; set; }

            public bool IsAccessible { get; set; }

            public string ZoneName { get; set; } = null!;

            // צבע האזור לתצוגה במפת המושבים, לדוגמה #FF0000
            public string ZoneColor { get; set; } = null!;

            // מחיר המושב להצגה הזו (מחיר בסיס של ההצגה * מכפיל האזור)
            public decimal Price { get; set; }

            // true אם המושב כבר נמכר להצגה הזו
            public bool IsTaken { get; set; }
        }
    
}
