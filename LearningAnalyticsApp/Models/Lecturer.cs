namespace LearningAnalyticsApp.Models
{
    public class Lecturer
    {
        public int LecturerId { get; set; } // Primary Key
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }

        // Navigation property for later
        // public ICollection<ModuleLecturer> ModuleLecturers { get; set; }

    }
}
