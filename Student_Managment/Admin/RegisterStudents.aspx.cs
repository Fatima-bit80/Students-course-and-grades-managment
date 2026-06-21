using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services.Description;

namespace Student_Managment.Admin
{
    public partial class RegisterStudents : System.Web.UI.Page
    {
        CheckBoxList cb;
        int fileNb;

        List<ListItem> selectedItems = new List<ListItem>();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {

            PlaceHolder1.Controls.Clear();

            fileNb = int.Parse(DropDownList1.SelectedValue);
            AddReg.Enabled = true;





            int major = DBHelper.findMajorOfstudent(fileNb);

            List<string> courses = DBHelper.findCoursesInMajor(major, fileNb);

             cb = new CheckBoxList();
            cb.ID = "courses";

            cb.SelectedIndexChanged += new EventHandler(checkedB);

            cb.DataSource = courses;
            cb.DataBind();

            PlaceHolder1.Controls.Add(cb);

          





        }

        protected void AddReg_Click(object sender, EventArgs e)
        {
            List<string> codes = new List<string>();
            DateTime dt = DateTime.Now;
            foreach (ListItem item in selectedItems)
            {
              
                    string code = item.Value;
                    DBHelper.insertIntoStudentCourse(fileNb, code, dt, 1);



                
              
            }
        }
            
            
            protected void checkedB(object sender, EventArgs e){
            selectedItems = null;
            CheckBoxList cbl = sender as CheckBoxList;

            foreach(ListItem i in cbl.Items)
            {
                selectedItems.Add(i);

            }

        }


    

    }
    }
