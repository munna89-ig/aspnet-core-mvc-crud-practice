using System;
using System.Collections.Generic;

namespace DBPractice.Data.Entities;

public partial class Major
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public int? FacultyId { get; set; }

    public int? CreditCount { get; set; }

    public int? TutionFee { get; set; }

    public int? StudentCount { get; set; }

    public virtual Faculty? Faculty { get; set; }
}
