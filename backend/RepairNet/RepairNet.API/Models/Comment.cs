namespace RepairNet.API.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; }
        public int AuthorId { get; set; }
        public User Author { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
