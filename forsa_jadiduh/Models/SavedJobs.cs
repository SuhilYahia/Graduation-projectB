using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace forsa_jadiduh.Models;

public partial class SavedJobs
{
    public int Aid { get; set; }

    public int? JID { get; set; }
    public int? UserID { get; set; }
    public int? CID { get; set; }
    public int? EID { get; set; }

    public virtual Employment? EidSaveJob { get; set; }
    public virtual User? UserSaveJob { get; set; }
    public virtual Collage? CollageSaveJob { get; set; }
    public virtual Job? JObSaveJob { get; set; }
    
    // [JsonIgnore]
    //public virtual Job? JidNavigation { get; set; }

    //[JsonIgnore]
    //public virtual Applicant? AidNavigation { get; set; }
}
