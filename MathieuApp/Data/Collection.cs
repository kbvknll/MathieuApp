using System;
using System.Collections.Generic;

namespace MathieuApp.Data;

public partial class Collection
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Direction> Directions { get; set; } = new List<Direction>();

    public override string ToString()
    {
        return Name ?? "Коллекция не указана";
    }
}
