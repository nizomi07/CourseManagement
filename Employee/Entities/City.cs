namespace Employee.Entities;

public class City : BaseEntity
{
    public string Name { get; set; }
    
    public City() { }

    public City(int id, string name)
    {
        Id = id;
        Name = name;
    }
}