using BLL.Exceptions;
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
        // GET api/Events/{eventId}/seats - מושבי האולם להצגה, עם מחיר וסטטוס תפוס/פנוי
        // 200 עם רשימת המושבים, 404 אם ההצגה לא קיימת
        [HttpGet("{eventId}/seats")]
        public async Task<IActionResult> GetSeatsForEvent(int eventId)
        {
            try
            {
                return Ok(await EventBLL.SelectSeatsForEventAsync(eventId));
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
