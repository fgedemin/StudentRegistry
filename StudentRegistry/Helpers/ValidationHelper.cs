using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StudentRegistry.Helpers;

internal static class ValidationHelper
{
    internal static bool IsStudentNumber(string? value)
    {
        return value is { Length: <= 10 } && value.All(char.IsAsciiDigit);
    }

    internal static string ValidateNames(string? lastName, string? firstName, string? middleName)
    {
        var sb = new StringBuilder();

        ValidateName(sb, "Last name", lastName);
        ValidateName(sb, "First name", firstName);
        ValidateName(sb, "Middle name", middleName);

        return sb.ToString().TrimEnd();
    }

    internal static string ValidateStudent(string? rawPersonID, int? programId, string? rawYear, string? studentNumber, out int personId, out int year)
    {
        var sb = new StringBuilder();


        if (int.TryParse(rawPersonID, out personId) is false)
        {
            sb.AppendLine("Person ID is not valid!");
        }

        if (int.TryParse(rawYear, out year) is false)
        {
            sb.AppendLine("Year must be a whole number from 1 to 5.");
        }

        if (programId == 0)
        {
            sb.AppendLine("Select a valid program.");
        }

        if (IsStudentNumber(studentNumber) is false)
        {
            sb.AppendLine("Student number must be a whole number with a maximum of 10 digits.");
        }

        return sb.ToString().TrimEnd();        
    }

    private static void ValidateName(StringBuilder sb, string fieldName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            sb.AppendLine($"{fieldName} is required.");
        }
        else if (value.Length > 100)
        {
            sb.AppendLine($"{fieldName} must be at most 100 characters.");
        }
    }
}
