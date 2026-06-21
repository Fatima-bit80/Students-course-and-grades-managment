<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseRegistration.aspx.cs" Inherits="Student_Managment.Teacher.CourseRegistration" %>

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
        </div>



    </form>
</body>
</html>
