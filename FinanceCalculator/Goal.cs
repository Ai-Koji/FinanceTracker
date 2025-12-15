using System;
using System.Collections.Generic;

namespace FinanceCalculator;

public partial class Goal
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal TargetSum { get; set; }

    public decimal SumNow { get; set; }

    public DateOnly? Deadline { get; set; }

    public string? Description { get; set; }
}
