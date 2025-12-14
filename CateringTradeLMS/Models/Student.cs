using System;
using System.Collections.Generic;

namespace CateringTradeLMS.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int? UserId { get; set; }

    public int GroupId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string? StudentCardNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual StudentGroup Group { get; set; } = null!;

    public virtual User? User { get; set; }
}
