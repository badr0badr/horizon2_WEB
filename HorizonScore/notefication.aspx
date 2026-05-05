<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="notefication.aspx.cs" Inherits="HorizonScore.notefication" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Auto Correct</title>
    <style type="text/css">
        .asptoolbutton {
            font-size: large;
        }
        .auto-style1 {
            font-size: large;
        }
        .auto-style2 {
            width: 569px;
        }
        .auto-style3 {
            width: 260px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <asp:Label ID="Label10" runat="server" Text="Type" Style="font-size: large" CssClass="auto-style2"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="DropDownList2" runat="server" Style="font-size: large" CssClass="auto-style2">
                                <asp:ListItem>AL</asp:ListItem>
                                <asp:ListItem>CL</asp:ListItem>
                                <asp:ListItem>ST</asp:ListItem>
                                <asp:ListItem>DI</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="Number Of All Questions" Style="font-size: large" CssClass="auto-style2"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:TextBox ID="TextBox8" runat="server" TextMode="Number" Width="100px" Style="font-size: large" CssClass="auto-style2" Height="32px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownList1" runat="server" Style="font-size: large" CssClass="auto-style2">
                                <asp:ListItem>e</asp:ListItem>
                                <asp:ListItem>a</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownList4" runat="server" Style="font-size: large" CssClass="auto-style2">
                                <asp:ListItem>3h</asp:ListItem>
                                <asp:ListItem>2h</asp:ListItem>
                                <asp:ListItem>1h</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label12" runat="server" Text="type" CssClass="auto-style1"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="auto-style1">
                                <asp:ListItem>AL</asp:ListItem>
                                <asp:ListItem>CL</asp:ListItem>
                                <asp:ListItem>DI</asp:ListItem>
                                <asp:ListItem>ST</asp:ListItem>
                                <asp:ListItem>SO</asp:ListItem>
                                <asp:ListItem>GEO</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="Lesson" CssClass="auto-style1"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                                                <asp:TextBox ID="TextBox2" runat="server" CssClass="auto-style1" Width="100px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label14" runat="server" Text="Number Of Questions" CssClass="auto-style1"></asp:Label>
                            &nbsp;&nbsp;&nbsp;
                                                <asp:TextBox ID="TextBox3" runat="server" TextMode="Number" CssClass="auto-style1" Width="100px"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="Button1" runat="server" Text="add" CssClass="asptoolbutton" Width="90px" OnClick="Button1_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" OnRowCommand="GridView2_RowCommand" Width="100%" Style="margin-right: 0px; font-size: large; font-family: 'Times New Roman', Times, serif;">
                                <Columns>
                                    <asp:BoundField DataField="num" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="txt1" HeaderText="Type" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="txt2" HeaderText="Lesson" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="txt3" HeaderText="N.Q" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="del" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Button ID="btndel" runat="server" CommandName="del" CommandArgument='<%# Eval("num") %>' CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#003399" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="Label15" runat="server" Text="Remain Questions" CssClass="auto-style1"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:TextBox ID="TextBox1" runat="server" Enabled="false" CssClass="auto-style1" Width="100px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="Button2" runat="server" Text="create" CssClass="asptoolbutton" Enabled="False" OnClick="Button2_Click" />
                            </td>
                        </tr>
                    </tr>
                </table>
                <br />
                <br />
                <br />
                <table style="width: 100%;">
                    <tr>
                        <td colspan="2"> Ans : <asp:TextBox ID="TextBox6" runat="server" Width="600px"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                         <td class="auto-style3">
                             ID : <asp:TextBox ID="TextBox4" runat="server" Width="100px"></asp:TextBox>
                         </td>
                        <td>
                            ST_Ans : <asp:TextBox ID="TextBox5" runat="server" Width="600px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Button" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" OnRowCommand="GridView2_RowCommand" Width="100%" Style="margin-right: 0px; font-size: large; font-family: 'Times New Roman', Times, serif;">
                                <Columns>
                                    <asp:BoundField DataField="num" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="res" HeaderText="res" ItemStyle-HorizontalAlign="Center">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="del" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Button ID="btndel" runat="server" CommandName="del" CommandArgument='<%# Eval("num") %>' CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                                <RowStyle BackColor="White" ForeColor="#003399" />
                                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                                <SortedDescendingHeaderStyle BackColor="#002876" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style3">
                            &nbsp;</td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
