using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class QualificationRequest
{
    public int Id { get; set; }

    public int MasterId { get; set; }

    public int RequestedQualificationId { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Qualification RequestedQualification { get; set; } = null!;

    public virtual User? ReviewedByNavigation { get; set; }
}
