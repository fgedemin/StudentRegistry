using StudentRegistry.Entities;
using StudentRegistry.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



using Microsoft.Data.Sqlite;
using Dapper;
namespace StudentRegistry.Helpers;

public class DataAccessHelper
{
    private const int ForeignKeyConstraint = 787;

    private static readonly string DatabaseDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StudentRegistry");
    internal static string DatabasePath { get; } = Path.Combine(DatabaseDirectory, "data.db");

    internal static void Initialize()
    {
        Directory.CreateDirectory(DatabaseDirectory);

        using var conn = OpenConnection(SqliteOpenMode.ReadWriteCreate);
        using var tx = conn.BeginTransaction();

        conn.Execute("""
            create table if not exists Person (
                Id integer primary key autoincrement,
                LastName text not null,
                GivenName text not null,
                MiddleName text not null
            );

            create table if not exists Program (
                Id integer primary key,
                Description text not null
            );

            create table if not exists Student (
                PersonId integer primary key references Person(Id),
                ProgramId integer not null references Program(Id),
                StudentNumber text not null
                    check (length(StudentNumber) = 10 and StudentNumber not glob '*[^0-9]*'),
                Year integer not null check (Year between 1 and 5)
            );

            insert into Program (Id, Description) values
                (1, 'Computer Engineering'),
                (2, 'Electrical Engineering'),
                (3, 'Electronics Engineering'),
                (4, 'Mechanical Engineering'),
                (5, 'Chemical Engineering'),
                (6, 'Civil Engineering'),
                (7, 'Construction Engineering Management'),
                (8, 'Manufacturing Engineering')
            on conflict (Id) do nothing;
            """, transaction: tx);

        tx.Commit();
    }

    public static IResult AddPerson(string lastName, string givenName, string middleName)
    {
        var errors = ValidationHelper.ValidateNames(lastName, givenName, middleName);

        if (errors.Length > 0)
        {
            return new ErrorResult(errors);
        }

        return WithDatabase(conn =>
        {
            var result = conn.Execute("""
                insert into Person (LastName, GivenName, MiddleName)
                values (@lastName, @givenName, @middleName);
                """, new { lastName, givenName, middleName });

            return result is 1 ? new OkResult("Person has been added.") : new ErrorResult("Failed to add Person.");
        });
    }

    public static IResult EditPerson(string rawID, string lastName, string givenName, string middleName)
    {
        if (int.TryParse(rawID, out int personID) is false)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        var errors = ValidationHelper.ValidateNames(lastName, givenName, middleName);

        if (errors.Length > 0)
        {
            return new ErrorResult(errors);
        }

        return WithDatabase(conn =>
        {
            var result = conn.Execute("""
                update person
                set LastName = @lastName, GivenName = @givenName, MiddleName = @middleName
                where Id = @personID;
                """, new { lastName, givenName, middleName, personID });

            return result is 1 ? new OkResult("Person has been updated.") : new ErrorResult($"Person with ID {personID} does not exist!");
        });
    }

