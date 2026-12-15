
namespace BLL
{
    // לוגיקה עסקית להצגות: מקבלת נתונים מה-DAL וממירה ל-DTO
    public class Event : IBLL.IEvent
    {
        DAL.IDAL.IEvent eventDAL;

        public Event(DAL.IDAL.IEvent eventDAL)
        {
            this.eventDAL = eventDAL;
        }

        // מחזירה את כל ההצגות
        public async Task<List<DTO.Event>> SelectAllEventsAsync()
        {
            var events = await eventDAL.selectAllEventsAsync();
            return converts.EventConverts.convertToDtoList(events);
        }

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך שהתקבל
        public async Task<List<DTO.Event>> SelectTop10EventsAsync(DateTime date)
        {
            var events = await eventDAL.selectTop10EventsAsync(date);
            return converts.EventConverts.convertToDtoList(events);
        }
    }
}
