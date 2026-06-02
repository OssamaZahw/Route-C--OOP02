#region PART 01:
/*Q1
a) fields are public, and no validation on the withdraw method.
b) make the fields private and validate the input in the setters to see if it's negative and if it's lower than balance.
c) it opens up opportunities to do whatever to the fields, setting them without validation or accessing data that shouldn't be accessed

Q2: 
fields are variables declared direcltly in the class while properties provide the setters and getters and may also have their own backing fields,
and yes they can contain logic, which is useful for the setters.

Q3:
a) it's and indexer, used to get and set the data from an object like an array
b) it will throw an IndexOutOfRangeException the set class should validate if the input is larger than the length of array.
c) Yes it can, it would be useful for overloading, meaning using whichever indexer that matches the input from the calling process.

Q4:
a) means it's shared across any instance of that class, not like "item" where each instance has it's own "item" field.
b) no static methods run on class level and are supposed to not need any field from the object

*/
#endregion

#region PART 02
using ClassLibrary1;

Cinema Cinema1 = new Cinema();
Console.WriteLine("============== Ticket Booking ==============");

for (int i = 1;  i <= 3; i++)
{
    Console.WriteLine($"Enter Data for Ticket {i}:");

    Console.Write("Movie Name:");
    string movieName = Console.ReadLine();

    Console.Write("Enter Ticket Type(0 = Standard , 1 = VIP , 2 = IMAX ): ");
    
    TicketType ticketType = (TicketType)int.Parse(Console.ReadLine());

    Console.Write("Enter Seat Row (A,B,C ...):");
    char seatRow = char.Parse(Console.ReadLine());

    Console.Write("Enter Seat Number :");
    int seatNumber = int.Parse(Console.ReadLine());

    Console.Write("Enter Price: ");
    decimal price = decimal.Parse(Console.ReadLine());

    SeatLocation seat = new SeatLocation(seatRow, seatNumber);

    Ticket ticket = new Ticket(movieName, ticketType, seat, price);

    bool bookingSuccess = Cinema1.AddTicket(ticket);

    if (bookingSuccess)
    {
        Console.WriteLine("Ticket Booked Successfully");
    }
    else  Console.WriteLine("Ticket was not booked successfully"); 



}

Console.WriteLine("============== All Tickets ==============");


for (int i = 0; i< 3; i++)
{
    Ticket t = Cinema1[i];

    Console.WriteLine($"Ticket #{i+1} | {t.MovieName} | {t.Type} | Seat: {t.Seat.SeatRow}-{t.Seat.SeatNumber} | Price: {t.Price} | Price After tax: {t.PriceAfterTax}");
}

//Search
Console.WriteLine("============== Search By Movie ==============");
Console.Write("Enter movie name to search:");
string searchParam = Console.ReadLine();

Ticket foundTicket = Cinema1[searchParam];
if (foundTicket != null)
{
    Console.WriteLine($"Ticket #{foundTicket.TicketId} | {foundTicket.MovieName} | {foundTicket.Type} | Seat: {foundTicket.Seat.SeatRow}-{foundTicket.Seat.SeatNumber} | Price: {foundTicket.Price} | Price After tax: {foundTicket.PriceAfterTax}");
} else
{
    Console.WriteLine("Ticket not found");
}

Console.WriteLine($"Total tickets sold: {Ticket.GetTotalTicketsSold()}");

Console.WriteLine($"Booking reference created: {BookingHelper.GenerateBookingReference()} ");
Console.WriteLine($"Booking reference created: {BookingHelper.GenerateBookingReference()} ");

int groupNumber = 5;
double ticketPrice = 80;

Console.WriteLine($"Total price for a group of {groupNumber} at {ticketPrice}EGP per ticker is {BookingHelper.CalcGroupDiscount(groupNumber, ticketPrice)} EGP instead of {groupNumber * ticketPrice}");
#endregion

