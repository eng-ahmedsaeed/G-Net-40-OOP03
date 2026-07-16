using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP03
{
    internal class StandardTicket : Ticket
    {
        public String SeatNumber { get; set; }

        public StandardTicket(String name, double price, string seatnumber) : base(name, price)
        { SeatNumber = seatnumber; }


        override public String ToString()
        {
            return $"MovieName:{movieName} , Price:{Price}, Price After Tax: {PriceAfterTax} , TicketId: {TicketId} , SeatNumber:{SeatNumber} ";
        }
    }
    }
