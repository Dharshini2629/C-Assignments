using Microsoft.Extensions.Logging;

namespace AttendanceReport
{
    public class AttendanceValidator
    {
        private readonly ILogger<AttendanceValidator> _logger;

        public AttendanceValidator(
            ILogger<AttendanceValidator> logger)
        {
            _logger = logger;
        }

        public void Validate(AttendanceRecord record)
        {
            // Guard clause
            ArgumentNullException.ThrowIfNull(record);

            try
            {
                // Validate student name
                if (string.IsNullOrWhiteSpace(record.StudentName))
                {
                    throw new ArgumentException(
                        "Student name cannot be empty.");
                }

                // Validate attendance percentage
                if (record.AttendancePercentage < 0 ||
                    record.AttendancePercentage > 100)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(record.AttendancePercentage),
                        "Attendance must be between 0 and 100.");
                }

                _logger.LogInformation(
                    "Attendance data validated successfully for {Name}",
                    record.StudentName);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Attendance validation failed.");

                throw new AttendanceDataException(
                    "Invalid attendance record.", ex);
            }
        }
    }
}
