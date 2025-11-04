using Microsoft.AspNetCore.Mvc;
using DBconnectivityDEMO.Data;
using DBconnectivityDEMO.Models;


namespace DBconnectivityDEMO.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        //Show all students
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        //Show create form

        public IActionResult Create()
        {
            return View();
        }

        //Handle form submission

        [HttpPost]

        public IActionResult Create(Student s)
        {
            _context.Students.Add(s);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
