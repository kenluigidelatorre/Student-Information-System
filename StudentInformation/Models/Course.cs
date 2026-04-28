using System.ComponentModel.DataAnnotations;

namespace StudentInformation.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        [Required]
        public string CourseCode { get; set; } 
        [Required]
        public string Title { get; set; }
        public int YearsToComplete { get; set; }
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Student>? Students { get; set; }
    }
}