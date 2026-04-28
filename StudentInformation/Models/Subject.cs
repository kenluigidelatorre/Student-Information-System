using System.ComponentModel.DataAnnotations;

namespace StudentInformation.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        [Required]
        public string SubjectCode { get; set; } 
        [Required]
        public string Title { get; set; }
        public int Units { get; set; }
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
