using DBPractice.Data;
using DBPractice.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DBPractice.Controllers
{
    public class StudentController( UmsDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            List<Student>data= _context.Students.ToList();
            return View(data);
        }
        public IActionResult Delete(int sid)
        {
            var data = _context.Students.FirstOrDefault(e=> e.StudentId == sid);
            if(data !=null)
            {
                _context.Students.Remove(data);
                _context.SaveChanges();

            }

            return RedirectToAction("Index");
        }
      
        [HttpGet]
        public IActionResult Add(int sid)
        {
            var data = _context.Students.FirstOrDefault(s => s.StudentId == sid);
            if (data == null)
            {
                data = new Student();

            }
            return View(data);
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            if(ModelState.IsValid)
            {
                var duplicate = _context.Students.FirstOrDefault(e => e.Name == student.Name && e.StudentId!=student.StudentId);
                if (duplicate != null)
                {
                    ModelState.AddModelError("Name", "Duplicate Entry");
                    return View(student);
                }
                if (student.StudentId == 0)
                {
                    _context.Students.Add(student);
                }
                else
                {
                    _context.Students.Update(student);
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
           


            return View(student);


        }
    }
}
