namespace RepairNet.API.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; } = null!;
        public int AuthorId { get; set; }
        public User Author { get; set; } = null!;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
