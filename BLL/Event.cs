
namespace BLL
{
    public class Event : IBLL.IEvent
    
    {
        DAL.IDAL.IEvent eventDAL;
        public Event(DAL.IDAL.IEvent eventDAL)
        {
            this.eventDAL = eventDAL;
        }
        public async Task<List<DTO.Event>> SelectAllEventsAsync()
        {
            var events = await eventDAL.selectAllEventsAsync();
            return converts.EventConverts.convertToDtoList(events);
        }
        
        public async Task<List<DTO.Event>> SelectTop10EventsAsync(DateTime date)
        {
            var events = await eventDAL.selectTop10EventsAsync(date);
            return converts.EventConverts.convertToDtoList(events);
        }
    }
}
