using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class Application
{
    public int IdApplication { get; set; }

    public string PersonalFileNumber { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public TimeOnly TimeStart { get; set; }

    public int CodeApplicant { get; set; }

    public int TakeSpecialtyId { get; set; }

    public bool OriginalPasport { get; set; }

    public bool OriginalDiploma { get; set; }

    public int Points { get; set; }

    public int EmpoyeerId { get; set; }

    public virtual Applicant CodeApplicantNavigation { get; set; } = null!;

    public virtual Employeer Empoyeer { get; set; } = null!;

    public virtual Specialty TakeSpecialty { get; set; } = null!;
}
