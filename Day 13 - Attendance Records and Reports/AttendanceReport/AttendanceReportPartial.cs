
using System;

namespace AttendanceReport
{
    public partial class AttendanceReport
    {
        public void DisplayReport()
        {
            Console.WriteLine("\nATTENDANCE REPORT");
            Console.WriteLine($"Report ID: {ReportId}");
            Console.WriteLine($"Student Name: {StudentName}");
            Console.WriteLine($"Attendance: {AttendancePercentage}%");
            Console.WriteLine($"Grade: {Grade}");
        }

        public bool IsEligible()
        {
            return AttendancePercentage >= 75;
        }
    }
}
