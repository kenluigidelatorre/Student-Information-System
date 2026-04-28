using System.ComponentModel.DataAnnotations;

namespace StudentInformation.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Specialization { get; set; } 
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Subject>? Subjects { get; set; }
    }
}
