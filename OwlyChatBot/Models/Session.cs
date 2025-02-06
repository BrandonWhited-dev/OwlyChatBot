namespace OwlyChatBot.Models
{
    public class Session
    {
        private DateTime startTime;
        private DateTime endTime;

        public Session()
        {
            this.startTime = DateTime.Now;
        }

        public DateTime StartTime
        {
            get { return startTime; }
        }

        public DateTime EndTime
        {
            get { return endTime; }
        }

        public void End()
        {
            endTime = DateTime.Now;
        }
    }
}
