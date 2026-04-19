using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Master
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int QualificationId { get; set; }

    public DateOnly? HireDate { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual Qualification Qualification { get; set; } = null!;

    public virtual ICollection<QualificationRequest> QualificationRequests { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<Queue> Queues { get; set; } = new List<Queue>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual User User { get; set; } = null!;
}
