using System;
using System.Collections.Generic;

namespace AvaloniaApplication11.Models;

public partial class Role
{
    public int IdRole { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<Employeer> Employeers { get; set; } = new List<Employeer>();
}
