using System.ComponentModel.DataAnnotations;

namespace Employee.Entities;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
}