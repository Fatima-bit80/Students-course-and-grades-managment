<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseCatalog.aspx.cs" Inherits="Student_Managment.Student.CourseCatalog" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="horizontal-container">
            <div>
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




        </div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="code" DataSourceID="SqlDataSource1">
            <Columns>
                <asp:BoundField DataField="code" HeaderText="code" ReadOnly="True" SortExpression="code" />
                <asp:BoundField DataField="Programyear" HeaderText="Programyear" SortExpression="Programyear" />
                <asp:BoundField DataField="semester" HeaderText="semester" SortExpression="semester" />
                <asp:BoundField DataField="majorId" HeaderText="majorId" SortExpression="majorId" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:StudentsConnectionString %>" SelectCommand="SELECT * FROM [Course]"></asp:SqlDataSource>
    </form>
</body>
</html>
