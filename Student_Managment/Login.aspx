<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Student_Managment.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="style/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        &nbsp;&nbsp;&nbsp;
        <asp:RadioButtonList ID="RadioButtonList3" runat="server" AutoPostBack="True" Width="216px" RepeatDirection="Horizontal">
            <asp:ListItem>Admin</asp:ListItem>
            <asp:ListItem Selected="True">Student</asp:ListItem>
            <asp:ListItem>Teacher</asp:ListItem>
        </asp:RadioButtonList>
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        <div>


            <asp:CustomValidator
                ID="customValidator"
                runat="server"
                ErrorMessage="Try Again"
                OnServerValidate="customValidator_ServerValidate"
                Display="Static"
                ForeColor="Red" />
            <br />
            <div>
                <asp:Label ID="EMAIL_LABEL" runat="server" Text="Label"></asp:Label>
                <asp:TextBox ID="EMAIL_TEXTBOX" runat="server" TextMode="Email"></asp:TextBox>
            </div>
            <div style="font-weight: 700">
                <asp:Label ID="PASSWORD_LABEL" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="PASSWORD_TEXTBOX" runat="server" TextMode="Password"></asp:TextBox>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Login " CausesValidation="true" />
            <br />
            <br />

        </div>
    </form>
</body>
</html>
