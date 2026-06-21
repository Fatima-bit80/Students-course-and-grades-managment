using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;
using Student_Managment;

namespace Student_Managment.Student
{
    public partial class UpdateInfo : System.Web.UI.Page
    {
        int id;
        StudentC s;
        protected void Page_Load(object sender, EventArgs e)
        {

            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;//for validator

            if (Session["StudentId"] == null)
            {
                Response.Redirect("../Login.aspx?error=1");

            }

            id = (int)Session["StudentId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);

            if(!IsPostBack)
           { s = DBHelper.RetrieveStudentByID(id);
                fillLabels(s);
            }
        }

        protected void Update_Click(object sender, EventArgs e)
        {
            if(IsValid)
            {
                s = DBHelper.RetrieveStudentByID(id);

                s.DateOfBirth = DateTime.Parse(DOB1.Text);
                s.Fname = Fname1.Text;
                s.Lname = Lname1.Text;
                s.Password = Pass1.Text;
                s.Phone = int.Parse(Phone1.Text);
            
                did.Text = Fname1.Text;
                DBHelper.updateStudent(s);


            }
           
            


        }

        protected void fillLabels(StudentC s)
        {
            Fname1.Text = s.Fname.ToString();
            Lname1.Text = s.Lname.ToString();
            Email1.Text = s.Email.ToString();
            Pass1.Text = s.Password.ToString(); 
            DOB1.Text = s.DateOfBirth.ToString();
            RegistrationDate1.Text = s.RegistrationDate.ToString();
            FileNb1.Text = s.FileNb.ToString();
            Major1.Text = DBHelper.RetrieveMajorFromId(s.MajorId);
            Phone1.Text = s.Phone.ToString();
            NBcourses1.Text = DBHelper.NBofRegisteredCoursesOFS(s.FileNb).ToString();
            NBPendingCourses1.Text = DBHelper.NBofPendingCoursesOFS(s.FileNb).ToString();
            Average1.Text = DBHelper.StudentsAverage(s.FileNb).ToString();

            MyImage.Src = "../" + s.Picture;
        }

        protected void customValidator_ServerValidate(object source, ServerValidateEventArgs args)

        {
            
        

            string pattern = @"^[a-zA-Z]+\.[a-zA-Z]+@student.edu$";
            if (string.IsNullOrWhiteSpace(Email1.Text) || string.IsNullOrWhiteSpace(Pass1.Text) || string.IsNullOrWhiteSpace(Fname1.Text)
               || string.IsNullOrWhiteSpace(Lname1.Text) || string.IsNullOrWhiteSpace(DOB1.Text) || string.IsNullOrWhiteSpace(Phone1.Text)
                )
            {
                customValidator.ErrorMessage = "all fields must be filled";
                args.IsValid = false;
            }
            else if (!Regex.IsMatch(Email1.Text, pattern))
            {
                customValidator.ErrorMessage = "Invalid email format\nyou must enter: firstname.lastname@student.edu";
                args.IsValid = false;
            }
            else if (Pass1.Text.Length < 7 || !StaticFunctions.ContainsNumberAndLetter(Pass1.Text))
            {
                customValidator.ErrorMessage = "Password must be at least 7 characters long, contains at least 1 number, 1 character";

                args.IsValid = false;
            }
            
            else
            {
                args.IsValid = true;
               
            }
        }

    }
}