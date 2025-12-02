namespace RepairNet.API.Dtos
{
    public class BuildingDto
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int ZipCode { get; set; }
        public int ManagerId { get; set; }
    }

    public class CreateBuildingDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int ZipCode { get; set; }
        public int ManagerId { get; set; }
    }

    public class UpdateBuildingDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public int ManagerId { get; set; }
    }
}
