using System;
using System.Collections.Generic;

namespace JobUpdatesPortal.Models;

public partial class Job
{
    public int JobId { get; set; }

    public string? Title { get; set; }

    public string? Company { get; set; }

    public string? Location { get; set; }

    public string? Description { get; set; }

    public DateOnly? Posteddate { get; set; }
}
