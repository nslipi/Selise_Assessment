namespace TaskManagement.API.Domain.Events
{
    public class TaskEvent
    {
        public int TaskId { get; set; }
        public string EventType { get; set; } 
        public DateTime EventTime { get; set; }
    }
}
