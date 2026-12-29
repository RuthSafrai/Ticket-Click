using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    // לוגיקה עסקית להזמנות, בשימוש הקונטרולר
    public interface IOrder
    {
        // מחזירה את כל ההזמנות
        public Task<List<DTO.Order>> GetAllOrdersAsync();

        // חיפוש הזמנה לפי מספר הזמנה ומייל הלקוח
        public Task<DTO.Order> GetOrderByOrderNumberAndEmailAsync(string orderNumber, string email);

        // יצירת הזמנה חדשה להצגה, אחרי בדיקת כל החוקים העסקיים
        public Task<DTO.Order> CreateOrderAsync(DTO.CreateOrder dto);

        // עריכת הזמנה קיימת (פרטי לקוח ומושבים), אחרי בדיקת כל החוקים העסקיים
        public Task<DTO.Order> UpdateOrderAsync(string orderNumber, DTO.UpdateOrder dto);
        // מחיקת הזמנה קיימת לפי מספר הזמנה ומייל, רק לפני תחילת ההצגה
        public Task DeleteOrderAsync(string orderNumber, string email);
    }
}
