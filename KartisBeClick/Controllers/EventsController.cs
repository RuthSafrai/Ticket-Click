using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    // API להצגות: api/Events
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : Controller
    {
        IBLL.IEvent EventBLL;

        public EventsController(IBLL.IEvent EventBLL)
        {
            this.EventBLL = EventBLL;
        }

        // GET api/Events - מחזיר את כל ההצגות
        [HttpGet]
        public async Task<List<DTO.Event>> GetAllEvents()
        {
            return await EventBLL.SelectAllEventsAsync();
        }

        // GET api/Events/top10?date=... - מחזיר את 10 ההצגות הפעילות הקרובות מהתאריך
        [HttpGet("top10")]
        public async Task<List<DTO.Event>> GetTop10Events([FromQuery] DateTime date)
        {
            return await EventBLL.SelectTop10EventsAsync(date);
        }
    }
}
