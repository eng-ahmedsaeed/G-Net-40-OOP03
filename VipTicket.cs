using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP03
{
    internal class VipTicket:Ticket
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFees { get; set; }
        public VipTicket(String name, double price,bool _LoungAccess):base (name,price) {
            LoungeAccess = _LoungAccess;
            ServiceFees = 50;
        }
        override public String ToString()
        {
            return $"MovieName:{movieName} , Price:{Price}, Price After Tax: {PriceAfterTax} , TicketId: {TicketId},LoungAccess: {LoungeAccess},ServiceFees: {ServiceFees} ";
        }
        

    }
}
