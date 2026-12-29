namespace IBLL
{
    // לוגיקה עסקית להצגות, בשימוש הקונטרולר
    public interface IEvent
    {
        // מחזירה את כל ההצגות
        public Task<List<DTO.Event>> SelectAllEventsAsync();

        // מחזירה את 10 ההצגות הפעילות הקרובות מהתאריך שהתקבל
        public Task<List<DTO.Event>> SelectTop10EventsAsync(DateTime date);
        // מחזירה את מושבי האולם להצגה, עם מחיר וסטטוס תפוס/פנוי
        public Task<List<DTO.EventSeat>> SelectSeatsForEventAsync(int eventId);
    }
}
