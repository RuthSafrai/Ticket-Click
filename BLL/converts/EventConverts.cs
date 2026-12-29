using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.converts
{
    // המרת ישויות הצגה מהמסד (DAL) ל-DTO שמוחזר ללקוח
    public class EventConverts
    {
        // המרת הצגה אחת ל-DTO
        public static DTO.Event convertToDto(DAL.models.Event e)
        {
            DTO.Event dtoEvent = new DTO.Event();

            dtoEvent.Id = e.Id;
            dtoEvent.Title = e.Title;
            dtoEvent.Description = e.Description;
            dtoEvent.StartDateTime = e.StartDateTime;
            dtoEvent.BasePrice = e.BasePrice;
            dtoEvent.ImageUrl = e.ImageUrl;
            dtoEvent.IsActive = e.IsActive;

            return dtoEvent;
        }

        // המרת הצגה עם הנתונים המחושבים (תוצאת ה-Projection ב-DAL) ל-DTO
        public static DTO.Event convertToDto(DAL.projections.EventWithAvailability e)
        {
            DTO.Event dtoEvent = convertToDto(e.Event);

            dtoEvent.AvailableSeats = e.AvailableSeats;
            dtoEvent.AvailableAccessibleSeats = e.AvailableAccessibleSeats;
            dtoEvent.MinPrice = e.MinPrice;

            return dtoEvent;
        }

        // המרת רשימת הצגות לרשימת DTO
        public static List<DTO.Event> convertToDtoList(List<DAL.projections.EventWithAvailability> events)
        {
            List<DTO.Event> dtoEvents = new List<DTO.Event>();
            foreach (var e in events)
            {
                dtoEvents.Add(convertToDto(e));
            }
            return dtoEvents;
        }
    }
}
