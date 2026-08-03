using System;
using System.Collections.Generic;

namespace DBPractice.Data.Entities;

public partial class Faculty
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public virtual ICollection<Major> Majors { get; set; } = new List<Major>();
}
