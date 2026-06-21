<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Database.aspx.cs" Inherits="Student_Managment.Database" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <%--    <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="SqlDataSource1"   
            DataTextField="TABLE_NAME"
    DataValueField="TABLE_NAME" AutoPostBack="true">
           
        </asp:DropDownList> 
          <asp:GridView ID="GridView1" runat="server" ></asp:GridView>
         --%>



        
        <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="True" DataSourceID="SqlDataSource1"         DataTextField="TABLE_NAME"
DataValueField="TABLE_NAME" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged" RepeatDirection="Horizontal">
        </asp:CheckBoxList>

        <asp:PlaceHolder ID="PlaceHolderGridViews" runat="server"></asp:PlaceHolder>



        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:StudentsConnectionString %>" SelectCommand="SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE (TABLE_TYPE = 'BASE TABLE')"></asp:SqlDataSource>
       
    </form>
</body>
</html>
