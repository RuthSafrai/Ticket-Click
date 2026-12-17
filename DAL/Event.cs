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

        // מחזירה את כל ההצגות מהמסד
        public async Task<List<models.Event>> selectAllEventsAsync()
        {
            return await db.Events.ToListAsync();
        }

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך, ממוינות לפי שעת התחלה
        public async Task<List<models.Event>> selectTop10EventsAsync(DateTime date)
        {
            return await db.Events.OrderBy(e => e.StartDateTime).Where(o=>o.IsActive==true && o.StartDateTime >= date).Take(10).ToListAsync();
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
