<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegisterStudents.aspx.cs" Inherits="Student_Managment.Admin.RegisterStudents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Menu ID="Menu1" runat="server">
            <Items>
                <asp:MenuItem Text="View All" NavigateUrl="~/Admin/ViewAll.aspx"></asp:MenuItem>

                <asp:MenuItem Text="RegisterStudents" NavigateUrl="~/Admin/RegisterStudents.aspx"></asp:MenuItem>
                <asp:MenuItem NavigateUrl="~/Login.aspx" Text="Return to Login" Value="Return to Login"></asp:MenuItem>
            </Items>
        </asp:Menu>
        <div>
            <asp:Label ID="Fnb" runat="server" Text="FileNumber: "></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="True" DataTextField="FileNb"></asp:DropDownList>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:StudentsConnectionString %>" SelectCommand="SELECT [FileNb] FROM [Student]"></asp:SqlDataSource>
        </div>
        <div>
            <asp:Label ID="course" runat="server" Text="Course code: "></asp:Label>
            <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
        </div>
        <asp:Button ID="AddReg" runat="server" Text="Add Registeration" Enabled="false" OnClick="AddReg_Click" />
    </form>
</body>
</html>
