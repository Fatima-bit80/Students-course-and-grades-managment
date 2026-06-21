using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Student_Managment;

namespace Student_Managment
{
    public partial class Login : System.Web.UI.Page
    {
        string type = "student";
       

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;//for validator



            string type = RadioButtonList3.SelectedItem?.Text;
            Label1.Text = "You are logging in as a " + type;
            EMAIL_LABEL.Text = type + "'s email:";
            PASSWORD_LABEL.Text = type + "'s password:";




        }



        protected void customValidator_ServerValidate(object source, ServerValidateEventArgs args)

        {
            string type = RadioButtonList3.SelectedItem?.Text;
            int exists = -1;

            string pattern = @"^[a-zA-Z]+\.[a-zA-Z]+@" + type.ToLower() + ".edu$";
            if (string.IsNullOrWhiteSpace(EMAIL_TEXTBOX.Text) || string.IsNullOrWhiteSpace(PASSWORD_TEXTBOX.Text))
            {
                customValidator.ErrorMessage = "You must enter an Email and a Password!";
                args.IsValid = false;
            }
            else if (!Regex.IsMatch(EMAIL_TEXTBOX.Text, pattern))
            {
                customValidator.ErrorMessage = "Invalid email format\nyou must enter: firstname.lastname@" + type.ToLower() + ".edu";
                args.IsValid = false;
            }
            else if (PASSWORD_TEXTBOX.Text.Length < 7 || !StaticFunctions.ContainsNumberAndLetter(PASSWORD_TEXTBOX.Text))
            {
                customValidator.ErrorMessage = "Password must be at least 7 characters long, contains at least 1 number, 1 character";

                args.IsValid = false;
            }
            else if((exists = DBHelper.UserExists(type,EMAIL_TEXTBOX.Text,PASSWORD_TEXTBOX.Text))<0)
            {
                customValidator.ErrorMessage = "Password and Email don't match";
                args.IsValid = false;
            }
            else
            {
                int id = DBHelper.RetrieveUserIDFromEmailAndPass(type, EMAIL_TEXTBOX.Text, PASSWORD_TEXTBOX.Text);
                args.IsValid = true;
                        Response.Redirect(type+"/Home.aspx?id="+ id);

            }
        }

     
    }

    }

