using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystemMVC.Data;
using EmployeeManagementSystemMVC.Models;

namespace EmployeeManagementSystemMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
              _context = context;

        }
      
        public IActionResult Index()
        {
            var employee = _context.Employees.ToList();
            return View(employee);
        }
        public IActionResult Create()
        {   
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee em)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(em);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
             return View();
        }
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
                {
                return NotFound();
            }

            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(int id, Employee em)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null) {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                employee.Name = em.Name;
                employee.Email = em.Email;
                employee.Department = em.Department;
                employee.Salary = em.Salary;
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }

            return View();

        }
        
        public IActionResult Delete(int id )
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
            {
                return NotFound();
            }
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");

         
        }
    }
}
