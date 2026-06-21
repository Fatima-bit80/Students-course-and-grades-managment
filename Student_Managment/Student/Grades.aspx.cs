using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment.Student
{
    public partial class GradesSummary : System.Web.UI.Page
    {

        int id;

        int nbCoursesPasseds1, nbCoursesPasseds2, nbCoursesFaileds1, nbCoursesFaileds2, totals1,totals2;
        double totalGradess1, totalGradess2, average1,average2;
        protected void Page_Load(object sender, EventArgs e)
        {
           

            if (Session["StudentId"]==null)
            {
                Response.Redirect("../Login.aspx?error=1");

            } 
            
            id = (int)Session["StudentId"];
            if (!IsPostBack)
                StaticFunctions.setUpMenuLinks(id, Menu1);


            if(!IsPostBack)

           { fillGrid(id, 1);
               
            }


        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int year = DropDownList1.SelectedIndex + 1;
            fillGrid(id, year);
           
        }


        public void fillGrid(int id,int year)
        {
            List<StudentCourseGrade> results = DBHelper.GetStudentCourseGrades(id,year);
            List<StudentCourseGrade> s1 = new List<StudentCourseGrade>();
            List<StudentCourseGrade> s2 = new List<StudentCourseGrade>();
            int e1 = 1, e2 = 1;

            foreach (StudentCourseGrade course in results)
            {
                if(course.Semester ==1)
                {
                    e1 = 0;
                    s1.Add(course);
                    totals1++;
                    totalGradess1 += course.Grade;

                    if (course.Grade >= 50)
                    {
                        nbCoursesPasseds1 += 1;
                    }
                    else
                    {
                        nbCoursesFaileds1 += 1;
                    }
                }
                else
                {
                    e2 = 0;
                    s2.Add(course);
                    totals2++;
                    totalGradess2 += course.Grade;

                    if (course.Grade >= 50)
                    {
                        nbCoursesPasseds2 += 1;
                    }
                    else
                    {
                        nbCoursesFaileds2 += 1;
                    }
                }
                    

            }
          
            average1 = totalGradess1 / totals1;
            average2 = totalGradess2 / totals2;
  if (e1 == 1)
                average1 = 0;
            if (e2 == 1)
                average2 = 0;
            GradesGridSem1.DataSource = s1;
            GradesGridSem1.DataBind();
            GradesGridSem2.DataSource = s2;
            GradesGridSem2.DataBind();



            sem1Av1.Text = average1.ToString();
            sem2Av1.Text = average2.ToString();
            sem1P1.Text = nbCoursesPasseds1.ToString();
            sem2P1.Text = nbCoursesPasseds2.ToString();

            sem1F1.Text = nbCoursesFaileds1.ToString();
            sem2F1.Text = nbCoursesFaileds2.ToString();


            TotalFailed1.Text = (nbCoursesFaileds1+nbCoursesFaileds2).ToString();
            TotalPassed1.Text = (nbCoursesPasseds1+nbCoursesPasseds2).ToString();
            yearAv1.Text = ((average1+average2)/2).ToString();


        }

    }
}