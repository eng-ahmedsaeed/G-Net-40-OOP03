using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP03
{
    internal class Cinema
    {
        public string CinemaId { get; set; }
        Projector projector;

        public Cinema(string _Id,Projector _pro)
            {
            CinemaId = _Id;
            projector = _pro;
        }

        List<Ticket> tickets = new List<Ticket>(20);

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }

        public void PrintAllTickets()
        {
            foreach(Ticket t in tickets)
            {

                Console.WriteLine(t.ToString());
            }
        }

        public void OpenCinema()
        {
            projector.onoff = true;
        }
        public void CloseCinema()
        {
            projector.onoff = false;
        }

    }
}
