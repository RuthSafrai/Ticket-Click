using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IDAL
{
    // גישה למסד עבור הזמנות ומושבים, בשימוש ה-BLL
    public interface IOrder
    {
        // מחזירה הזמנה לפי מספר הזמנה ומייל (כולל המושבים), או null
        public Task<models.Order> selectOrderByOrderNumberAndEmailAsync(string orderNumber, string email);

        // מחזירה את המושבים לפי המזהים, כולל האזור שלהם
        public Task<List<models.Seat>> selectSeatsByIdsAsync(List<int> seatIds);

        // מחזירה אילו מהמושבים כבר נמכרו להצגה
        public Task<List<int>> selectTakenSeatIdsAsync(int eventId, List<int> seatIds);

        // בודקת אם מספר ההזמנה כבר בשימוש
        public Task<bool> isOrderNumberExistsAsync(string orderNumber);

        // שומרת הזמנה חדשה יחד עם המושבים שלה
        public Task<models.Order> addOrderAsync(models.Order order);

        // מחזירה אילו מהמושבים כבר נמכרו להצגה בהזמנות אחרות (לא כולל ההזמנה הנתונה)
        public Task<List<int>> selectSeatIdsTakenByOtherOrdersAsync(int eventId, List<int> seatIds, int orderId);

        // שומרת את השינויים בהזמנה קיימת, ומוחקת את המושבים שהוסרו ממנה
        public Task updateOrderAsync(models.Order order, List<models.OrderSeat> seatsToRemove);

        // מוחקת הזמנה יחד עם המושבים שלה
        public Task deleteOrderAsync(models.Order order);
    }
}
