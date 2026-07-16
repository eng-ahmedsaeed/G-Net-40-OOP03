using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//a.MovieName(string), Price(decimal, must be > 0), TicketId(int, read - only, auto - incremented).
//b.A constructor that takes movieName and price.
//c. A computed property PriceAfterTax that returns the price with 14% tax.
//d. Override ToString() to return the ticket info.
//e. A static int GetTotalTickets() method that returns the total number of tickets created.


namespace G_Net_40_OOP03
{
    internal class Ticket
    {
       public static int count=0;
        public String movieName { set; get; }

        public double price;
        public double Price
        {
            set
            {
                if (value > 0)
                    price = value;
                else
                    price = 0;
                    }
            get { return price; }
        }
        public double PriceAfterTax => (Price + Price * 14.0 / 100);
        public int TicketId
        { get; private set; }
        
        public Ticket (String name,double price)
        {
            { Price = price;
                movieName = name;
                TicketId = count;
                count++;
            }
        }
        override public String ToString()
        {
            return $"MovieName:{movieName} , Price:{Price}, Price After Tax {PriceAfterTax} , TicketId{TicketId} ";
        }
        static int GetTotalTickets() => count;

    }
}
