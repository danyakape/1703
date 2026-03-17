using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class Employeer
{
    public int IdEmployeer { get; set; }

    public int RoleId { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Pathronymic { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual ICollection<HistoryLogin> HistoryLogins { get; set; } = new List<HistoryLogin>();

    public virtual Role Role { get; set; } = null!;
}
