using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment.Student
{
    public partial class CourseRegistration : System.Web.UI.Page
    {

        int id;
        protected void Page_Load(object sender, EventArgs e)
        {


            if (Session["StudentId"] == null)
            {
                Response.Redirect("../Login.aspx?error=1");

            }

            id = (int)Session["StudentId"];

            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);
            Label1.Text = id.ToString();


            List<Courses> results = DBHelper.GetStudentCourses(id);


            CoursesGrid.DataSource = results;
            CoursesGrid.DataBind();
      



        }
    
    }
}