using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class Specialty
{
    public int IdSpecialty { get; set; }

    public string Code { get; set; } = null!;

    public string NameSpecialty { get; set; } = null!;

    public int NumberSeats { get; set; }

    public int FormEducationId { get; set; }

    public float Cost { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual FormEducation FormEducation { get; set; } = null!;
}
