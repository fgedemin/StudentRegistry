using StudentRegistry.Entities;
using StudentRegistry.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Helpers;

public class DataAccessHelper
{
    private static readonly StringBuilder errorBuilder = new();
    private static readonly string serverName = "(local)";
    private static readonly string connectionString = $@"Server={serverName}; Database=StudentMaintenance; 
Integrated Security=SSPI";

    #region Person CRUD
    public static IResult AddPerson(string lastName, string givenName, string middleName)
    {
        errorBuilder.Clear();

        if (string.IsNullOrWhiteSpace(givenName))
            errorBuilder.AppendLine("Given Name cannot be empty!");
        else if (givenName.Length > 100)
            errorBuilder.AppendLine("Given Name cannot be more than 100 characters!");

        if (string.IsNullOrWhiteSpace(middleName))
            errorBuilder.AppendLine("Middle Name cannot be empty!");
        else if (middleName.Length > 100)
            errorBuilder.AppendLine("Middle Name cannot be more than 100 characters!");

        if (string.IsNullOrWhiteSpace(lastName))
            errorBuilder.AppendLine("Last Name cannot be empty!");
        else if (lastName.Length > 100)
            errorBuilder.AppendLine("Last Name cannot be more than 100 characters!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to add a person.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_add_person", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@lastname", SqlDbType.NVarChar, 100).Value = lastName;
            command.Parameters.Add("@firstname", SqlDbType.NVarChar, 100).Value = givenName;
            command.Parameters.Add("@middlename", SqlDbType.NVarChar, 100).Value = middleName;

            connection.Open();

            if (command.ExecuteNonQuery() == 0)
                return new ErrorResult("Failed to add Person.");

            return new OkResult("Person has been added.");
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult EditPerson(string rawID, string lastName, string givenName, string middleName)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawID, out int personID) is false)
            errorBuilder.AppendLine("Person ID is not valid!");

        if (string.IsNullOrWhiteSpace(givenName))
            errorBuilder.AppendLine("Given Name cannot be empty!");
        else if (givenName.Length > 100)
            errorBuilder.AppendLine("Given Name cannot be more than 100 characters!");

        if (string.IsNullOrWhiteSpace(middleName))
            errorBuilder.AppendLine("Middle Name cannot be empty!");
        else if (middleName.Length > 100)
            errorBuilder.AppendLine("Middle Name cannot be more than 100 characters!");

