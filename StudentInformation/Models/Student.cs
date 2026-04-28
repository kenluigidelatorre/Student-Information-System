using System.ComponentModel.DataAnnotations;

namespace StudentInformation.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Sex { get; set; }
        [Required]
        public int Age { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
