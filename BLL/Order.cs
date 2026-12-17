using BLL.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // לוגיקה עסקית להזמנות: בדיקת חוקים עסקיים, חישוב מחירים ושמירת הזמנות
    public class Order : IBLL.IOrder
    {
        DAL.IDAL.IOrder i;
        DAL.IDAL.IEvent eventDal;

        public Order(DAL.IDAL.IOrder i, DAL.IDAL.IEvent eventDal)
        {
            this.i = i;
            this.eventDal = eventDal;
        }

        // חיפוש הזמנה לפי מספר הזמנה ומייל הלקוח
        // זורקת NotFoundException: אין הזמנה מתאימה
        public async Task<DTO.Order> GetOrderByOrderNumberAndEmailAsync(string orderNumber, string email)
        {
            var order = await i.selectOrderByOrderNumberAndEmailAsync(orderNumber, email);
            if (order == null)
                throw new NotFoundException("ההזמנה לא נמצאה");
            return converts.OrderConverts.ConvertToDTO(order);
        }

        // יצירת הזמנה חדשה עם המושבים שלה, אחרי בדיקת כל החוקים העסקיים
        // זורקת BusinessException: הופר חוק עסקי (400)
        // זורקת NotFoundException: ההצגה לא קיימת (404)
        // זורקת ConflictException: חלק מהמושבים כבר תפוסים (409)
        public async Task<DTO.Order> CreateOrderAsync(DTO.CreateOrder dto)
        {
            // 1. בדיקת הבקשה עצמה (בלי גישה למסד)
            if (dto.SeatIds == null || dto.SeatIds.Count == 0)
                throw new BusinessException("יש לבחור לפחות מושב אחד");
            if (dto.SeatIds.Distinct().Count() != dto.SeatIds.Count)
                throw new BusinessException("נבחר אותו מושב פעמיים");
            if (!dto.TermsAccepted)
                throw new BusinessException("יש לאשר את התקנון");

            // 2. ההצגה קיימת, פעילה ועוד לא התחילה
            var ev = await eventDal.selectEventByIdAsync(dto.EventId);
            if (ev == null)
                throw new NotFoundException("ההצגה לא נמצאה");
            if (!ev.IsActive)
                throw new BusinessException("ההצגה אינה פעילה");
            if (ev.StartDateTime <= DateTime.Now)
                throw new BusinessException("ההצגה כבר התחילה");

            // 3. כל המושבים קיימים, ומושבי נגישות רק עם בקשת נגישות
            var seats = await i.selectSeatsByIdsAsync(dto.SeatIds);
            if (seats.Count != dto.SeatIds.Count)
                throw new BusinessException("חלק מהמושבים לא קיימים");
            if (!dto.NeedsAccessibility && seats.Any(s => s.IsAccessible))
                throw new BusinessException("מושבי נגישות שמורים להזמנות עם בקשת נגישות");

            // 4. אף מושב לא נמכר כבר להצגה הזו
            var taken = await i.selectTakenSeatIdsAsync(ev.Id, dto.SeatIds);
            if (taken.Count > 0)
                throw new ConflictException("חלק מהמושבים כבר תפוסים", taken);

            // 5. בניית ישות ההזמנה (DTO -> DAL)
            var order = new DAL.models.Order
            {
                OrderNumber = await GenerateOrderNumberAsync(),
                EventId = ev.Id,
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Phone = dto.Phone.Trim(),
                NeedsAccessibility = dto.NeedsAccessibility,
                TermsAccepted = true,
                CreatedAt = DateTime.Now
            };

            // המחיר מחושב בשרת ולא נלקח מהלקוח
            foreach (var seat in seats)
            {
                order.OrderSeats.Add(new DAL.models.OrderSeat
                {
                    EventId = ev.Id,
                    SeatId = seat.Id,
                    Price = Math.Round(ev.BasePrice * seat.Zone.PriceMultiplier, 2)
                });
            }
            order.TotalPrice = order.OrderSeats.Sum(os => os.Price);

            // 6. שמירת ההזמנה והמושבים יחד (הכול או כלום)
            try
            {
                await i.addOrderAsync(order);
            }
            catch (DbUpdateException)
            {
                // האינדקס UQ_OrderSeats_EventSeat חסם קנייה שבוצעה באותו רגע
                throw new ConflictException("אחד המושבים נתפס הרגע על ידי קונה אחר");
            }

            return converts.OrderConverts.ConvertToDTO(order);
        }

        // יצירת מספר הזמנה ייחודי בפורמט KB-123456
        private async Task<string> GenerateOrderNumberAsync()
        {
            string number;
            do
            {
                number = $"KB-{Random.Shared.Next(100000, 1000000)}";
            } while (await i.isOrderNumberExistsAsync(number)); // try again if it's already used
            return number;
        }
        // עריכת הזמנה קיימת: פרטי לקוח ומושבים
        // זורקת NotFoundException: ההזמנה או ההצגה לא נמצאו (404)
        // זורקת BusinessException: הופר חוק עסקי (400)
        // זורקת ConflictException: חלק מהמושבים החדשים כבר תפוסים (409)
        public async Task<DTO.Order> UpdateOrderAsync(string orderNumber, DTO.UpdateOrder dto)
        {
            // 1. בדיקת הבקשה עצמה (בלי גישה למסד)
            if (dto.SeatIds == null || dto.SeatIds.Count == 0)
                throw new BusinessException("יש לבחור לפחות מושב אחד");
            if (dto.SeatIds.Distinct().Count() != dto.SeatIds.Count)
                throw new BusinessException("נבחר אותו מושב פעמיים");

            // 2. ההזמנה קיימת ושייכת למייל הזה
            // (ביצירה המייל נשמר באותיות קטנות, לכן מנרמלים גם כאן)
            var email = dto.Email.Trim().ToLower();
            var order = await i.selectOrderByOrderNumberAndEmailAsync(orderNumber, email);
            if (order == null)
                throw new NotFoundException("ההזמנה לא נמצאה");

            // 3. אפשר לערוך רק לפני שההצגה מתחילה
            var ev = await eventDal.selectEventByIdAsync(order.EventId);
            if (ev == null)
                throw new NotFoundException("ההצגה לא נמצאה");
            if (!ev.IsActive)
                throw new BusinessException("ההצגה אינה פעילה");
            if (ev.StartDateTime <= DateTime.Now)
                throw new BusinessException("לא ניתן לערוך הזמנה אחרי שההצגה התחילה");

            // 4. כל המושבים קיימים, ומושבי נגישות רק עם בקשת נגישות
            var seats = await i.selectSeatsByIdsAsync(dto.SeatIds);
            if (seats.Count != dto.SeatIds.Count)
                throw new BusinessException("חלק מהמושבים לא קיימים");
            if (!dto.NeedsAccessibility && seats.Any(s => s.IsAccessible))
                throw new BusinessException("מושבי נגישות שמורים להזמנות עם בקשת נגישות");

            // 5. אף מושב לא תפוס על ידי הזמנה אחרת (המושבים של ההזמנה הזו מותרים)
            var taken = await i.selectSeatIdsTakenByOtherOrdersAsync(ev.Id, dto.SeatIds, order.Id);
            if (taken.Count > 0)
                throw new ConflictException("חלק מהמושבים כבר תפוסים", taken);

            // 6. עדכון פרטי הלקוח
            order.FullName = dto.FullName.Trim();
            order.Phone = dto.Phone.Trim();
            order.NeedsAccessibility = dto.NeedsAccessibility;

            // 7. השוואה בין המושבים הקיימים לחדשים
            var currentSeatIds = order.OrderSeats.Select(os => os.SeatId).ToList();

            // מושבים שהיו בהזמנה ולא מופיעים ברשימה החדשה: למחיקה
            var seatsToRemove = order.OrderSeats
                .Where(os => !dto.SeatIds.Contains(os.SeatId))
                .ToList();

            // מושבים חדשים שלא היו בהזמנה: להוספה, עם מחיר שמחושב בשרת
            foreach (var seat in seats.Where(s => !currentSeatIds.Contains(s.Id)))
            {
                order.OrderSeats.Add(new DAL.models.OrderSeat
                {
                    EventId = ev.Id,
                    SeatId = seat.Id,
                    Price = Math.Round(ev.BasePrice * seat.Zone.PriceMultiplier, 2)
                });
            }

            // 8. חישוב מחדש של המחיר הכולל, רק לפי המושבים שנשארים
            order.TotalPrice = order.OrderSeats
                .Where(os => !seatsToRemove.Contains(os))
                .Sum(os => os.Price);

            // 9. שמירה (הכול או כלום)
            try
            {
                await i.updateOrderAsync(order, seatsToRemove);
            }
            catch (DbUpdateException)
            {
                // האינדקס UQ_OrderSeats_EventSeat חסם מושב שנקנה באותו רגע על ידי מישהו אחר
                throw new ConflictException("אחד המושבים נתפס הרגע על ידי קונה אחר");
            }

            return converts.OrderConverts.ConvertToDTO(order);
        }
        // מחיקת הזמנה (ביטול)
        // זורקת NotFoundException: ההזמנה לא נמצאה (404)
        // זורקת BusinessException: ההצגה כבר התחילה (400)
        public async Task DeleteOrderAsync(string orderNumber, string email)
        {
            // 1. ההזמנה קיימת ושייכת למייל הזה (ביצירה המייל נשמר באותיות קטנות)
            var order = await i.selectOrderByOrderNumberAndEmailAsync(orderNumber, email.Trim().ToLower());
            if (order == null)
                throw new NotFoundException("ההזמנה לא נמצאה");
       
            // 2. אפשר לבטל רק לפני שההצגה מתחילה
            // Lazy Loading: order.Event לא נטען ב-Include ב-DAL.
            // ברגע הגישה הראשונה אליו, EF שולח שאילתה נפרדת לטבלת Events.
            // כאן זה מתאים: הזמנה אחת, ולכן שאילתה נוספת אחת בלבד
            var ev = order.Event;
            if (ev.StartDateTime <= DateTime.Now)
                throw new BusinessException("לא ניתן לבטל הזמנה אחרי שההצגה התחילה");

            // 3. מחיקה (ההזמנה והמושבים שלה)
            await i.deleteOrderAsync(order);
        }
    }
}
