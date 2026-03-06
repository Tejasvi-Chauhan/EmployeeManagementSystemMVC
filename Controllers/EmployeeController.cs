using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystemMVC.Data;
using EmployeeManagementSystemMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
              _context = context;

        }
      
        public async Task<IActionResult> Index()
        {
            var employee = await _context.Employees.ToListAsync();
            return View(employee);
        }
        public IActionResult Create()
        {   
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee em)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _context.Employees.AddAsync(em);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                return View();
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"An error occurred while creating an employee: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An error occurred while creating the employee. Please try again.");
                return View();
            }
            }
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                {
                return NotFound();
            }

            return View(employee);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Employee em)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                {
                    return NotFound();
                }
                if (ModelState.IsValid)
                {
                    employee.Name = em.Name;
                    employee.Email = em.Email;
                    employee.Department = em.Department;
                    employee.Salary = em.Salary;
                    _context.Employees.Update(employee);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");

                }

                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while editing the employee: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An error occurred while editing the employee. Please try again.");
                return View();
            }

        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the employee: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the employee. Please try again.");
                return RedirectToAction("Index");

            }
        }
    }
}
