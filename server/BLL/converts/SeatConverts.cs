using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.converts
{
    // המרת מושב מהמסד (DAL) ל-DTO של מושב בהצגה מסוימת
    public class SeatConverts
    {
        // המרת מושב אחד ל-DTO
        // חייבים לטעון את Zone (Include), אחרת seat.Zone יהיה null
        public static DTO.EventSeat ConvertToEventSeatDTO(DAL.models.Seat seat, DAL.models.Event ev, bool isTaken)
        {
            DTO.EventSeat s = new DTO.EventSeat();
            s.SeatId = seat.Id;
            s.RowNumber = seat.RowNumber;
            s.SeatNumber = seat.SeatNumber;
            s.IsAccessible = seat.IsAccessible;
            s.ZoneName = seat.Zone.Name;
            s.ZoneColor = seat.Zone.Color;
            // אותה נוסחה כמו ב-CreateOrderAsync, כדי שהמחיר המוצג יהיה המחיר שישולם
            s.Price = Math.Round(ev.BasePrice * seat.Zone.PriceMultiplier, 2);
            s.IsTaken = isTaken;
            return s;
        }
    }
}