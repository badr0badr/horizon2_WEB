<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="resorse_data.aspx.cs" Inherits="HorizonScore.resorse_data" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <style type="text/css">
        .auto-style2 {
            font-size: large;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        window.addEventListener('beforeunload', () => {
            event.preventDefault();
            event.returnValue = "";
        })
    </script>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <div>
            <a rel="nofollow" target="_blank" href="http://www.facebook.com">
                <img src="datay/face.png" alt="Horizon Acadmy" title="Horizon Acadmy" /></a>
            <a rel="nofollow" target="_blank" href="http://www.youtube.com">
                <img src="datay/youtube.png" alt="Horizon Acadmy" title="Horizon Acadmy" /></a>
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <br />
        <asp:TextBox ID="TextBox2" runat="server" TextMode="Password"></asp:TextBox>
        <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Button" />

        <br />
        <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" TabPosition="Left" Theme="MetropolisBlue" ActiveTabIndex="1" Visible="false" Style="font-size: large">
            <TabPages>
                <dx:TabPage Name="T1" TabStyle-Font-Size="Larger" Text="SQL">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>
                            <asp:TextBox ID="TextBox1" runat="server" Height="300px" TextMode="MultiLine" Width="950px" Style="font-size: large"></asp:TextBox>
                            <br />
                            <br />
                            <asp:Button ID="Button1" runat="server" Text="Quary" Width="150px" OnClick="Button1_Click" CssClass="auto-style2" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="Button2" runat="server" Text="non quary" Width="174px" OnClick="Button2_Click" CssClass="auto-style2" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:TextBox ID="TextBox6" runat="server" Style="font-size: large"></asp:TextBox>
                            &nbsp;
                                    <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="profile" CssClass="auto-style2" />
                            <br />
                            <br />
                            <asp:Label ID="Label1" runat="server" Style="font-size: large" Text="Label"></asp:Label>
                            <br />
                            <br />
                            <asp:GridView ID="GridView1" runat="server" CssClass="auto-style2">
                            </asp:GridView>
                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Name="T2" TabStyle-Font-Size="Larger" Text="Upload">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>
                            <span class="auto-style2">File name :&nbsp; </span>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="auto-style2" OnTextChanged="TextBox3_TextChanged"></asp:TextBox>
                            <br />
                            <br />
                            <span class="auto-style2">File pass :&nbsp; </span>
                            <asp:TextBox ID="TextBox7" runat="server" style="font-size: large"></asp:TextBox>
                            <br />
                            <br />
                            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="asptoolbutton" Width="400px" Style="font-size: large" />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="Button8" runat="server" CssClass="asptoolbutton" OnClick="Button8_Click" Text="رفع الملف" Style="font-size: large" />
                            <br />
                            <br />
                            <asp:Label ID="Label3" runat="server" Style="font-size: large"></asp:Label>
                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Name="T3" TabStyle-Font-Size="Larger" Text="download">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>
                            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                            <asp:Button ID="Button4" runat="server" Text="Button" OnClick="Button4_Click" />
                            <asp:GridView ID="GridView5" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView5_RowCommand" Width="1148px">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="File">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("File") %>' CommandName="Download" Text='<%# Eval("File") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Size" HeaderText="Size" />
                                    <asp:BoundField DataField="Type" HeaderText="File type" />
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>

                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Name="T4" TabStyle-Font-Size="Larger" Text="delete">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>

                            <span class="auto-style2">delete file pass :  </span>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="auto-style2" OnTextChanged="TextBox4_TextChanged"></asp:TextBox>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="Button9" runat="server" CssClass="auto-style2" OnClick="Button9_Click" Text="Button" />

                            <br />
                            <br />
                            <asp:Label ID="Label2" runat="server" Style="font-size: large"></asp:Label>

                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Name="T5" TabStyle-Font-Size="Larger" Text="change Pass">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>
                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Name="T6" TabStyle-Font-Size="Larger" Text="SQL">
                    <TabStyle Font-Size="Larger"></TabStyle>
                    <ContentCollection>
                        <dx:ContentControl>
                        </dx:ContentControl>
                    </ContentCollection>
                </dx:TabPage>
            </TabPages>
        </dx:ASPxPageControl>
    </form>
</body>
</html>
