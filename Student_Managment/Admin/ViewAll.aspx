<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewAll.aspx.cs" Inherits="Student_Managment.Admin.ViewAll" %>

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




        <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="True" DataSourceID="SqlDataSource1" DataTextField="TABLE_NAME"
            DataValueField="TABLE_NAME" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged" RepeatDirection="Horizontal">
        </asp:CheckBoxList>

        <asp:PlaceHolder ID="PlaceHolderGridViews" runat="server"></asp:PlaceHolder>



        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:StudentsConnectionString %>" SelectCommand="SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE (TABLE_TYPE = 'BASE TABLE')"></asp:SqlDataSource>

    </form>
</body>
</html>
