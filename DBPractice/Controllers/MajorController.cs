using DBPractice.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBPractice.Controllers
{
    public class MajorController(UmsDbContext _db): Controller
    {
        public IActionResult Index()
        {
            var major = _db.Majors.Include(e=>e.Faculty).ToList();
            return View(major);
        }
    }
}
