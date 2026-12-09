namespace StudentRegistry.Entities;

public class Student
{
    public int PersonID { get; set; }
    public int ProgramID { get; set; }
    public string Number { get; set; } = null!;
    public int Year { get; set; }
}