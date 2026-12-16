using BLL.Exceptions;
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
        // מחזירה את מושבי האולם להצגה, עם מחיר וסטטוס תפוס/פנוי
        // זורקת NotFoundException: ההצגה לא קיימת (404)
        public async Task<List<DTO.EventSeat>> SelectSeatsForEventAsync(int eventId)
        {
            // 1. ההצגה קיימת (צריך אותה גם בשביל מחיר הבסיס)
            var ev = await eventDAL.selectEventByIdAsync(eventId);
            if (ev == null)
                throw new NotFoundException("ההצגה לא נמצאה");

            // 2. כל מושבי האולם + המושבים שנמכרו להצגה הזו
            var seats = await eventDAL.selectAllSeatsAsync();
            var takenSeatIds = (await eventDAL.selectTakenSeatIdsByEventAsync(eventId)).ToHashSet();

            // 3. בניית DTO לכל מושב
            return seats.Select(s => new DTO.EventSeat
            {
                SeatId = s.Id,
                RowNumber = s.RowNumber,
                SeatNumber = s.SeatNumber,
                IsAccessible = s.IsAccessible,
                ZoneName = s.Zone.Name,
                ZoneColor = s.Zone.Color,
                // אותה נוסחה כמו ב-CreateOrderAsync, כדי שהמחיר המוצג יהיה המחיר שישולם
                Price = Math.Round(ev.BasePrice * s.Zone.PriceMultiplier, 2),
                IsTaken = takenSeatIds.Contains(s.Id)
            }).ToList();
        }
    }
}
