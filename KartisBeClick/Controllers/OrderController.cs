using BLL.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    // API להזמנות: api/Order
    // ממיר את ה-exceptions של ה-BLL לקודי סטטוס של HTTP
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        IBLL.IOrder OrderBLL;

        public OrderController(IBLL.IOrder OrderBLL)
        {
            this.OrderBLL = OrderBLL;
        }

        // GET api/Order - מחזיר את כל ההזמנות
        [HttpGet]
        public async Task<List<DTO.Order>> GetAllOrders()
        {
            return await OrderBLL.GetAllOrdersAsync();
        }

        // GET api/Order/GetOrderByOrderNumberAndEmail - חיפוש הזמנה
        // מחזיר 200 עם ההזמנה, או 404 אם היא לא קיימת
        [HttpGet("GetOrderByOrderNumberAndEmail")]
        public async Task<IActionResult> GetOrderByOrderNumberAndEmail(string orderNumber, string email)
        {
            try
            {
                return Ok(await OrderBLL.GetOrderByOrderNumberAndEmailAsync(orderNumber, email));
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // POST api/Order - יצירת הזמנה חדשה להצגה
        // 201 נוצרה, 400 הופר חוק עסקי, 404 ההצגה לא נמצאה, 409 מושבים תפוסים
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] DTO.CreateOrder dto)
        {
            try
            {
                var order = await OrderBLL.CreateOrderAsync(dto);
                return StatusCode(201, order);
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (ConflictException ex) { return Conflict(new { message = ex.Message, seatIds = ex.SeatIds }); }
            catch (BusinessException ex) { return BadRequest(new { message = ex.Message }); }
        }
        // PUT api/Order/{orderNumber} - עריכת הזמנה קיימת
        // 200 עודכנה, 400 הופר חוק עסקי, 404 ההזמנה לא נמצאה
        [HttpPut("{orderNumber}")]
        public async Task<IActionResult> UpdateOrder(string orderNumber, [FromBody] DTO.UpdateOrder dto)
        {
            try
            {
                return Ok(await OrderBLL.UpdateOrderAsync(orderNumber, dto));
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (BusinessException ex) { return BadRequest(new { message = ex.Message }); }
        }
        // DELETE api/Order/{orderNumber}?email=... - ביטול הזמנה
        // 204 נמחקה, 400 נשארו פחות מ-24 שעות להצגה, 404 ההזמנה לא נמצאה
        [HttpDelete("{orderNumber}")]
        public async Task<IActionResult> DeleteOrder(string orderNumber, [FromQuery] string email)
        {
            try
            {
                await OrderBLL.DeleteOrderAsync(orderNumber, email);
                return NoContent();
            }
            catch (NotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (BusinessException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
