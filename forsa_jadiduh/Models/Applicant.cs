using System;
using System.Collections.Generic;

namespace forsa_jadiduh.Models;

public partial class Applicant
{
    public int Aid { get; set; }






    public int? UserId { get; set; }
    public int? JID { get; set; }
    public string? status { get; set; }

    public DateTime? AppliedDate { get; set; }



    public virtual ICollection<SavedJobs> ApplicantJobs { get; set; } = new List<SavedJobs>();

    public virtual Majore? MidNavigation { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual User? User { get; set; }
    public virtual Job? Job { get; set; }
}
