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
        // מחזירה את כל ההצגות
        public Task<List<models.Event>> selectAllEventsAsync();

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך
        public Task<List<models.Event>> selectTop10EventsAsync(DateTime date);

        // מחזירה את ההצגה לפי מזהה, או null אם היא לא קיימת
        public Task<models.Event?> selectEventByIdAsync(int id);
    }
}
