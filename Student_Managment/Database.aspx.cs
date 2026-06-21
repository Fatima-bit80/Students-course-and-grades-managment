using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Managment
{
    public partial class Database : System.Web.UI.Page
    {

        private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\MIDs\Documents\Students.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
           /* if (DropDownList1.SelectedItem != null)
            {
                string table = DropDownList1.SelectedItem.Text;


                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select * from " + table;
                    cmd.ExecuteNonQuery();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    cmd.Dispose();
                    conn.Close();

                }
            }*/
        }

        protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            PlaceHolderGridViews.Controls.Clear();

            foreach (ListItem item in CheckBoxList1.Items)
            {
                if (item.Selected)
                {

                    string table = item.Value;


                    using (SqlConnection conn = GetConnection())
                    {
                        conn.Open();
                        SqlCommand cmd = conn.CreateCommand();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "select * from " + table;
                        cmd.ExecuteNonQuery();

                        DataTable dt = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(dt);
                        GridView gv = new GridView();
                        gv.ID = "GridView_" + item.Value.Replace(" ", "_"); // Unique ID
                        gv.AutoGenerateColumns = true;

                        gv.DataSource = dt;
                        gv.DataBind();
                   
                        Label lbl = new Label();
                        lbl.Text = $"Data from table: {item.Value}";
                        lbl.Font.Bold = true;

                        PlaceHolderGridViews.Controls.Add(lbl);
                        PlaceHolderGridViews.Controls.Add(new LiteralControl("<br/>"));
                        PlaceHolderGridViews.Controls.Add(gv);
                        PlaceHolderGridViews.Controls.Add(new LiteralControl("<br/><br/>"));
                        cmd.Dispose();
                        conn.Close();
                    }
                  
                }
        }

    }
}

}