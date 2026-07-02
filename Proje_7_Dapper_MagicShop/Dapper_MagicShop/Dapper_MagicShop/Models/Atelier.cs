using System;
using System.Collections.Generic;

namespace Dapper_MagicShop.Models
{
    public class Atelier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int? MasterWitchId { get; set; }
        public DateTime CreatedAt { get; set; }

        public string MasterWitchName { get; set; }
        public Teacher MasterWitch { get; set; }
        public List<Student> Apprentices { get; set; } = new List<Student>();
    }
}