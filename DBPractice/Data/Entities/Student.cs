using System;
using System.Collections.Generic;
using DBPractice.Validation;

namespace DBPractice.Data.Entities;

public partial class Student
{
    public int StudentId { get; set; }
    [CgpaValidation]
    public string? Name { get; set; }

   
    public double? Cgpa { get; set; }

    public string? Department { get; set; }
}
