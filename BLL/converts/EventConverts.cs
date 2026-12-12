using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.converts
{
    public class EventConverts
    {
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

        public static List<DTO.Event> convertToDtoList(List<DAL.models.Event> events)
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
