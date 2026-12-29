using DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // גישה למסד הנתונים עבור הצגות
    public class Event : IDAL.IEvent
    {
        KartisBeClickContext db;

        public Event(KartisBeClickContext db)
        {
            this.db = db;
        }

        // מחזירה את כל ההצגות מהמסד, כולל מושבים פנויים ומחיר מינימלי
        public async Task<List<projections.EventWithAvailability>> selectAllEventsAsync()
        {
            return await selectWithAvailability(db.Events).ToListAsync();
        }

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך, ממוינות לפי שעת התחלה,
        // כולל מושבים פנויים ומחיר מינימלי
        public async Task<List<projections.EventWithAvailability>> selectTop10EventsAsync(DateTime date)
        {
            var top10 = db.Events.OrderBy(e => e.StartDateTime).Where(o=>o.IsActive==true && o.StartDateTime >= date).Take(10);
            return await selectWithAvailability(top10).ToListAsync();
        }

        // Projection: Select שמחשב לכל הצגה את המושבים הפנויים והמחיר המינימלי.
        // מחזירה IQueryable, כלומר עדיין לא נשלחה שאילתה.
        // EF מתרגם את כל ה-Select לשאילתת SQL אחת עם תתי-שאילתות,
        // ולכן אין שאילתה נפרדת לכל הצגה (אין בעיית N+1)
        private IQueryable<projections.EventWithAvailability> selectWithAvailability(IQueryable<models.Event> events)
        {
            return events.Select(e => new projections.EventWithAvailability
            {
                Event = e,
                // מושב פנוי = אין לו OrderSeat להצגה הזו
                AvailableSeats = db.Seats.Count(s => !s.IsAccessible
                    && !s.OrderSeats.Any(os => os.EventId == e.Id)),
                AvailableAccessibleSeats = db.Seats.Count(s => s.IsAccessible
                    && !s.OrderSeats.Any(os => os.EventId == e.Id)),
                // אותה נוסחה כמו מחיר מושב (BasePrice × מקדם, מעוגל ל-2 ספרות).
                // (decimal?) ו-?? 0: אם אין אזורים, MIN מחזיר NULL ולא נזרקת שגיאה
                MinPrice = Math.Round(e.BasePrice * (db.Zones.Min(z => (decimal?)z.PriceMultiplier) ?? 0), 2)
            });
        }

        // מחזירה את ההצגה לפי מזהה, או null אם היא לא קיימת
        public async Task<models.Event?> selectEventByIdAsync(int id)
        {
            return await db.Events.FirstOrDefaultAsync(e => e.Id == id);
        }
        // Include ולא Lazy Loading: מחזירים את כל מושבי האולם, ולכל אחד צריך את Zone.
        // ב-Lazy Loading כל גישה ל-seat.Zone הייתה שולחת שאילתה נפרדת (בעיית N+1).
        // עם Include הכול מגיע בשאילתה אחת עם JOIN
        public async Task<List<models.Seat>> selectAllSeatsAsync()
        {
            return await db.Seats
                .Include(s => s.Zone)
                .OrderBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync();
        }

        // מחזירה את מזהי המושבים שכבר נמכרו להצגה הזו
        public async Task<List<int>> selectTakenSeatIdsByEventAsync(int eventId)
        {
            return await db.OrderSeats
                .Where(os => os.EventId == eventId)
                .Select(os => os.SeatId)
                .ToListAsync();
        }
    }
}
