using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_26_OOP_03.Tickets
{
    public class Ticket
    {
        private string movieName;
        private decimal price;
        private static int counter = 0;

        public int TicketId { get; }
        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movieName, decimal price)
        {
            TicketId = ++counter;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets()
        {
            return counter;
        }

        public override string ToString()
        {
            return $"ID: {TicketId}, Movie: {MovieName}, Price: {Price} EGP, AfterTax: {PriceAfterTax:F2} EGP";
        }
    }

}
