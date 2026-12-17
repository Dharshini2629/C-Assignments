
namespace AttendanceReport
{
    public partial class AttendanceReport
    {
        public int ReportId { get; set; }
        public string StudentName { get; set; }
        public double AttendancePercentage { get; set; }
        public string Grade { get; set; }

        public AttendanceReport(
            int reportId,
            string studentName,
            double attendancePercentage,
            string grade)
        {
            ReportId = reportId;
            StudentName = studentName;
            AttendancePercentage = attendancePercentage;
            Grade = grade;
        }
    }
}
