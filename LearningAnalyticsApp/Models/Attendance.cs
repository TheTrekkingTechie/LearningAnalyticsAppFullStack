namespace LearningAnalyticsApp.Models
{
    public class Attendance
    {
        public int AttendanceID { get; set; } //PK
        public int StudentID { get; set; } //FK
        public int ModuleID { get; set; } //FK
        public DateTime AttendanceDate { get; set; } //date of class

        public TimeSpan AttendanceTime { get; set; } // time of class

        public string AttendanceStatus { get; set; } // e.g., "Present", "Absent", "Late"
        public string AttendanceType { get; set; } // e.g., "Lecture", "Tutorial", "Lab"
    }
}
