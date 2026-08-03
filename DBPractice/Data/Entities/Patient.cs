using System;
using System.Collections.Generic;
using DBPractice.Validation;

namespace DBPractice.Data.Entities;

public partial class Patient
{
    public int PatientId { get; set; }
    [CgpaValidation]
    public string PatientName { get; set; } = null!;

    public decimal Bmi { get; set; }

    public int LowestVitalScore { get; set; }

    public int TotalCheckups { get; set; }
}
