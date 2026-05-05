<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="uploadpage.aspx.cs" Inherits="HorizonScore.uploadpage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Upload Students</title>
    <link rel="stylesheet" href="styleprogram.css" />
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Guide ID" CssClass="asptoollbl" Visible="False"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server" CssClass="asptooltext" Height="32px" Visible="False"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="asptoolbutton" OnClick="Button1_Click" Visible="False" />
            <br />
            <br />
            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="asptoolbutton" Visible="true" Width="400px" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button8" runat="server" CssClass="asptoolbutton" OnClick="Button8_Click" Text="رفع الملف" Visible="true" />
            <br />
            <asp:Label ID="lblupload" runat="server" Font-Size="Larger" Text="برجاء اعادة تحديد الملف ورفعه" Visible="False"></asp:Label>
            <br />
            <asp:Label ID="lblid" runat="server" Visible="False"></asp:Label>
            <br />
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
            <asp:Button ID="Button9" runat="server" CssClass="asptoolbutton" OnClick="Button9_Click" Text="رجوع للصفحة الرئيسية" Width="222px" />
        </div>
    </form>
</body>
</html>
