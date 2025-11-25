namespace RepairNet.API.Models
{
    public class Building
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int ZipCode { get; set; }
        public int ManagerId { get; set;}
        public User Manager { get; set; }
        public DateTime YearBuilt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
