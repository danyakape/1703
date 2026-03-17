using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class HistoryLogin
{
    public int IdHistoryLogin { get; set; }

    public int EmployeerId { get; set; }

    public DateTime LoginDateTime { get; set; }

    public int TypeLoginId { get; set; }

    public virtual Employeer Employeer { get; set; } = null!;

    public virtual TypeLogin TypeLogin { get; set; } = null!;
}
