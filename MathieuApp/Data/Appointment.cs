using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Appointment
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int MasterId { get; set; }

    public int ServiceId { get; set; }

    public DateTime AppointmentTime { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual Master Master { get; set; } = null!;

    public virtual Queue? Queue { get; set; }

    public virtual Service Service { get; set; } = null!;
}
