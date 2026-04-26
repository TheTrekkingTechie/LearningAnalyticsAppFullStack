namespace LearningAnalyticsApp.Models
{
    public class Assessment
    {
        public int AssessmentId { get; set; } //PK

        public int ModuleID { get; set; } //FK

        public string AssessmentName { get; set; }
        public string AssessmentType { get; set; } //e.g., "Exam", "Coursework", "Project"

        public double Weighting { get; set; } // Percentage

        public DateTime AssessmentDate { get; set; }

    }
}
