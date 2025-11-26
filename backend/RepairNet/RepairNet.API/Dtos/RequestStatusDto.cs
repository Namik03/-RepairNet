namespace RepairNet.API.Dtos
{
    public class RequestStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Order { get; set; }
    }

    public class CreateRequestStatusDto
    {
        public string Name { get; set; }
        public string Order { get; set; }

    }

    public class UpdateRequestStatusDto 
    {
        public string Name { get; set; }
        public string Order { get; set; }
    }
}
