using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP03
{
    internal class Maincs
    {


        public static void Main()
        {
            Projector p1 = new Projector();
            Cinema c1 = new Cinema("Iq200", p1);
            Console.WriteLine("============Cinema Opened===========");
            c1.OpenCinema();
            VipTicket vt = new VipTicket("Spider Man3", 198.3, true);
            c1.AddTicket(vt);
            StandardTicket st = new StandardTicket("Toystory5", 200.4, "RE1-20");
            c1.AddTicket(st);
            IMAXTicket it = new IMAXTicket("The Incrediubles", 700.3, true);
            c1.AddTicket(it);
            Console.WriteLine("============Printing tickets=========");
            c1.PrintAllTickets();
            Console.WriteLine("============Cinema closed===========");
            c1.CloseCinema();
        }
    }
}
