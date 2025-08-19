using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace forsa_jadiduh.Models;

public partial class Job
{
    public int JID { get; set; }  // تغيير من Jid إلى JID

    [Required(ErrorMessage = "اسم الوظيفة مطلوب")]
    [StringLength(100)]
    public string job_name { get; set; }  // تغيير من JobName إلى job_name

    [Required(ErrorMessage = "عدد الوظائف المطلوبة إلزامي")]
    [Range(1, int.MaxValue, ErrorMessage = "يجب أن يكون العدد أكبر من صفر")]
    public int RequiredNumber { get; set; }

    [Required(ErrorMessage = "وصف الوظيفة مطلوب")]
    public string Description_job { get; set; }  // تغيير من DescriptionJob إلى Description_job
    public string WorkType { get; set; }  // تغيير من DescriptionJob إلى Description_job
    public string Location { get; set; }  // تغيير من DescriptionJob إلى Description_job

    public string AdditionalRequirements { get; set; }

    [Required(ErrorMessage = "الحد الأقصى للراتب مطلوب")]
    [Range(0, double.MaxValue, ErrorMessage = "يجب أن يكون الراتب قيمة موجبة")]
    public decimal Maxsalary { get; set; }

    [Required(ErrorMessage = "الحد الأدنى للراتب مطلوب")]
    [Range(0, double.MaxValue, ErrorMessage = "يجب أن يكون الراتب قيمة موجبة")]
    public decimal Minsalary { get; set; }

    public DateOnly StartDate { get; set; }

    [Required(ErrorMessage = "تاريخ انتهاء التقديم مطلوب")]
    public DateOnly EndDate { get; set; }

    [Required(ErrorMessage = "معرف صاحب العمل مطلوب")]
    public int Eid { get; set; }

    public int? Cid { get; set; }


    public virtual ICollection<SavedJobs> SavedJobs { get; set; } = new List<SavedJobs>();
    public virtual ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();

    public virtual Collage? CidNavigation { get; set; }

    public virtual Employment? EidNavigation { get; set; }
}