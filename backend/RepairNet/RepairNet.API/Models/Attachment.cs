namespace RepairNet.API.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; } = null!;
        public int? CommentId { get; set; }
        public Comment? Comment { get; set; }
        public int UploadedById { get; set; }
        public User UploadedBy { get; set; } = null!;
        public string Purpose { get; set; } = "Request";
        public string StorageName { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
