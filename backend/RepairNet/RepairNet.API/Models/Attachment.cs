namespace RepairNet.API.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; }
        public string CommentId { get; set; }
        public Comment Comment { get; set; }
        public string FilePath { get; set; }
    }
}
