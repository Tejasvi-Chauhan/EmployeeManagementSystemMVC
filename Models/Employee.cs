using System.ComponentModel.DataAnnotations;// This library gives you validation attributes like [Required] and [EmailAddress]
using EmployeeManagementSystemMVC.Data;
using EmployeeManagementSystemMVC.Models;
namespace EmployeeManagementSystemMVC.Models //A namespace is like a folder/address for your code. It prevents naming conflicts between classes.
{
    public class Employee
    {   

        public int Id { get; set; }

        [Required(ErrorMessage="Name is Mandatory")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-mail is Mandatory")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Department is Mandatory")]
        public string Department { get; set; }
        [Required(ErrorMessage = "Salary is Mandatory")]
        public int Salary { get; set; }
    }
}
