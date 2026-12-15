namespace IBLL
{
    public interface IEvent
    {
        public Task<List<DTO.Event>> SelectAllEventsAsync();
        public Task<List<DTO.Event>> SelectTop10EventsAsync(DateTime date);



    }
}
