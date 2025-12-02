namespace ConsoleApp1.Entity;

public class Course : BaseEntity
{
    public string Title { get; set; }
    public int Credits { get; set; }
    
    public Course()
    {
    }

    public Course(string title, int credits)
    {
        Title = title;
        Credits = credits;
    }
    public Course(int id, string title, int credits)
    {
        Id = id;
        Title = title;
        Credits = credits;
    }
}