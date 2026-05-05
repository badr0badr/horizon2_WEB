<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="sitting.aspx.cs" Inherits="HorizonScore.sitting" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" />
    <title>Sitting</title>
    <style type="text/css">

    </style>
</head>
<body style="width: 1500px;">
        <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <div class="effect">
                <img id="logoimg" src="datay/ll.png" alt="Horizon" />
            </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <br /><br /><br />
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:Panel ID="UpdatePanel2" runat="server">
                    <div style="text-align: center;">
                        <input type="text" placeholder="Enter your ID" id="txtid" runat="server" class="asptooltext" style="text-transform: uppercase" />
                        <br />
                        <br />
                        <input type="password" placeholder="Enter your password" id="txtpass" runat="server" class="asptooltext" />
                        <br />
                        <br />
                        <asp:Button Text="Log in" ID="btnlogin" runat="server" OnClick="btnlogin_Click" CssClass="asptoolbutton" />
                        <br />
                        <br />
                        <asp:Label ID="lblerror" runat="server" Font-Size="X-Large"></asp:Label>
                    </div>
                </asp:Panel>
                <asp:Panel ID="UpdatePanel1" runat="server" Visible="False">
                    <table style="width: 100%;">
                        <tr style="text-align:center">
                            <td><asp:Button ID="Button1" runat="server" Text="Results" OnClick="Button1_Click" CssClass="asptoolbutton" />

                            </td>
                            <td><asp:Button ID="Button2" runat="server" Text="New Exam" OnClick="Button2_Click" CssClass="asptoolbutton" />
                                </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="upnew" runat="server" Visible="False">
                    <table style="width: 100%; font-size: large;">
                        <tr>
                            <th>Group ID</th>
                            <th>Exam type</th>
                            <th>Question number</th>
                            <th>Time in</th>
                            <th>Time out</th>
                            <th>Diffeculty</th>
                            <th>Exam</th>
                        </tr>
                        <tr style="text-align:center">
                            <td>
                                <asp:DropDownList ID="dpgid" runat="server" Font-Size="Large" OnSelectedIndexChanged="dpgid_SelectedIndexChanged" AutoPostBack="True" CssClass="asptooldropdown">
                                    <asp:ListItem>3he</asp:ListItem>
                                    <asp:ListItem>3ha</asp:ListItem>
                                    <asp:ListItem>2he</asp:ListItem>
                                    <asp:ListItem>2ha</asp:ListItem>
                                    <asp:ListItem>1he</asp:ListItem>
                                    <asp:ListItem>1ha</asp:ListItem>
                                    <asp:ListItem>3ge</asp:ListItem>
                                    <asp:ListItem>3ga</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:DropDownList ID="dpqtype" runat="server" Font-Size="Large" CssClass="asptooldropdown">
                                    <asp:ListItem>pure</asp:ListItem>
                                    <asp:ListItem>application</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:DropDownList ID="dpqnum" runat="server" Font-Size="Large" CssClass="asptooldropdown">
                                    <asp:ListItem>2</asp:ListItem>
                                    <asp:ListItem>4</asp:ListItem>
                                    <asp:ListItem>6</asp:ListItem>
                                    <asp:ListItem>8</asp:ListItem>
                                    <asp:ListItem>10</asp:ListItem>
                                    <asp:ListItem>12</asp:ListItem>
                                    <asp:ListItem>14</asp:ListItem>
                                    <asp:ListItem>16</asp:ListItem>
                                    <asp:ListItem>18</asp:ListItem>
                                    <asp:ListItem>20</asp:ListItem>
                                    <asp:ListItem>22</asp:ListItem>
                                    <asp:ListItem>24</asp:ListItem>
                                    <asp:ListItem>26</asp:ListItem>
                                    <asp:ListItem>28</asp:ListItem>
                                    <asp:ListItem>30</asp:ListItem>
                                    <asp:ListItem>32</asp:ListItem>
                                    <asp:ListItem>34</asp:ListItem>
                                    <asp:ListItem>36</asp:ListItem>
                                    <asp:ListItem>38</asp:ListItem>
                                    <asp:ListItem>40</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:TextBox ID="txttimein" runat="server" Font-Size="Large" TextMode="Time" Width="200px" CssClass="asptooltext"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="txttimeout" runat="server" Font-Size="Large" TextMode="Time" Width="200px" CssClass="asptooltext"></asp:TextBox></td>
                            <td>
                                <asp:DropDownList ID="dpdiff" runat="server" Font-Size="Large" CssClass="asptooldropdown">
                                    <asp:ListItem>1</asp:ListItem>
                                    <asp:ListItem>2</asp:ListItem>
                                    <asp:ListItem>3</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:DropDownList ID="dpexamtype" runat="server" Font-Size="Large" CssClass="asptooldropdown">
                                    <asp:ListItem>prudic</asp:ListItem>
                                    <asp:ListItem>class</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Button ID="btnsave" runat="server" Text="Save Changies" Width="180px" OnClick="btnsave_Click" CssClass="asptoolbutton" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Font-Size="Large" Text="the Results Should be Checked !!" Visible="False" Font-Bold="True" ForeColor="Red"></asp:Label></td>
                        </tr>
                    </table>
                    <br />
                    <br />
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Height="500px" Font-Size="Large" Width="1480px">
                            <Columns>
                                <asp:BoundField DataField="gid" HeaderText="Group ID">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="etype" HeaderText="Exam type">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="qu" HeaderText="Questions">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="tmi" HeaderText="Time enter">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="tmo" HeaderText="Time out">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="diff" HeaderText="Diffeculty">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="extype" HeaderText="Exam">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                            </Columns>
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            <PagerStyle ForeColor="#003399" HorizontalAlign="Left" BackColor="#99CCCC" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>
                    </asp:Panel>
                    <br />
                    <br />
                    <asp:Panel ID="Panel2" runat="server">
                        <asp:TextBox ID="txtreent" runat="server" MaxLength="5" AutoPostBack="True" OnTextChanged="txtreent_TextChanged" CssClass="asptooltext"></asp:TextBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnreent" runat="server" Text="enter exam" OnClick="btnreent_Click" CssClass="asptoolbutton" />
                        &nbsp;&nbsp;
                    <asp:Label ID="lbliderror" runat="server" Font-Size="Large" Font-Underline="False" ForeColor="Red" Text="ID error ,enter group Id or student ID" Visible="False" Font-Bold="True"></asp:Label>
                        <br />
                        <br />
                        <br />
                        <asp:TextBox ID="txtban" runat="server" MaxLength="5" AutoPostBack="True" OnTextChanged="txtban_TextChanged" CssClass="asptooltext"></asp:TextBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnban" runat="server" Text="Ban" Font-Size="Large" OnClick="btnban_Click" CssClass="asptoolbutton" />
                        &nbsp;&nbsp;
                    <asp:Label ID="lblidbanerror" runat="server" Font-Size="Large" Font-Underline="False" ForeColor="Red" Text="ID error ,enter student ID" Visible="False" Font-Bold="True"></asp:Label>
                    </asp:Panel>
                </asp:Panel>
                <asp:Panel ID="upresults" runat="server" Visible="False">
                    <table style="width: 100%; font-size: large;">
                        <tr>
                            <td>group</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DropDownList ID="dpdidrs" runat="server" Font-Size="Large" OnSelectedIndexChanged="dpdidrs_SelectedIndexChanged" AutoPostBack="True" CssClass="asptooldropdown" Width="108px">
                                    <asp:ListItem>3he</asp:ListItem>
                                    <asp:ListItem>3ha</asp:ListItem>
                                    <asp:ListItem>2he</asp:ListItem>
                                    <asp:ListItem>2ha</asp:ListItem>
                                    <asp:ListItem>1he</asp:ListItem>
                                    <asp:ListItem>1ha</asp:ListItem>
                                    <asp:ListItem>3ge</asp:ListItem>
                                    <asp:ListItem>3ga</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                    <asp:Panel ID="Panel3" runat="server">
                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Font-Size="Large" Visible="False">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="ID">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="res" HeaderText="Result">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="tm" HeaderText="Time">
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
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
                    </asp:Panel>
                    <div style="text-align: center">
                        <asp:Button ID="btnsaveex" runat="server" Text="Exit" OnClick="btnsaveex_Click" Visible="False" CssClass="asptoolbutton" />
                        <asp:Button ID="Button3" runat="server" OnClick="Button3_Click1" Text="Save" Visible="False" CssClass="asptoolbutton" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Cancel" Visible="False" CssClass="asptoolbutton" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Exit" Visible="False" CssClass="asptoolbutton" />
                    </div>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnlogin" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
