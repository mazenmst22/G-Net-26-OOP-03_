using System;
using G_Net_26_OOP_03.Tickets;
namespace G_Net_26_OOP_03 
{
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema("Galaxy Cinema");
            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Avengers", 120m, "A10");
            Ticket t2 = new VIPTicket("Dune", 200m, true);
            Ticket t3 = new IMAXTicket("Oppenheimer", 180m, true);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            cinema.CloseCinema();
        }
    }
}