<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Student_Managment.Teacher.Home" %>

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
                        <asp:MenuItem Text="Profile" Value="Profile" NavigateUrl="~/Teacher/Home.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Grading" Value="Grades" NavigateUrl="~/Teacher/StudentsGrades.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Courses" Value="Courses" NavigateUrl="~/Teacher/CourseRegistration.aspx"></asp:MenuItem>
                        <asp:MenuItem Text="Update Info" Value="Update Info" NavigateUrl="~/Teacher/UpdateInfo.aspx"></asp:MenuItem>
                        <asp:MenuItem NavigateUrl="~/Login.aspx" Text="Return to Login" Value="Return to Login"></asp:MenuItem>
                    </Items>
                </asp:Menu>
            </div>



            <div style="height: 271px; margin-left: 234px; width: 482px;">
                <asp:Label ID="Title" runat="server" Text="Teacher's Profile" CssClass="Label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         

               <br />
                <br />



                <br />
                <asp:Label ID="Fname0" runat="server" Text="First Name:" CssClass="Label"></asp:Label>

                <asp:Label ID="Fname1" runat="server" Text=" "></asp:Label>
                &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
                <asp:Label ID="Lname0" runat="server" Text="Last Name:" CssClass="Label"></asp:Label>
                <asp:Label ID="Lname1" runat="server" Text=" "></asp:Label>


                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
               <br />
                <asp:Label ID="Phone0" runat="server" Text="Phone:" CssClass="Label"></asp:Label>
                <asp:Label ID="Phone1" runat="server" Text=" "></asp:Label>

                <br />

                <asp:Label ID="DOB0" runat="server" Text="Date of Birth:" CssClass="Label"></asp:Label>
                <asp:Label ID="DOB1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="RegistrationDate0" runat="server" Text="Registration Date:" CssClass="Label"></asp:Label>
                <asp:Label ID="RegistrationDate1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="Major0" runat="server" Text="Major:" CssClass="Label"></asp:Label>
                <asp:Label ID="Major1" runat="server" Text=" "></asp:Label>
                <br />
                <asp:Label ID="Email0" runat="server" Text="Email:" CssClass="Label"></asp:Label>
                <asp:Label ID="Email1" runat="server" Text=" "></asp:Label>
                <br />

                <asp:Label ID="NbC0" runat="server" Text="Number of courses taught:" CssClass="Label"></asp:Label>
                <asp:Label ID="NbC1" runat="server" Text=" "></asp:Label>
                <br />


            </div>

            <p>
                &nbsp;
       <img id="MyImage" alt="" src="" style="height: 74px; width: 85px" runat="server" />
            </p>
        </div>
    </form>
</body>
</html>
