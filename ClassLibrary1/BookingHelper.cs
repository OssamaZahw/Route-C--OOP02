

using System.Diagnostics.Metrics;

namespace ClassLibrary1
{
    public static class BookingHelper
    {

        private static int _counter = 1;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets >= 5 )
            {
                return pricePerTicket * numberOfTickets * 0.9;
            } else
            {
                return pricePerTicket * numberOfTickets;
            }
        }

        public static string GenerateBookingReference()
        {
            return $"BK-{_counter++}";
        }






    }
}
