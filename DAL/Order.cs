using DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // גישה למסד הנתונים עבור הזמנות ומושבים
    public class Order: IDAL.IOrder
    {
        KartisBeClickContext db;

        public Order(KartisBeClickContext db)
        {
            this.db = db;
        }

        // מחזירה הזמנה לפי מספר הזמנה ומייל, כולל המושבים שלה,
        // או null אם היא לא קיימת
        public async Task<models.Order> selectOrderByOrderNumberAndEmailAsync(string orderNumber, string email)
        {
            return await db.Orders
                .Include(o => o.OrderSeats)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && o.Email == email);
        }

        // מחזירה את המושבים לפי המזהים, כולל האזור (נדרש לחישוב המחיר)
        public async Task<List<models.Seat>> selectSeatsByIdsAsync(List<int> seatIds)
        {
            return await db.Seats.Include(s => s.Zone).Where(s => seatIds.Contains(s.Id)).ToListAsync();
        }

        // מחזירה אילו מהמושבים כבר נמכרו להצגה הזו
        public async Task<List<int>> selectTakenSeatIdsAsync(int eventId, List<int> seatIds)
        {
            return await db.OrderSeats
                .Where(os => os.EventId == eventId && seatIds.Contains(os.SeatId))
                .Select(os => os.SeatId)
                .ToListAsync();
        }

        // בודקת אם כבר קיימת הזמנה עם מספר ההזמנה הזה
        public async Task<bool> isOrderNumberExistsAsync(string orderNumber)
        {
            return await db.Orders.AnyAsync(o => o.OrderNumber == orderNumber);
        }

        // שומרת הזמנה חדשה. ההזמנה וה-OrderSeats שלה נשמרים יחד
        // ב-SaveChanges אחד, כלומר בטרנזקציה אחת (הכול או כלום)
        public async Task<models.Order> addOrderAsync(models.Order order)
        {
            db.Orders.Add(order);
            await db.SaveChangesAsync();
            return order;
        }
    }
}
