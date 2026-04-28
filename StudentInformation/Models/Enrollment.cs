namespace StudentInformation.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public string Semester { get; set; } 
        public string SchoolYear { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public decimal Grade { get; set; } 
    }
}
