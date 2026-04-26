using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace LearningAnalyticsApp.Models
{
    public class Student
    {
        public int StudentID { get; set; } //PK

        [MaxLength(100)]
        public string FirstName { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }
        public string Email { get; set; }

        public string Phone { get; set; }

        public DateTime EnrollmentYear { get; set; }
        public string Address { get; set; }
        public string PostCode { get; set; }
        public bool HasISP { get; set; } //has an independent support plan 

        //navigation properties
        public StudentDemographics StudentDemographics { get; set; }


    }
}
