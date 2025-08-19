using System;
using System.Collections.Generic;

namespace forsa_jadiduh.Models;

public partial class Notification
{
    public int Nid { get; set; }

    public string? Content { get; set; }

    public int? Eid { get; set; }

    public int? Cid { get; set; }

    public int? Aid { get; set; }
    public int? UserID { get; set; }

    public string? IsRead { get; set; }

    public DateTime? CreatedAt { get; set; }


    public virtual Collage? CidNavigation { get; set; }
    public virtual User? UserIDNavigation { get; set; }

    public virtual Employment? EidNavigation { get; set; }
}
