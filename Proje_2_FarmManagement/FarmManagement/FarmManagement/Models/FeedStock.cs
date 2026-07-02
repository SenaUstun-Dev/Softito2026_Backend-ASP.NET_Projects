using System;
using System.Collections.Generic;

namespace FarmManagement.Models;

public partial class FeedStock
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Amount { get; set; }
}
