using System;
using System.Collections.Generic;

namespace FarmManagement.Models;

public partial class Product
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string Unit { get; set; } = null!;

    public DateTime ProductionDate { get; set; }
}
