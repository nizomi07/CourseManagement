namespace ConsoleApp1.Entity;

public class Student : BaseEntity
{
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    
    public Student() { }
    public Student(string name, DateTime dateOfBirth)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
    public Student(int id, string name, DateTime dateOfBirth)
    {
        Id = id;
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}