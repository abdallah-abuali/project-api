namespace ProjectApi.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Foreign key
        public int UserId { get; set; }

        // Navigation property
        public User User { get; set; }
    }
}
