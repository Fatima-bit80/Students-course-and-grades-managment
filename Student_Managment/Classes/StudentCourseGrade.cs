using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Student_Managment
{
    public class StudentCourseGrade
    {
    public int FileNb { get; set; }
            public string CourseCode { get; set; }        // From Course.code
            public DateTime RegistrationDate { get; set; } // From StudentCourse.date
            public DateTime GradeDate { get; set; }       // From Grade.date
            public double Grade { get; set; }            // From Grade.grade

        public int Semester { get; set; }
        public string Status { get; set; }

        public int Year { get; set; }


        public StudentCourseGrade(int fileNb,string courseCode, DateTime registrationDate, DateTime gradeDate, double grade,int semester,int year)
        {
            FileNb = fileNb;
            CourseCode = courseCode;
            RegistrationDate = registrationDate;
            GradeDate = gradeDate;
            Grade = grade;
            Status = (Grade >= 50) ? "passes" : "failed";
            Semester = semester;
            Year = year;
        }


    }
}