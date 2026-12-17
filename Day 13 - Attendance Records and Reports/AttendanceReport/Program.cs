// Day 13 -         Set 3 – Attendance Records and Reports

#region Task 1

//1.	Create an AttendanceRecord as a positional record and a readonly struct for a Duration value; compare equality behaviour.

//using System;
//public record AttendanceRecord(
//    int StudentId,
//    string StudentName,
//    double AttendancePercentage
//);
//public readonly struct Duration
//{
//    public int Hours { get; }
//    public int Minutes { get; }
//    public Duration(int hours, int minutes)
//    {
//        Hours = hours;
//        Minutes = minutes;
//    }
//    public override string ToString()
//    {
//        return $"{Hours} hours and {Minutes} minutes";
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        AttendanceRecord record1 =
//            new AttendanceRecord(101, "Laksh", 86);

//        AttendanceRecord record2 =
//            new AttendanceRecord(101, "Laksh", 86);
//        Duration duration1 = new Duration(2, 30);
//        Duration duration2 = new Duration(2, 30);

//        Console.WriteLine("Attendance");

//        Console.WriteLine($"Student ID: {record1.StudentId}");
//        Console.WriteLine($"Student Name: {record1.StudentName}");
//        Console.WriteLine($"Attendance: {record1.AttendancePercentage}%");

//        Console.WriteLine("Equality");

//        Console.WriteLine($"Record Equality: {record1 == record2}");
//        Console.WriteLine($"Duration Equality: {duration1.Equals(duration2)}");

//        Console.WriteLine("Duration Details");

//        Console.WriteLine($"Duration 1: {duration1}");
//        Console.WriteLine($"Duration 2: {duration2}");
//    }
//}

#endregion

#region Task 2

// 	2 .Use a switch expression with relational patterns to convert the attendance percentage into a grade band

//using System;
//public record AttendanceRecord(
//    int StudentId,
//    string StudentName,
//    double AttendancePercentage
//);

//public readonly struct Duration
//{
//    public int Hours { get; }
//    public int Minutes { get; }
//    public Duration(int hours, int minutes)
//    {
//        Hours = hours;
//        Minutes = minutes;
//    }
//}
//class Program
//{
//    static string GetGrade(double percentage)
//    {
//        return percentage switch
//        {
//            >= 90 and <= 100 => "Excellent",
//            >= 75 and < 90 => "Good",
//            >= 60 and < 75 => "Average",
//            >= 40 and < 60 => "Poor",
//            >= 0 and < 40 => "Very Poor",
//            _ => "Invalid Attendance"
//        };
//    }
//    static void Main(string[] args)
//    {
//        AttendanceRecord student1 =
//            new AttendanceRecord(101, "Laksh", 95);

//        AttendanceRecord student2 =
//            new AttendanceRecord(102, "Rocky", 80);

//        AttendanceRecord student3 =
//            new AttendanceRecord(103, "Jack", 65);

//        AttendanceRecord student4 =
//            new AttendanceRecord(104, "Dharsh", 45);

//        AttendanceRecord student5 =
//            new AttendanceRecord(105, "Ajay", 30);
//        Console.WriteLine("Attendance Grade");
//        DisplayStudent(student1);
//        DisplayStudent(student2);
//        DisplayStudent(student3);
//        DisplayStudent(student4);
//        DisplayStudent(student5);
//    }

//    static void DisplayStudent(AttendanceRecord student)
//    {
//        string grade = GetGrade(student.AttendancePercentage);

//        Console.WriteLine(
//            $"ID: {student.StudentId}, " +
//            $"Name: {student.StudentName}, " +
//            $"Attendance: {student.AttendancePercentage}%, " +
//            $"Grade: {grade}"
//        );
//    }
//}

#endregion

#region Task 3

// 3.	Create a partial class for a generated report model and add behaviour in a second file.

//using System;
//namespace AttendanceRecords
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            AttendanceReport report = new AttendanceReport(
//                501,
//                "Dharsh",
//                85,
//                "Good"
//            );

//            report.DisplayReport();
//            bool eligible = report.IsEligible();

//            Console.WriteLine(
//                $"Eligible for Certificate: {eligible}"
//            );
//            Console.WriteLine("\nPress any key to exit...");
//            Console.ReadKey();
//        }
//    }
//}

#endregion

#region Task 4

//4.	Validate input with guard clauses and throw custom exceptions with inner exceptions; log with ILogger.
using Microsoft.Extensions.Logging;

namespace AttendanceReport
{
    class Program
    {
        static void Main(string[] args)
        {
            using ILoggerFactory loggerFactory =
                LoggerFactory.Create(builder =>
                    builder.AddConsole());

            ILogger<AttendanceValidator> logger =
                loggerFactory.CreateLogger<AttendanceValidator>();

            AttendanceValidator validator =
                new AttendanceValidator(logger);

            // Create attendance record with invalid data
            AttendanceRecord record =
                new AttendanceRecord(101, "Dharsh", 120);

            try
            {
                validator.Validate(record);

                Console.WriteLine("Attendance record is valid.");
            }
            catch (AttendanceDataException ex)
            {
                Console.WriteLine("\nCUSTOM EXCEPTION:");
                Console.WriteLine(ex.Message);

                Console.WriteLine("\nORIGINAL ERROR:");
                Console.WriteLine(ex.InnerException?.Message);
            }

            Console.WriteLine("\nProgram completed.");
            Console.ReadKey();
        }
    }
}


#endregion


#region   Task 5
#endregion