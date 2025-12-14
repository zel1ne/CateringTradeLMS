using System;
using System.Collections.Generic;

namespace CateringTradeLMS.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int PlanId { get; set; }

    public int GradeValue { get; set; }

    public DateOnly GradeDate { get; set; }

    public string ControlType { get; set; } = null!;

    public string? Comments { get; set; }

    public virtual StudyPlan Plan { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
