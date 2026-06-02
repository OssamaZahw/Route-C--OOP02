namespace ClassLibrary1
{
   public struct SeatLocation
    {
        public char SeatRow;
        public int SeatNumber;

        public SeatLocation(char seatRow, int seatNumber)
        {
            SeatRow = seatRow;
            SeatNumber = seatNumber;
        }
    }
}
