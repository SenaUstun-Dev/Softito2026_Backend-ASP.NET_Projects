using System.ComponentModel.DataAnnotations;

namespace AutomatProject.Model
{
    public class Maintenances
    {
        [Key]
        public int MaintenanceId { get; set; }
        public int MachineId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string TechnicianName { get; set; }
        public string Description { get; set; }
    }
}