        if (string.IsNullOrWhiteSpace(lastName))
            errorBuilder.AppendLine("Last Name cannot be empty!");
        else if (lastName.Length > 100)
            errorBuilder.AppendLine("Last Name cannot be more than 100 characters!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to edit a person.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_edit_person", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@id", SqlDbType.Int).Value = personID;
            command.Parameters.Add("@lastname", SqlDbType.NVarChar, 100).Value = lastName;
            command.Parameters.Add("@givenname", SqlDbType.NVarChar, 100).Value = givenName;
            command.Parameters.Add("@middlename", SqlDbType.NVarChar, 100).Value = middleName;

            connection.Open();

            if (command.ExecuteNonQuery() == 0)
                return new ErrorResult($"Person with ID {personID} does not exist!");

            return new OkResult("Person has been updated.");
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult DeletePerson(string rawID)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawID, out int personID) is false)
            errorBuilder.AppendLine("ID is not valid!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to delete a person.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_delete_person", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@id", SqlDbType.Int).Value = personID;

            connection.Open();

            if (command.ExecuteNonQuery() == 0)
                return new ErrorResult($"Person with ID {personID} does not exist!");

            return new OkResult("Person has been deleted.");
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult ViewPerson(string rawID)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawID, out int personID) is false)
            errorBuilder.AppendLine("ID is not valid!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to view a person.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_view_person", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@id", SqlDbType.Int).Value = personID;

            connection.Open();

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return new ErrorResult($"Person with ID {personID} not found!");

            var person = new Person
            {
                ID = reader.GetInt32(reader.GetOrdinal("Person ID")),
                LastName = reader.GetString(reader.GetOrdinal("Last Name")),
                GivenName = reader.GetString(reader.GetOrdinal("Given Name")),
                MiddleName = reader.GetString(reader.GetOrdinal("Middle Name"))
            };

            return new OkResult(person);
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }
    #endregion

    #region Student CRUD
    public static IResult AddStudent(string rawPersonID, int? programID, string rawYear, string rawStudentNumber)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawPersonID, out int personID) is false)
            errorBuilder.AppendLine("Person ID is not valid!");

        if (programID is null)
            errorBuilder.AppendLine("Program selected is invalid!");

        if (ulong.TryParse(rawStudentNumber, out ulong studentNumber) is false)
            errorBuilder.AppendLine("Student Number is not valid!");
        else if (rawStudentNumber.Length != 10)
            errorBuilder.AppendLine("Student Number should have an exact 10 characters!");

        if (int.TryParse(rawYear, out int year) is false)
            errorBuilder.AppendLine("Year is not valid!");
        else if (year < 1 || year > 5)
            errorBuilder.AppendLine("Year should be at values 1 to 5!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to add a student.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_add_student", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@personid", SqlDbType.Int).Value = personID;
            command.Parameters.Add("@studentnumber", SqlDbType.NVarChar, 10).Value = studentNumber.ToString();
            command.Parameters.Add(@"programid", SqlDbType.Int).Value = programID;
            command.Parameters.Add("@year", SqlDbType.Int).Value = year;

            var resultParam = command.Parameters.Add("@result", SqlDbType.Int);
            resultParam.Direction = ParameterDirection.Output;

            connection.Open();

            command.ExecuteNonQuery();

            return (int)resultParam.Value switch
            {
                1 => new OkResult("Student has been added."),
                10 => new ErrorResult($"Person with ID {personID} does not exist!"),
                20 => new ErrorResult($"Program with ID {programID} does not exist!"),
                30 => new ErrorResult("Person is already assigned!"),
                _ => new ErrorResult("Failed to add Student."),
            };
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult EditStudent(string rawPersonID, int? programID, string rawYear, string rawStudentNumber)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawPersonID, out int personID) is false)
            errorBuilder.AppendLine("Person ID is not valid!");

        if (programID is null)
            errorBuilder.AppendLine("Program selected is invalid!");

        if (ulong.TryParse(rawStudentNumber, out ulong studentNumber) is false)
            errorBuilder.AppendLine("Student Number is not valid!");
        else if (rawStudentNumber.Length != 10)
            errorBuilder.AppendLine("Student Number should have an exact 10 characters!");

        if (int.TryParse(rawYear, out int year) is false)
            errorBuilder.AppendLine("Year is not valid!");
        else if (year < 1 || year > 5)
            errorBuilder.AppendLine("Year should be at values 1 to 5!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to add a student.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_edit_student", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@personid", SqlDbType.Int).Value = personID;
            command.Parameters.Add("@studentnumber", SqlDbType.NVarChar, 10).Value = studentNumber.ToString();
            command.Parameters.Add("@programid", SqlDbType.Int).Value = programID;
            command.Parameters.Add("@year", SqlDbType.Int).Value = year;

            var resultParam = command.Parameters.Add("@result", SqlDbType.Int);
            resultParam.Direction = ParameterDirection.Output;

            connection.Open();

            command.ExecuteNonQuery();

            return (int)resultParam.Value switch
            {
                1 => new OkResult("Student has been updated."),
                20 => new ErrorResult($"Program with ID {programID} does not exist!"),
                _ => new ErrorResult("Failed to add Student."),
            };
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult DeleteStudent(string rawID)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawID, out int personID) is false)
            errorBuilder.AppendLine("ID is not valid!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to delete a student.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_delete_student", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@id", SqlDbType.Int).Value = personID;

            connection.Open();

            if (command.ExecuteNonQuery() == 0)
                return new ErrorResult($"Person with ID {personID} does not exist!");

            return new OkResult("Student has been deleted.");
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }

    public static IResult ViewStudent(string rawID)
    {
        errorBuilder.Clear();

        if (int.TryParse(rawID, out int personID) is false)
            errorBuilder.AppendLine("ID is not valid!");

        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to view a student.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_view_student", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@id", SqlDbType.Int).Value = personID;

            connection.Open();

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return new ErrorResult($"Person with ID {personID} not found!");

            var student = new Student
            {
                PersonID = reader.GetInt32(reader.GetOrdinal("Person ID")),
                ProgramID = reader.GetInt32(reader.GetOrdinal("Program ID")),
                Number = reader.GetString(reader.GetOrdinal("Student Number")),
                Year = reader.GetInt32(reader.GetOrdinal("Year"))
            };
            
            return new OkResult(student);
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }
    #endregion

    #region Program CRUD

    public static IResult ViewAllPrograms()
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_view_programs", connection);

            command.CommandType = CommandType.StoredProcedure;

            connection.Open();

            using var reader = command.ExecuteReader();

            var list = new List<Program>();

            while (reader.Read())
                list.Add(new Program
                {
                    ID = reader.GetInt32(reader.GetOrdinal("Program ID")),
                    Description = reader.GetString(reader.GetOrdinal("Program Description"))
                });

            return new OkResult(list);
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }
    #endregion

    #region Student Details CRUD
    public static IResult ViewStudentDetails(string? rawStudentNumber, string? rawPersonID)
    {
        int? personID = null;

        errorBuilder.Clear();
        if (rawStudentNumber is not null)
            if (ulong.TryParse(rawStudentNumber, out _) is false)
                errorBuilder.AppendLine("Student Number is not valid!");
            else if (rawStudentNumber.Length != 10)
                errorBuilder.AppendLine("Student Number should have an exact 10 characters!");

        if (rawPersonID is not null)
            if (int.TryParse(rawPersonID, out int id) is false)
                errorBuilder.AppendLine("Person ID is not valid!");
            else
                personID = id;


        if (errorBuilder.Length > 0)
            return new ErrorResult($"An error occured while trying to view all student details.{Environment.NewLine}{errorBuilder}");

        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("sp_view_student_detailed", connection);

            command.CommandType = CommandType.StoredProcedure;

            if (!string.IsNullOrWhiteSpace(rawStudentNumber))
                command.Parameters.Add("@studentnumber", SqlDbType.NVarChar, 10).Value = rawStudentNumber;

            if (personID.HasValue)
                command.Parameters.Add(@"personid", SqlDbType.Int).Value = personID;


            connection.Open();

            using var reader = command.ExecuteReader();

            var list = new List<PersonStudentDetails>();

            while (reader.Read())
                list.Add(new PersonStudentDetails
                {
                    PersonID = reader.GetInt32(reader.GetOrdinal("Person ID")),
                    LastName = reader.GetString(reader.GetOrdinal("Last Name")),
                    GivenName = reader.GetString(reader.GetOrdinal("Given Name")),
                    MiddleName = reader.GetString(reader.GetOrdinal("Middle Name")),
                    StudentNumber = reader.IsDBNull(reader.GetOrdinal("Student Number")) ? null : reader.GetString(reader.GetOrdinal("Student Number")),
                    Program = reader.IsDBNull(reader.GetOrdinal("Program Description")) ? null : reader.GetString(reader.GetOrdinal("Program Description")),
                    Year = reader.IsDBNull(reader.GetOrdinal("Year")) ? null : reader.GetInt32(reader.GetOrdinal("Year"))
                });
                

            return new OkResult(list);
        }
        catch (Exception ex)
        {
            return new ErrorResult(ex.Message);
        }
    }
    #endregion
}