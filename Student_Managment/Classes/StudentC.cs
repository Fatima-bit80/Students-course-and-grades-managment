using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;

namespace Student_Managment
{
    public class StudentC
    {
        public int FileNb { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Phone { get; set; }
        public string Picture { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int MajorId { get; set; }
        public string Password { get; set; }

        // Full constructor
        public StudentC(int fileNb, string fname, string lname, DateTime dateOfBirth, int phone,
                       string picture, string email, DateTime registrationDate,
                       int majorId, string password)
        {
            FileNb = fileNb;
            Fname = fname;
            Lname = lname;
            DateOfBirth = dateOfBirth;
            Phone = phone;
            Picture = picture ?? "pictures/user.jpg"; // fallback if null
            Email = email;
            RegistrationDate = registrationDate;
            MajorId = majorId;
            Password = password ?? "default123"; // fallback if null
        }

        // Optional parameterless constructor
        public StudentC() { 
        
        }
    }
}
   
 


  