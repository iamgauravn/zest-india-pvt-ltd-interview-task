namespace StudentManagement.Core.Entities;

public class Student : BaseEntity
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public int Age { get; set; }
    public required string Course { get; set; }
}
