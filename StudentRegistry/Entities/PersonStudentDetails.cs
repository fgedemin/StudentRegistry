namespace StudentRegistry.Entities;

public class PersonStudentDetails
{
    public int PersonID { get; set; }
    public string GivenName { get; set; } = null!;
    public string MiddleName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? StudentNumber { get; set; }
    public string? Program { get; set; }
    public int? Year { get; set; }

    public bool HasStudentInfo => !string.IsNullOrWhiteSpace(StudentNumber) && !string.IsNullOrWhiteSpace(Program) && Year.HasValue;
    public string Name => $"{LastName}, {GivenName} {MiddleName}";
    public string ProgYear => $"{Program} / {Year}";
}