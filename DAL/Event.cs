using DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Event : IDAL.IEvent
    {
        //private readonly KartisBeClickContext _context;
        KartisBeClickContext db;
        public Event(KartisBeClickContext db)
        {
            this.db = db;
        }

        //function to get all events from the database
        public async Task<List<models.Event>> selectAllEventsAsync()
        {
            return await db.Events.ToListAsync();

        }

    }
}
