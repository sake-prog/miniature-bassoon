//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using Task2.Data;
//using Task2.Models;

//namespace Task2.Controllers
//{
//    public class DepartmentController : Controller
//    {
//        public readonly DataContext _dataContext;

            
//        public DepartmentController(DataContext dataContext)
//        {
//            _dataContext = dataContext;
//        }
//        [HttpGet]
//        public IActionResult Index(Department department)
//        {
//            var dep = _dataContext.Departments.ToList();
//            return View(dep);
//        }

//        [HttpGet]
//        public IActionResult Add()
//        {
//            return View();
//        }

//        [HttpPost]

//        public IActionResult Add(Department department)
//        {
//            if(ModelState.IsValid && department !=null)
//            {
//                _dataContext.Departments.Add(department);
//                _dataContext.SaveChanges(); 
//            }
           
//            return View();
//        }
//    }
//}
