<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="profileedit.aspx.cs" Inherits="HorizonScore.profileedit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Profile</title>
    <link rel="stylesheet" href="styleprogram.css" />
    <style type="text/css">
        .auto-style1 {
            margin-top: 0px;
        }

        .auto-style2 {
            margin-left: 40px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:Panel ID="Panel1" runat="server">
                        <table style="width: 100%;">
                            <tr>
                                <td colspan="2">
                                    <div class="effect">
                                        <img id="logoimg" src="datay/ll.png" alt="Horizon" />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                    <h3>ID :
                                        <asp:Label ID="Label1" runat="server" Font-Size="Large"></asp:Label></h3>
                                    <br />
                                </td>
                                <td>
                                    <h3>Type :
                                        <asp:Label ID="Label2" runat="server" Font-Size="Large"></asp:Label></h3>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <h3>Name :
                                        <asp:Label ID="Label3" runat="server" Font-Size="Large"></asp:Label></h3>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style2">
                                    <asp:Button ID="Button5" runat="server" Text="رفع الملفات" CssClass="asptoolbutton" OnClick="Button5_Click" />
                                    <br />
                                    <asp:FileUpload ID="FileUpload1" runat="server" CssClass="asptoolbutton" Visible="False" Width="400px" />
                                    <asp:Button ID="Button8" runat="server" CssClass="asptoolbutton" OnClick="Button8_Click" Text="رفع الملف" Visible="False" />
                                    <asp:Label ID="lblid" runat="server" Visible="False"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblupload" runat="server" Font-Size="Larger" Text="برجاء اعادة تحديد الملف ورفعه" Visible="False"></asp:Label>
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <asp:Button ID="Button7" runat="server" CssClass="asptoolbutton" Text="عرض الملفات" OnClick="Button7_Click" />
                                </td>
                                <td>
                                    <div style="text-align: left">
                                        <asp:Button ID="Button3" runat="server" Text="تسجيل دخول" CssClass="asptoolbutton" OnClick="Button3_Click" Visible="False" />
                                    </div>
                                    <br />
                                    <br />
                                    <div style="text-align: right">
                                        <asp:Button ID="Button4" runat="server" Text="تسجيل خروج" CssClass="asptoolbutton" OnClick="Button4_Click" Visible="False" />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <h3>
                                        <asp:Label ID="Label4" runat="server" Text="Password :"></asp:Label>&nbsp;&nbsp;
                                    <asp:TextBox ID="TextBox1" runat="server" Font-Size="Large" CssClass="asptooltext" Enabled="False">********</asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="Button1" runat="server" Text="Edit" CssClass="asptoolbutton" OnClick="Button1_Click" />
                                    </h3>
                                </td>
                            </tr>
                            <tr runat="server" id="tdtxt" visible="false">
                                <td colspan="2">
                                    <h3>
                                        <asp:Label ID="Label5" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:TextBox ID="TextBox2" runat="server" CssClass="asptooltext" Font-Size="Large" AutoPostBack="True" OnTextChanged="TextBox2_TextChanged"></asp:TextBox></h3>
                                </td>
                            </tr>
                            <tr runat="server" id="tdbtn" visible="false">
                                <td colspan="2">
                                    <h3>
                                        <asp:Button ID="Button2" runat="server" Text="Edit" CssClass="asptoolbutton" OnClick="Button2_Click" />
                                    </h3>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <br />
                                    <asp:GridView ID="GridView5" runat="server" AutoGenerateColumns="False" CellPadding="4" OnRowCommand="GridView5_RowCommand" Width="1148px" ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="File">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Download" Text='<%# Eval("File") %>' CommandArgument='<%# Eval("File") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Size" HeaderText="Size" />
                                            <asp:BoundField DataField="Type" HeaderText="File type" />
                                        </Columns>
                                        <EditRowStyle BackColor="#2461BF" />
                                        <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="Panel2" runat="server">
                        <table style="width: 100%;">
                            <tr style="vertical-align: top">
                                <td id="tb1" runat="server">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridView1_RowCommand" ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:BoundField DataField="Task1" HeaderText="Task 1" />
                                            <asp:ButtonField ButtonType="Button" CommandName="done1" Text="تم الانجاز" />
                                            <asp:BoundField DataField="date" HeaderText="اليوم" />
                                        </Columns>
                                        <EditRowStyle BackColor="#2461BF" />
                                        <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </td>
                                <td></td>
                                <td id="tb2" runat="server">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridView2_RowCommand" ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:BoundField DataField="Task1" HeaderText="Task 2" />
                                            <asp:ButtonField ButtonType="Button" CommandName="done1" Text="تم الانجاز" />
                                            <asp:BoundField DataField="date" HeaderText="اليوم" />
                                        </Columns>
                                        <EditRowStyle BackColor="#2461BF" />
                                        <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </td>
                                <td></td>
                                <td id="tb3" runat="server">
                                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridView3_RowCommand" ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:BoundField DataField="Task1" HeaderText="Task 3" />
                                            <asp:ButtonField ButtonType="Button" CommandName="done1" Text="تم الانجاز" />
                                            <asp:BoundField DataField="date" HeaderText="اليوم" />
                                        </Columns>
                                        <EditRowStyle BackColor="#2461BF" />
                                        <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </td>
                                <td></td>
                                <td id="tb4" runat="server">
                                    <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridView4_RowCommand" ForeColor="#333333" GridLines="None">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:BoundField DataField="Task1" HeaderText="Task 4" />
                                            <asp:ButtonField ButtonType="Button" CommandName="done1" Text="تم الانجاز" />
                                            <asp:BoundField DataField="date" HeaderText="اليوم" />
                                        </Columns>
                                        <EditRowStyle BackColor="#2461BF" />
                                        <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="GridView5" />
                    <asp:PostBackTrigger ControlID="Button8" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
