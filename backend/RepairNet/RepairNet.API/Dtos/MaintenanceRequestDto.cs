using RepairNet.API.Models;

namespace RepairNet.API.Dtos
{
    public class MaintenanceRequestDto
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }

        
       

       
        public string StatusName { get; set; }
        public string PriorityName { get; set; }
        public string IssueTypeName { get; set; }
        public string BuildingName { get; set; }
        public int? UnitNumber { get; set; }
        public string CreatedByName { get; set; }
    }

    public class CreateMaintenanceRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public int BuildingId { get; set; }
        public int UnitId { get; set; }

        public int StatusId { get; set; }
        public int PriorityId { get; set; }
        public int IssueTypeId { get; set; }

        public int CreatedById { get; set; }

    }
}
