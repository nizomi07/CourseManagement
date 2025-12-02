using System.ComponentModel.DataAnnotations;

namespace ConsoleApp1.Entity;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
}