using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace forsa_jadiduh.Models;

public partial class Employment
{
    public int Eid { get; set; }

    [Column("Email")]
    public string? Email { get; set; }

    [Column("Employment_name")]
    public string? Employment_name { get; set; }

    [Column("Employment_location")]
    public string? Employment_location { get; set; }

    [Column("E_profile")]
    public string? E_profile { get; set; }

    [Column("E_information")]
    public string? E_information { get; set; }

    [Column("phone")]
    public string? Phone { get; set; }

    [Column("UserID")]
    public int? UserID { get; set; }

    [Column("Password")]
    public string? Password { get; set; }

    public bool? Status { get; set; }

    public virtual User? User { get; set; }
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<SavedJobs> SavedJobs { get; set; } = new List<SavedJobs>();

}
