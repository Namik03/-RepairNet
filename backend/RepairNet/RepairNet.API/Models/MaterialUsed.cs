namespace RepairNet.API.Models
{
    public class MaterialUsed
    {
        public int Id { get; set; }
        public int WorkOrderId { get; set; }
        public WorkOrder WorkOrder { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "piece";
        public decimal? UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
