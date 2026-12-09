namespace StudentRegistry.Entities;

public class Person
{
    public int ID { get; set; }
    public string LastName { get; set; } = null!;
    public string GivenName { get; set; } = null!;
    public string MiddleName { get; set; } = null!;
}
