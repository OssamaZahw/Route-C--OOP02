namespace ClassLibrary1
{
    public class Ticket
    {
        static int ticketCounter = 0;

        public int TicketId { get; set; }

        public string MovieName { 
            get; 
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    field = value;
                }
            } }
        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        public decimal Price
        {
             get;
             set
            {
                if(value > 0)
                {
                    field = value;
                }
            }
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, decimal price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
            TicketId = ++ticketCounter;
            
        }

        public Ticket (string movieName) : this (movieName, TicketType.Standard, new SeatLocation('A', 1), 50m) 
        {
        }

        //public decimal CalcTotal(double taxPercent)
        //{
        //    decimal total = Price + (Price * ((decimal)taxPercent/100m));
        //    return total;
        //}


        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public decimal PriceAfterTax
        {
            get
            {
                return Price * 1.14m;
            }
        }

        public void ApplyDiscount (ref double discountAmount)
        {
            if (discountAmount > 0 && (decimal)discountAmount <Price)
            {
                Price -= (decimal)discountAmount;
                discountAmount = 0;
            }
        }


        public void PrintTicket()
        {
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type : {Type}");
            Console.WriteLine($"Seat : {Seat.SeatRow}{Seat.SeatNumber}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Total (14% tax): {PriceAfterTax}");
        }
    }
}
