using G_Net_26_OOP_03.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_26_OOP_03
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        private Projector projector;

        public string CinemaName { get; set; }

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();
        }

        public void OpenCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is opening.");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is closing.");
            projector.Stop();
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("Tickets List:");
            foreach (var t in tickets)
            {
                if (t != null)
                    Console.WriteLine(t);
            }

            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
        }
    }
}
