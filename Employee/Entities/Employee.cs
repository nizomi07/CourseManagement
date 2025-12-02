namespace Employee.Entities;

public class Employee : BaseEntity
{
    public  string FirstName { get; set; }
    public string LastName { get; set; }
    public long Age { get; set; }
    public decimal Salary { get; set; }
    public long Experience { get; set; }
    
    public Employee() { }

    public Employee(string firstName, string lastName, long age, decimal salary, long experience)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        Salary = salary;
        Experience = experience;
    }
}