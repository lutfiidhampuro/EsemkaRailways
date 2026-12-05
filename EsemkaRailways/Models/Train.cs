using System;
using System.Collections.Generic;

namespace EsemkaRailways.Models;

public partial class Train
{
    public int TrainId { get; set; }

    public string? TrainName { get; set; }

    public int? Capacity { get; set; }

    public string? Type { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
