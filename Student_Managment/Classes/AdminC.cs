using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Student_Managment
{
 
        public class AdminC
        {
            public int ID { get; set; }
            public string Fname { get; set; }
            public string Lname { get; set; }
            public DateTime DateOfBirth { get; set; }
            public int Phone { get; set; }
            public string Picture { get; set; }
            public string Email { get; set; }
            public DateTime RegistrationDate { get; set; }
            public string Password { get; set; }

            public AdminC(int id, string fname, string lname, DateTime dateOfBirth, int phone,
                         string picture, string email, DateTime registrationDate, string password)
            {
                ID = id;
                Fname = fname;
                Lname = lname;
                DateOfBirth = dateOfBirth;
                Phone = phone;
                Picture = picture;
                Email = email;
                RegistrationDate = registrationDate;
                Password = password;
            }

            // Optional: parameterless constructor if needed
            public AdminC() { }
        }
    }
