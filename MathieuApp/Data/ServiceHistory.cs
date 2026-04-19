using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class ServiceHistory
{
    public int Id { get; set; }

    public int ServiceId { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string? OldName { get; set; }

    public decimal? OldPrice { get; set; }

    public int? OldDuration { get; set; }

    public virtual Service Service { get; set; } = null!;
}
