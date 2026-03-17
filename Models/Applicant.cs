using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class Applicant
{
    public int IdCodeApplicant { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public int CodeApplicant { get; set; }

    public string PasportSeria { get; set; } = null!;

    public string PasportNumber { get; set; } = null!;

    public DateOnly Birthday { get; set; }

    public string Adress { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
}
