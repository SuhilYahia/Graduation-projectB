using System;
using System.Collections.Generic;

namespace forsa_jadiduh.Models;

public partial class Majore
{
    public int Mid { get; set; }

    public string? MajoreName { get; set; }

    public int? Cid { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();

    public virtual Collage? CidNavigation { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual User? User { get; set; }

}
