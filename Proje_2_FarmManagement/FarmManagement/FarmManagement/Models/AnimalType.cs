using System;
using System.Collections.Generic;

namespace FarmManagement.Models;

public partial class AnimalType
{
    public int Id { get; set; }

    public string AnimalType1 { get; set; } = null!;

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();
}
