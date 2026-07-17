using Microsoft.AspNetCore.Mvc;
using Task2.Data;
using Task2.Models;

namespace Task2.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly DataContext _context;

        public EmployeeController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.Id = Guid.NewGuid();

                foreach (var edu in employee.EducationDetails)
                {
                    edu.Id = Guid.NewGuid();
                    edu.EmployeeId = employee.Id;
                }
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            } 
            return View(employee);

        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Employee Updated Successfully"
                });
            }

            return Json(new
            {
                success = false,
                message = "Update Failed"
            });
        }

        [HttpGet]
        public IActionResult Delete(Guid id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteCofirmed(Guid id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return Json(new
                {
                    success = true,
                    message = "Employee Deleted Successfully"
                });
            }
            return Json(new
            {
                success = false,
                message = "Employee not found"
            });
        }

        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return PartialView("Details", employee);

        }
    }
}
