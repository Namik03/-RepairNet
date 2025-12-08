namespace RepairNet.API.Dtos
{
    public class ContractorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }

    }

    public class CreateContractorDto
    {
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateContractorDto
    {
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }
}
