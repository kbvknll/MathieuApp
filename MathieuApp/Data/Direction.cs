using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Direction
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CollectionId { get; set; }

    public virtual Collection Collection { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
