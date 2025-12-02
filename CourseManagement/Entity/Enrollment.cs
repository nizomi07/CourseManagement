namespace ConsoleApp1.Entity;

public class Enrollment : BaseEntity
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    
    public Enrollment() { }

    public Enrollment(int studentId, int courseId)
    {
        StudentId = studentId;
        CourseId = courseId;
    }

    public Enrollment(int id, int studentId, int courseId)
    {
        Id = id;
        StudentId = studentId;
        CourseId = courseId;
    }

    public Enrollment(int studentId, int courseId, DateTime enrollmentDate)
    {
        StudentId = studentId;
        CourseId = courseId;
        EnrollmentDate = enrollmentDate;
    }

    public Enrollment(int id, int studentId, int courseId, DateTime enrollmentDate)
    {
        Id = id;
        StudentId = studentId;
        CourseId = courseId;
        EnrollmentDate = enrollmentDate;
    }
}