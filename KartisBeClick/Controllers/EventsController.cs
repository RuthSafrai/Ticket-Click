using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : Controller
    {
        IBLL.IEvent EventBLL;
        public EventsController(IBLL.IEvent EventBLL)
        {
            this.EventBLL = EventBLL;
        }

        [HttpGet]
        public async Task<List<DTO.Event>> GetAllEvents()
        {
            return await EventBLL.SelectAllEventsAsync();
        }







    }

}
