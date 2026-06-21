using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Student_Managment
{
    public class Courses
    {
        public string CourseCode { get; set; }        // From Course.code
        public DateTime RegistrationDate { get; set; } // From StudentCourse.date
       public int Year { get; set; }

        public int Semester { get; set; }
        public string Status { get; set; }

      


        public Courses(string courseCode, DateTime registrationDate,int accepted, int semester, int year)
        {
            CourseCode = courseCode;
            RegistrationDate = registrationDate;
          
              Year = year;  
            Semester = semester;
        
            Status = (accepted == 1) ? "registered" : "pending";
        }


    }
}