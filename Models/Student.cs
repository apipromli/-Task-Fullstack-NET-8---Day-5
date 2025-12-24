using System.ComponentModel.DataAnnotations;
// using WebAppMVC.Validations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorClientApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }
    }
}
