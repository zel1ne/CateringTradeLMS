using System;
using System.Collections.Generic;

namespace CateringTradeLMS.Models;

public partial class Specialty
{
    public int SpecialtyId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
}
