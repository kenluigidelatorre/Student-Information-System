using System.ComponentModel.DataAnnotations;

namespace StudentInformation.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        [Required, StringLength(50)]
        public string DepartmentCode { get; set; } 
        [Required, StringLength(100)]
        public string Name { get; set; }
        public string Office { get; set; }
        public ICollection<Course>? Courses { get; set; }
        public ICollection<Instructor>? Instructors { get; set; }
    }
}
