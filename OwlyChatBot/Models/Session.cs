namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents a chat session with a start and end time.
    /// </summary>
    public class Session
    {
        /// <summary>
        /// Stores the session's start time.
        /// </summary>
        private DateTime startTime;

        /// <summary>
        /// Stores the session's end time.
        /// </summary>
        private DateTime endTime;

        /// <summary>
        /// Initializes a new session and sets the start time to the current time.
        /// </summary>
        public Session()
        {
            this.startTime = DateTime.Now;
        }

        /// <summary>
        /// Gets the start time of the session.
        /// </summary>
        public DateTime StartTime
        {
            get { return startTime; }
        }

        /// <summary>
        /// Gets the end time of the session.
        /// </summary>
        public DateTime EndTime
        {
            get { return endTime; }
        }

        /// <summary>
        /// Ends the session by setting the end time to the current time.
        /// </summary>
        public void End()
        {
            endTime = DateTime.Now;
        }
    }
}
