namespace LearningAnalyticsApp.Models
{
    public class Marks
    {
        public int MarksID { get; set; } //PK
        public int StudentID { get; set; } //FK
        public int AssessmentId { get; set; } //FK
        public double Mark { get; set; } // The actual mark, percentage 
        public DateTime MarkedDate { get; set; } // When the mark was recorded


    }
}
