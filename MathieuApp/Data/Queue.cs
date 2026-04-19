using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Queue
{
    public int Id { get; set; }

    public int MasterId { get; set; }

    public int AppointmentId { get; set; }

    public int QueueNumber { get; set; }

    public DateOnly QueueDate { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual Master Master { get; set; } = null!;
}
