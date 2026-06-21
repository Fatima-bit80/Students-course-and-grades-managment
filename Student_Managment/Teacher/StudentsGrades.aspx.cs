using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment.Teacher
{
    public partial class StudentsGrades : System.Web.UI.Page
    {
        int id;

        List<StudentCourseGrade> grades = new List<StudentCourseGrade>();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["TeacherId"] == null)
            {
                Response.Redirect("../Login.aspx?error=1");

            }

            id = (int)Session["TeacherId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);

            CoursesList.DataSource = DBHelper.getCoursesTaught(id);
            CoursesList.DataBind();
        }

        protected void CoursesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            grades = DBHelper.getStudCourseOfTeacher(id, CoursesList.SelectedValue);
            GradesGrid.DataSource = grades;
            GradesGrid.DataBind();
        }
    }
}