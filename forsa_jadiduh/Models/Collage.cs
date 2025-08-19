using forsa_jadiduh.Models;
using System.ComponentModel.DataAnnotations;

public partial class Collage
{
    [Key]
    public int Cid { get; set; }

    [Required]
    [StringLength(50)]
    public string Collage_name { get; set; } = null!;

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }
    public bool? status { get; set; }

    [StringLength(100)]
    public string? Password { get; set; }
    public string? C_profile { get; set; }

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    public virtual ICollection<Majore> Majores { get; set; } = new List<Majore>();
    public virtual ICollection<SavedJobs> SavedJobs { get; set; } = new List<SavedJobs>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}