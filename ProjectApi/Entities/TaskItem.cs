namespace ProjectApi.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsComplete { get; set; }

        // Foreign key
        public int ProjectId { get; set; }

        // Navigation property
        public Project Project { get; set; }
    }
}
