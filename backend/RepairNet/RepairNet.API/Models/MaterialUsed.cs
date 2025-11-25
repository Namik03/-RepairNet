namespace RepairNet.API.Models
{
    public class MaterialUsed
    {
        public int Id { get; set; }
        public int WoekOrderId { get; set; }
        public WorkOrder WorkOrder { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int TotalPrice { get; set; }
    }
}
