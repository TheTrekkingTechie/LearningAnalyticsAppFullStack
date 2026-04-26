namespace LearningAnalyticsApp.Models
{
    public class ModuleLecturer
    {
        // This is a join table for the many-to-many relationship between Module and Lecturer
        public int ModuleID { get; set; } //FK
        public int LecturerId { get; set; } //FK

    }
}
