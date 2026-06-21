<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Grades.aspx.cs" Inherits="Student_Managment.Student.GradesSummary" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Student/styles.css" rel="stylesheet" type="text/css" />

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


            <div>
                <asp:DropDownList ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="True">
                    <asp:ListItem>First Year</asp:ListItem>
                    <asp:ListItem>Second Year</asp:ListItem>
                    <asp:ListItem>Third Year</asp:ListItem>
                </asp:DropDownList>

                <div class="horizontal-container">
                    <div>
                        <asp:Label ID="sem1" runat="server" Text="Semester1"></asp:Label>

                        <asp:GridView ID="GradesGridSem1" runat="server" AutoGenerateColumns="false">
                            <Columns>
                                <asp:BoundField DataField="CourseCode" HeaderText="Course Code" />
                                <asp:BoundField DataField="RegistrationDate" HeaderText="Registration Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="GradeDate" HeaderText="Grade Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="Grade" HeaderText="Grade" />
                                <asp:BoundField DataField="Semester" HeaderText="Semester" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="Year" HeaderText="Year" />

                            </Columns>

                        </asp:GridView>

                        <asp:Label ID="sem1Av0" runat="server" Text="Semester One Average: "></asp:Label>
                        <asp:Label ID="sem1Av1" runat="server" Text=" "></asp:Label>
                        <br />

                        <asp:Label ID="sem1P0" runat="server" Text="Number of Courses passed for semester 1: "></asp:Label>
                        <asp:Label ID="sem1P1" runat="server" Text=" "></asp:Label>


                        <br />
                        <asp:Label ID="sem1F0" runat="server" Text="Number of Courses failed for semester 1: "></asp:Label>
                        <asp:Label ID="sem1F1" runat="server" Text=" "></asp:Label>
                    </div>
                    <br />
                    <br />
                    <div>
                        <asp:Label ID="sem2" runat="server" Text="Semester2"></asp:Label>
                        <asp:GridView ID="GradesGridSem2" runat="server" AutoGenerateColumns="false">
                            <Columns>
                                <asp:BoundField DataField="CourseCode" HeaderText="Course Code" />
                                <asp:BoundField DataField="RegistrationDate" HeaderText="Registration Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="GradeDate" HeaderText="Grade Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="Grade" HeaderText="Grade" />
                                <asp:BoundField DataField="Semester" HeaderText="Semester" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="Year" HeaderText="Year" />

                            </Columns>
                        </asp:GridView>


                        <asp:Label ID="sem2Av0" runat="server" Text="Semester Two Average: "></asp:Label>
                        <asp:Label ID="sem2Av1" runat="server" Text=" "></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="sem2P0" runat="server" Text="Number of Courses passed for semester 2: "></asp:Label>
                        <asp:Label ID="sem2P1" runat="server" Text=" "></asp:Label>

                        <br />
                        <asp:Label ID="sem2F0" runat="server" Text="Number of Courses failed for semester 2: "></asp:Label>
                        <asp:Label ID="sem2F1" runat="server" Text=" "></asp:Label>
                    </div>
                </div>
                <br />

            </div>
        </div>
        <div>
            <asp:Label ID="yearAv0" runat="server" Text="Year's Average: "></asp:Label>
            <asp:Label ID="yearAv1" runat="server" Text=" "></asp:Label>
            <br />
            <asp:Label ID="TotalPassed0" runat="server" Text="Number of Courses Passed: "></asp:Label>
            <asp:Label ID="TotalPassed1" runat="server" Text=" "></asp:Label>
            <br />
            <asp:Label ID="TotalFailed" runat="server" Text="Number of Courses failed: "></asp:Label>
            <asp:Label ID="TotalFailed1" runat="server" Text=" "></asp:Label>
        </div>
    </form>
</body>
</html>
