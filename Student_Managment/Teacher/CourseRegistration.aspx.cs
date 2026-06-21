using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment.Teacher
{
    public partial class CourseRegistration : System.Web.UI.Page
    {
        int id;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TeacherId"] == null)
            {
                Response.Redirect("../Login.aspx?error=1");

            }

            id = (int)Session["TeacherId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);

        }
    }
}