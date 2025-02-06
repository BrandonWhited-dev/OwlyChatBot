namespace OwlyChatBot.Models
{
    public class Session
    {
        private int clientSessionID;
        private DateTime startTime;
        private DateTime endTime;

        public Session(int clientSessionID, DateTime startTime)
        {
            this.clientSessionID = clientSessionID;
            this.startTime = startTime;
        }

        public int ClientSessionID
        {
            get { return clientSessionID; }
        }

        public DateTime StartTime
        {
            get { return startTime; }
        }

        public DateTime EndTime
        {
            get { return endTime; }
            set { endTime = new DateTime(value.Ticks); }
        }
    }
}
