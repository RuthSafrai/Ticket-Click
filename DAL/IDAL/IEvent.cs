using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IDAL
{
    // גישה למסד עבור הצגות, בשימוש ה-BLL
    public interface IEvent
    {
        // מחזירה את כל ההצגות, כולל מושבים פנויים ומחיר מינימלי
        public Task<List<projections.EventWithAvailability>> selectAllEventsAsync();

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך, כולל מושבים פנויים ומחיר מינימלי
        public Task<List<projections.EventWithAvailability>> selectTop10EventsAsync(DateTime date);

        // מחזירה את ההצגה לפי מזהה, או null אם היא לא קיימת
        public Task<models.Event?> selectEventByIdAsync(int id);
        // מחזירה את כל מושבי האולם, כולל האזור שלהם
        public Task<List<models.Seat>> selectAllSeatsAsync();

        // מחזירה את מזהי המושבים שכבר נמכרו להצגה
        public Task<List<int>> selectTakenSeatIdsByEventAsync(int eventId);
    }
}
