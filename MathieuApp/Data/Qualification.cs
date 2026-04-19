using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Qualification
{
    public int Id { get; set; }

    public int Level { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Master> Masters { get; set; } = new List<Master>();

    public virtual ICollection<QualificationRequest> QualificationRequests { get; set; } = new List<QualificationRequest>();
}
