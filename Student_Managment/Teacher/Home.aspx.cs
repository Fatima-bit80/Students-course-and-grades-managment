using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment.Teacher
{
    public partial class Home : System.Web.UI.Page
    {

        int id;
        protected void Page_Load(object sender, EventArgs e)
        {
            string idString = Request.QueryString["id"];

            if ((string.IsNullOrEmpty(idString) || !int.TryParse(idString, out id)) && Session["TeacherId"] == null)
            {
                Response.Redirect("../Login.aspx?error=1");


            }
            if (Session["TeacherId"] == null || Session["TeacherId"] != id.ToString())
                Session["TeacherId"] = id;

            id = (int)Session["TeacherId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);
            TeacherC t = DBHelper.RetrieveteacherById(id);
            fillLabels(t);








        }

        protected void fillLabels(TeacherC t)
        {
            Fname1.Text = t.Fname.ToString();
            Lname1.Text = t.Lname.ToString();
            Email1.Text = t.Email.ToString();
            DOB1.Text = t.DateOfBirth.ToString();
            RegistrationDate1.Text = t.RegistrationDate.ToString();
            Major1.Text = DBHelper.RetrieveMajorFromId(t.MajorId);
            Phone1.Text = t.Phone.ToString();
            NbC1.Text = DBHelper.getNbOfCoursesTaught(t.ID).ToString();

            MyImage.Src = "../" + t.Picture;
        }


    }
}