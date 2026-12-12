using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IDAL
{
    public interface IEvent
    {
       public Task<List<models.Event>> selectAllEventsAsync();
    }
}
