using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP03
{
    internal class IMAXTicket :Ticket
    {
        public bool Is3D { set; get; }
        public IMAXTicket(String name, double price, bool _Is3D) : base(name, price)
        {
            Is3D = _Is3D;
            if(Is3D)
            {
                Price += 30;
            }

        }
        override public String ToString()
        {
            return $"MovieName:{movieName} , Price:{Price}, Price After Tax: {PriceAfterTax} , TicketId: {TicketId} , IS3D:{Is3D} ";
        }
    }
}
