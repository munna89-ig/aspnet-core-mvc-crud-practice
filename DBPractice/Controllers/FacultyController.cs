using DBPractice.Data;
using DBPractice.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DBPractice.Controllers
{
    public class FacultyController (UmsDbContext _context): Controller
    {
        public IActionResult Index()
        {
           
            
           List<Faculty> data = _context.Faculties.ToList();
            return View(data);
        }
    }
}
