using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class FormEducation
{
    public int IdForm { get; set; }

    public string NameForm { get; set; } = null!;

    public virtual ICollection<Specialty> Specialties { get; set; } = new List<Specialty>();
}
