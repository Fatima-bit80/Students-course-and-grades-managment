using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Student_Managment;

namespace Student_Managment.student
{
    public partial class Home : System.Web.UI.Page
    {

        int id;
        protected void Page_Load(object sender, EventArgs e)
        {
            string idString = Request.QueryString["id"];

            if ((string.IsNullOrEmpty(idString)|| !int.TryParse(idString, out id)) && Session["StudentId"]==null)
            {
                Response.Redirect("../Login.aspx?error=1");


            }
            Label1.Text = id.ToString();
            if (Session["StudentId"]==null || Session["StudentId"].ToString() !=id.ToString())
            Session["StudentId"] = id;

            id =(int) Session["StudentId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id,Menu1);

            Label1.Text = id.ToString();
            StudentC s = DBHelper.RetrieveStudentByID(id);
            fillLabels(s);

           
          





        }

        protected void fillLabels(StudentC s)
        {
            Fname1.Text = s.Fname.ToString();
            Lname1.Text = s.Lname.ToString();
            Email1.Text = s.Email.ToString();
            DOB1.Text = s.DateOfBirth.ToString();
            RegistrationDate1.Text = s.RegistrationDate.ToString();
            FileNb1.Text = s.FileNb.ToString();
            Major1.Text = DBHelper.RetrieveMajorFromId(s.MajorId);
            Phone1.Text = s.Phone.ToString();
            NBcourses1.Text = DBHelper.NBofRegisteredCoursesOFS(s.FileNb).ToString();
            NBPendingCourses1.Text = DBHelper.NBofPendingCoursesOFS(s.FileNb).ToString();
            Average1.Text = DBHelper.StudentsAverage(s.FileNb).ToString();

               MyImage.Src = "../"+s.Picture;
        }

      
    }
}