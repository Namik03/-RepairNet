namespace RepairNet.API.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public int? UnitNumber { get; set; }
        public int Floor { get; set; }
        public decimal? Area {  get; set; }
        public int BuildingId { get; set; }
        public Building Building { get; set; }
        public int OwnerId {  get; set; }
        public User Owner { get; set; }
        public int OccupantId { get; set; }
        public User Ocupant { get; set; }


    }
}
