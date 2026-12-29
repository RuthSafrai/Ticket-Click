using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.converts
{
    // המרת ישויות הזמנה מהמסד (DAL) ל-DTO שמוחזר ללקוח
    public class OrderConverts
    {
        // המרת הזמנה ל-DTO
        // חייבים לטעון את OrderSeats, אחרת SeatIds יחזור ריק
        public static DTO.Order ConvertToDTO(DAL.models.Order order)
        {
            DTO.Order o = new DTO.Order();
            o.CreatedAt = order.CreatedAt;
            o.Email = order.Email;
            o.EventId = order.EventId;
            o.FullName = order.FullName;
            o.Id = order.Id;
            o.TotalPrice = order.TotalPrice;
            o.NeedsAccessibility = order.NeedsAccessibility;
            o.OrderNumber = order.OrderNumber;
            o.Phone = order.Phone;
            o.TermsAccepted = order.TermsAccepted;
            // לוקחים רק את מזהי המושבים מתוך מושבי ההזמנה
            o.SeatIds = order.OrderSeats.Select(os => os.SeatId).ToList();
            return o;
        }

        // המרת רשימת הזמנות לרשימת DTO
        public static List<DTO.Order> ConvertToDTOList(List<DAL.models.Order> orders)
        {
            List<DTO.Order> dtoOrders = new List<DTO.Order>();
            foreach (var order in orders)
            {
                dtoOrders.Add(ConvertToDTO(order));
            }
            return dtoOrders;
        }
    }
}