    public static IResult DeletePerson(string rawID)
    {
        if (int.TryParse(rawID, out int personID) is false)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        return WithDatabase(conn =>
        {
            try
            {
                var result = conn.Execute("delete from Person where Id = @personID;", new { personID });

                return result is 1 ? new OkResult("Person has been deleted.") : new ErrorResult($"Person with ID {personID} does not exist!");
            }
            catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == ForeignKeyConstraint)
            {
                return new ErrorResult("Remove this person from the Student registry first!");
            }
        });
    }

    public static IResult ViewPerson(string rawID)
    {
        if (int.TryParse(rawID, out int personID) is false)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        return WithDatabase(conn =>
        {
            var person = conn.QuerySingleOrDefault<Person>("""
                select Id as ID, LastName, GivenName, MiddleName
                from Person
                where Id = @personID;
                """, new { personID });

            return person is null ? new ErrorResult($"Person with ID {personID} does not exist!") : new OkResult(person);
        });
    }

    public static IResult AddStudent(string rawPersonID, int? programID, string rawYear, string rawStudentNumber)
    {
        return SaveStudent(rawPersonID, programID, rawYear, rawStudentNumber, isEdit: false);
    }

    public static IResult EditStudent(string rawPersonID, int? programID, string rawYear, string rawStudentNumber)
    {
        return SaveStudent(rawPersonID, programID, rawYear, rawStudentNumber, isEdit: true);
    }

    public static IResult DeleteStudent(string rawID)
    {
        if (int.TryParse(rawID, out int personID) is false)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        return WithDatabase(conn =>
        {
            var result = conn.Execute("delete from Student where PersonId = @personID;", new { personID });

            return result is 1 ? new OkResult("Student has been deleted.") : new ErrorResult($"No student record exists for person ID {personID}");
        });
    }

    public static IResult ViewStudent(string rawID)
    {
        if (int.TryParse(rawID, out int personID) is false)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        return WithDatabase(conn =>
        {
            var result = conn.QuerySingleOrDefault<Student>("""
                select PersonId as PersonID, ProgramId as ProgramID, StudentNumber as Number, Year
                from Student
                where PersonId = @personID;
                """, new { personID });

            return result is null ? new ErrorResult($"No student record exists for person ID {personID}") : new OkResult(result);
        });
    }

    public static IResult ViewAllPrograms()
    {
        return WithDatabase(conn =>
        {
            var result = conn.Query<Program>("select Id as ID, Description from Program order by Id;").AsList();

            return new OkResult(result);
        });
    }

    public static IResult ViewStudentDetails(string? rawStudentNumber, string? rawPersonID)
    {
        if (rawStudentNumber is not null && ValidationHelper.IsStudentNumber(rawStudentNumber) is false)
        {
            return new ErrorResult("Student number is not valid!");
        }

        if (int.TryParse(rawPersonID, out int personID) is false && rawPersonID is not null)
        {
            return new ErrorResult("Person ID is not valid!");
        }

        return WithDatabase(conn =>
        {
            var query = conn.Query<PersonStudentDetails>("""
                select p.Id as PersonID, p.LastName, p.GivenName, p.MiddleName, s.StudentNumber, pr.Description as Program, s.Year
                from Person as p
                left join Student as s on s.PersonId = p.Id
                left join Program as pr on pr.Id = s.ProgramId
                where (@personID is null or p.Id = @personID) and (@studentNumber is null or s.StudentNumber = @studentNumber)
                order by p.Id;
                """, new { personID = rawPersonID is null ? (int?)null : personID, studentNumber = rawStudentNumber }).AsList();

            return new OkResult(query);
        });
    }

    private static IResult SaveStudent(string rawPersonID, int? programID, string rawYear, string rawStudentNumber, bool isEdit)
    {
        var errors = ValidationHelper.ValidateStudent(rawPersonID, programID, rawYear, rawStudentNumber, out int personID, out int year);

        if (errors.Length > 0)
        {
            return new ErrorResult(errors);
        }

        return WithDatabase(conn =>
        {
            var sql = isEdit ?
            """
            update Student
            set ProgramId = @programID, Year = @year, StudentNumber = @studentNumber
            where PersonId = @personID;
            """ :
            """
            insert into Student (PersonId, ProgramId, Year, StudentNumber)
            values (@personID, @programID, @year, @studentNumber)
            on conflict (PersonId) do nothing;
            """;

            try
            {
                var result = conn.Execute(sql, new { personID, programID, studentNumber = rawStudentNumber, year });

                return result switch
                {
                    1 => new OkResult(isEdit ? "Student has been updated." : "Student has been added."),
                    _ => new ErrorResult(isEdit ? $"No student record exists for person ID {personID}." : $"Student with Person ID {personID} already has a student record.")
                };
            }
            catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == ForeignKeyConstraint)
            {
                return new ErrorResult(isEdit ? $"Program with ID {programID} does not exist!" : $"The person or program does not exist!");
            }
        });
    }

    private static SqliteConnection OpenConnection(SqliteOpenMode mode)
    {
        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = mode,
            ForeignKeys = true
        };

        var conn = new SqliteConnection(settings.ToString());

        try
        {
            conn.Open();
            return conn;
        }
        catch
        {
            conn.Dispose();
            throw;
        }
    }

    private static IResult WithDatabase(Func<SqliteConnection, IResult> func)
    {
        try
        {
            using var conn = OpenConnection(SqliteOpenMode.ReadWrite);

            return func(conn);
        }
        catch (SqliteException ex)
        {
            return new ErrorResult($"Database error: {ex.Message}");
        }
    }
}