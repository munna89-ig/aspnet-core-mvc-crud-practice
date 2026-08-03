using DBPractice.Data;
using DBPractice.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DBPractice.Controllers
{
    public class PatientController(UmsDbContext _db) : Controller
    {
        public IActionResult Index()
        {
            List<Patient> patients = _db.Patients.Where(e => e.Bmi >= 22 && e.Bmi <= 25 && e.LowestVitalScore >= 80
                                                             && e.TotalCheckups >= 5).ToList();

            return View(patients);
        }
    }
}
