using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class TypeLogin
{
    public int IdTypeLogin { get; set; }

    public string NameTypeLogin { get; set; } = null!;

    public virtual ICollection<HistoryLogin> HistoryLogins { get; set; } = new List<HistoryLogin>();
}
