using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Student_Managment
{
    public static class StaticFunctions
    {
        public static void setUpMenuLinks(int id,Menu m)
        {
            foreach (MenuItem item in m.Items)
            {
                item.NavigateUrl += "?id=" + id;
            }
        }


        public static bool ContainsNumberAndLetter(string input)//takes a string and checks that it has atleast 1 character and 1 number
        {
            bool hasDigit = false;
            bool hasLetter = false;

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                    hasDigit = true;
                else if (char.IsLetter(c))
                    hasLetter = true;

                if (hasDigit && hasLetter)
                    return true;
            }

            return false;
        }
    }
}