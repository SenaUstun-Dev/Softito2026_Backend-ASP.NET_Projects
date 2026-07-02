using System;
using System.Collections.Generic;

namespace FarmManagement.Models;

public partial class Animal
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int AnimalTypeId { get; set; }

    public virtual AnimalType AnimalType { get; set; } = null!;
}
