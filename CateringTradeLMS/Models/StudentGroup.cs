using System;
using System.Collections.Generic;

namespace CateringTradeLMS.Models;

public partial class StudentGroup
{
    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public int? SpecialtyId { get; set; }

    public int EnrollmentYear { get; set; }

    public virtual Specialty? Specialty { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<StudyPlan> StudyPlans { get; set; } = new List<StudyPlan>();
}
