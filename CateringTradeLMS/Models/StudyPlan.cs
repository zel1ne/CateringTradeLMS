using System;
using System.Collections.Generic;

namespace CateringTradeLMS.Models;

public partial class StudyPlan
{
    public int PlanId { get; set; }

    public int GroupId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public int Semester { get; set; }

    public string? AcademicYear { get; set; }

    public int? HoursTotal { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual StudentGroup Group { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
