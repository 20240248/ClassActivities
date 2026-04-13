using ClassAct1.Data;
using ClassAct1.DTOs.Student;
using ClassAct1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClassAct1.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var students = _context.Students.ToList();

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateStudentDto form)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Form data state is not valid";
                return RedirectToAction("Index");
            }

            var newStudent = new Student()
            {
                FirstName = form.FirstName,
                LastName = form.LastName,
                Age = form.Age,
                Course = form.Course
            };

            try
            {
                _context.Add<Student>(newStudent);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.ToString();
                return RedirectToAction("Index");
            }

            TempData["Success"] = "Successfully saved student";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                TempData["Error"] = "Student not found";
                return RedirectToAction("Index");
            }

            var editStudent = new EditStudentDto()
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                Age = student.Age,
                Course = student.Course,
                Id = student.Id
            };

            return View(editStudent);
        }

        [HttpPost]
        public IActionResult Edit(EditStudentDto form)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Form data state is not valid";
                return RedirectToAction("Index");
            }

            var student = _context.Students.FirstOrDefault(s => s.Id == form.Id);

            if (student == null)
            {
                TempData["Error"] = "Student not found";
                return RedirectToAction("Index");
            }

            student.FirstName = form.FirstName;
            student.LastName = form.LastName;
            student.Age = form.Age;
            student.Course = form.Course;

            TempData["Success"] = "Successfully edited student";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                TempData["Error"] = "Student does not exist"; 
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public IActionResult Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["Error"] = "Student not found";
                return RedirectToAction("Index");
            }
            _context.Students.Remove(student);
            _context.SaveChanges();
            TempData["Success"] = "Successfully deleted student";
            return RedirectToAction("Index");
        }
    }
}
