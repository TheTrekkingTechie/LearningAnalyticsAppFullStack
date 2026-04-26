namespace LearningAnalyticsApp.Models
{
    public class StudentModule
    {
        // This is a join table for the many-to-many relationship between Student and Module
        public int StudentID { get; set; } //FK
        public int ModuleID { get; set; } //FK 

        public DateTime AcademicYear { get; set; } // To track which academic year the student took the module

    }
}
