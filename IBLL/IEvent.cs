namespace IBLL
{
    public interface IEvent
    {
        public Task<List<DTO.Event>> SelectAllEventsAsync();
        
    }
}
