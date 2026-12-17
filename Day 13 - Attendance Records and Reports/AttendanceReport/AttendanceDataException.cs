namespace AttendanceReport
{
    public class AttendanceDataException : Exception
    {
        public AttendanceDataException(
            string message,
            Exception innerException) : base(message, innerException)
        {
        }
    }
}
