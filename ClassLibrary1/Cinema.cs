namespace ClassLibrary1
{
    public class Cinema
    {
        private Ticket[] _tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < _tickets.Length)
                {
                    return _tickets[index];
                } else
                {
                    return null;
                }
            }
            set
            {
                if(index >= 0 && index < _tickets.Length)
                {
                    _tickets[index] = value;
                }
            }
        }

        public Ticket this[string movieName]
        {
            get
            {
                foreach (Ticket ticket in _tickets)
                {
                    if (ticket != null && ticket.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                    {
                        return ticket;
                    }
                    
                }
                return null;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i=0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false;
        }













    }
}
