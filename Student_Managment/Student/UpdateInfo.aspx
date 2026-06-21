<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateInfo.aspx.cs" Inherits="Student_Managment.Student.UpdateInfo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Student/styles.css" rel="stylesheet" type="text/css" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="horizontal-container">

            <div style="width: 516px">
                <asp:Menu ID="Menu1" runat="server">
                    <Items>
                        <asp:MenuItem Text="Profile" Value="Profile" NavigateUrl="~/Student/Home.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Grades" Value="Grades" NavigateUrl="~/Student/Grades.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Courses" Value="Courses" NavigateUrl="~/Student/CourseRegistration.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="All Courses" Value="All Courses" NavigateUrl="~/Student/CourseCatalog.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Update Info" Value="Update Info" NavigateUrl="~/Student/UpdateInfo.aspx"></asp:MenuItem>
                        <asp:MenuItem NavigateUrl="~/Login.aspx" Text="Return to Login" Value="Return to Login"></asp:MenuItem>
                    </Items>
                </asp:Menu>
            </div>



            <div style="height: 393px; margin-left: 234px; width: 482px;">
                <asp:Label ID="Title" runat="server" Text="Student's Profile" CssClass="Label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         

               <br />
                <br />



                <br />
                <asp:Label ID="Fname0" runat="server" Text="First Name:" CssClass="Label"></asp:Label>

                <asp:TextBox ID="Fname1" runat="server" Text=" "></asp:TextBox>
                &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
                <asp:Label ID="Lname0" runat="server" Text="Last Name:" CssClass="Label"></asp:Label>
                <asp:TextBox ID="Lname1" runat="server" Text=" "></asp:TextBox>
                <br />
                <asp:Label ID="FileNb0" runat="server" Text="File Number: " CssClass="Label"></asp:Label>
                <asp:Label ID="FileNb1" runat="server" Text=" "></asp:Label>

                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
               <br />
                <asp:Label ID="Phone0" runat="server" Text="Phone:" CssClass="Label"></asp:Label>
                <asp:TextBox ID="Phone1" runat="server" Text=" "></asp:TextBox>

                <br />

                <asp:Label ID="DOB0" runat="server" Text="Date of Birth:" CssClass="Label"></asp:Label>
                <asp:TextBox ID="DOB1" runat="server" Text=" " TextMode="DateTime"></asp:TextBox>
                <br />
                <asp:Label ID="RegistrationDate0" runat="server" Text="Registration Date:" CssClass="Label"></asp:Label>
                <asp:Label ID="RegistrationDate1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="Major0" runat="server" Text="Major:" CssClass="Label"></asp:Label>
                <asp:Label ID="Major1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="Email0" runat="server" Text="Email:" CssClass="Label"></asp:Label>
                <asp:TextBox ID="Email1" runat="server" Text=" "></asp:TextBox>
                <br />
                <asp:Label ID="Pass0" runat="server" Text="Password:" CssClass="Label"></asp:Label>
                <asp:TextBox ID="Pass1" runat="server" Text=" "></asp:TextBox>
                <br />

                <asp:Label ID="NBcourses0" runat="server" Text="Number of Registered Courses:" CssClass="Label"></asp:Label>
                <asp:Label ID="NBcourses1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="NBPendingCourses0" runat="server" Text="Number of Pending Courses:" CssClass="Label"></asp:Label>
                <asp:Label ID="NBPendingCourses1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="Average0" runat="server" Text="Average:" CssClass="Label"></asp:Label>
                <asp:Label ID="Average1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:CustomValidator
                    ID="customValidator"
                    runat="server"
                    ErrorMessage="Try Again"
                    OnServerValidate="customValidator_ServerValidate"
                    Display="Static"
                    ForeColor="Red"
                    ValidationGroup="UpdateGroup" />
                <br />
                <asp:Button ID="Update" runat="server" Text="Update" OnClick="Update_Click" ValidationGroup="UpdateGroup" />
            </div>



            <asp:Label ID="did" runat="server" Text=" "></asp:Label>

            <p>
                &nbsp;
       <img id="MyImage" alt="" src="" style="height: 74px; width: 85px" runat="server" />
            </p>

        </div>
    </form>
    </form>
</body>
</html>
