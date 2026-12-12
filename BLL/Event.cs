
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
    }
}
