using System;
using System.Collections.Generic;

namespace forsa_jadiduh.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Phone { get; set; } = null!;
    public string Majore_name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public bool? IsActive { get; set; }
    public string? Qualifications { get; set; }

    public string? Skills { get; set; }

    public string? Experiences { get; set; }
    public string? Cv { get; set; }
    public string? U_profile { get; set; }

    public virtual ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();

    public virtual ICollection<Employment> Employments { get; set; } = new List<Employment>();

    public virtual ICollection<Majore> Majores { get; set; } = new List<Majore>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<SavedJobs> SavedJobs { get; set; } = new List<SavedJobs>();

    public virtual ICollection<SystemAdmin> SystemAdmins { get; set; } = new List<SystemAdmin>();
}
