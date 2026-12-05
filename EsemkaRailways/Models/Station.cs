using System;
using System.Collections.Generic;

namespace EsemkaRailways.Models;

public partial class Station
{
    public int StationId { get; set; }

    public string? StationName { get; set; }

    public string? Location { get; set; }

    public virtual ICollection<Schedule> ScheduleArrivalStations { get; set; } = new List<Schedule>();

    public virtual ICollection<Schedule> ScheduleDepartureStations { get; set; } = new List<Schedule>();
}
