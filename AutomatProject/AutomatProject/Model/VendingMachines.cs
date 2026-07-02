using System.ComponentModel.DataAnnotations;

namespace AutomatProject.Model
{
    public class VendingMachines
    {
        [Key]
        public int MachineId { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
    }
}
