<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentsGrades.aspx.cs" Inherits="Student_Managment.Teacher.StudentsGrades" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Student/styles.css" rel="stylesheet" type="text/css" />

    <style type="text/css">
        #form1 {
            width: 293px;
        }
    </style>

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
                <asp:DropDownList ID="CoursesList" runat="server" OnSelectedIndexChanged="CoursesList_SelectedIndexChanged" AutoPostBack="true">
                </asp:DropDownList>
            </div>


            <div>
                <asp:GridView ID="GradesGrid" runat="server" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="FileNb" HeaderText="File Number" />
                        <asp:BoundField DataField="RegistrationDate" HeaderText="Registration Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="GradeDate" HeaderText="Grade Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="Grade" HeaderText="Grade" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />

                    </Columns>

                </asp:GridView>
            </div>
        </div>



    </form>
</body>
</html>
