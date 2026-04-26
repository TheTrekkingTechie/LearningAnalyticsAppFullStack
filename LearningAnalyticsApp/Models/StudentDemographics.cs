namespace LearningAnalyticsApp.Models
{
    public class StudentDemographics
    {
        public int StudentID { get; set; } //PK and FK
        public string Disability { get; set; }
        public string Ethnicity { get; set; }
        public string Religion { get; set; }
        public string Sexuality { get; set; }
        public string Gender { get; set; }

        //navigation property
        public Student Student { get; set; }

    }
}
