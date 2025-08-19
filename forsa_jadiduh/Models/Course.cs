using System;
using System.Collections.Generic;

namespace forsa_jadiduh.Models;

public partial class Course
{
    public int Coid { get; set; }

    public string? CourseName { get; set; }

    public int? Mid { get; set; }

    public virtual Majore? MidNavigation { get; set; }
}
