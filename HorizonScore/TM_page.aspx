<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TM_page.aspx.cs" Inherits="HorizonScore.TM_page" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" />
    <style type="text/css">
        .auto-style2 {
            font-family: 'Times New Roman';
            text-align: center;
            vertical-align: central;
            font-size: larger;
        }

        .auto-style3 {
            height: 98px;
        }

        .auto-style6 {
            height: 124px;
        }

        .auto-style7 {
            height: 113px;
        }

        .auto-style8 {
            height: 124px;
            width: 146px;
        }

        .auto-style9 {
            height: 113px;
            width: 146px;
        }

        .auto-style10 {
            height: 98px;
            width: 290px;
        }

        .auto-style11 {
            height: 235px;
        }

        .auto-style12 {
            height: 103px;
        }

        .auto-style13 {
            width: 225px;
        }

        .auto-style14 {
            height: 71px;
        }

        .auto-style15 {
            height: 52px;
        }

        .auto-style17 {
        }

        .auto-style18 {
            width: 268435424px;
        }

        .auto-style19 {
            height: 52px;
            width: 907px;
        }

        .auto-style24 {
            width: 907px;
        }

        .auto-style28 {
            width: 260px;
        }

        .auto-style29 {
            width: 260px;
            height: 235px;
        }

        .auto-style31 {
            width: 268435424px;
            height: 235px;
        }

        .auto-style32 {
            width: 14px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e:preventDefault()} );
    </script>
    <form id="form1" runat="server" class="asptool" style="background-color: #DFEFFF">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="effect">
            <img id="logoimg" src="datay/ll.png" alt="Horizon" />
            <asp:Label ID="Label64" runat="server" ForeColor="#DFEFFF" Text="لا حول ولا قوه الا بالله"></asp:Label>
        </div>
        <asp:UpdatePanel ID="Updall" runat="server">
            <ContentTemplate>
                <div>
                    <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblgrd" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltpe" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblexm" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblmonth" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltit" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="Label22" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="student" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="deptt" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="creditt" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="daily" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="requiered" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="month" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="dateee" runat="server" Text="N" Visible="False"></asp:Label>
                </div>
                <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" OnActiveTabChanged="ASPxPageControl1_ActiveTabChanged" TabPosition="Left" Theme="Office2010Blue" Width="100%" AutoPostBack="True" ActiveTabIndex="0" Style="font-size: large; font-family: 'Times New Roman', Times, serif" CssClass="asptool" Font-Bold="True">
                    <TabPages>
                        <dx:TabPage Name="T11" Text="">
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <table style="width: 100%; background-color: #D9ECFF; text-align: center; height: 57px;" class="asptool">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label53" runat="server" Text="AGENDA" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                        </tr>
                                    </table>
                                    <table style="width: 100%; background-color: #D9ECFF; text-align: center" class="asptool">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label54" runat="server" Text="Technical works" CssClass="asptoollbl" Font-Bold="True" Font-Size="Large"></asp:Label></td>

                                        </tr>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:GridView ID="GridView20" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptoollbl" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="ID" HeaderText="Group  ID" />
                                                            <asp:BoundField DataField="name" HeaderText="Start" />
                                                            <asp:BoundField DataField="date" HeaderText="End" />
                                                            <asp:BoundField DataField="Gnote" HeaderText="Case" />
                                                        </Columns>
                                                        <EditRowStyle BackColor="#2461BF" />
                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" />
                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label55" runat="server" Text="Office works" CssClass="asptoollbl" Font-Bold="True" Font-Size="Large"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:GridView ID="GridView21" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptoollbl" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="ID" HeaderText="H. W. evaluation" />
                                                            <asp:BoundField DataField="name" HeaderText="Class evaluation" />
                                                            <asp:BoundField DataField="hwre" HeaderText="H. W. revision" />
                                                            <asp:BoundField DataField="clrev" HeaderText="Class revision" />
                                                        </Columns>
                                                        <EditRowStyle BackColor="#2461BF" />
                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" />
                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T1" TabStyle-Font-Size="Large" Text="Profile">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <asp:Label ID="Label4" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="Old Password :" CssClass="auto-style2"></asp:Label>
                                    &nbsp;&nbsp;
                                           <asp:TextBox ID="TextBox6" runat="server" CssClass="auto-style3" Font-Size="Large"></asp:TextBox>
                                    <br />
                                    <br />
                                    <asp:Label ID="Label8" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="New PassWord :" CssClass="auto-style2"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                           <asp:TextBox ID="TextBox7" runat="server" AutoPostBack="True" CssClass="auto-style3" Font-Size="Large"></asp:TextBox>
                                    <br />
                                    <br />
                                    <asp:Button ID="Button10" runat="server" CssClass="asptoolbutton" OnClick="Button10_Click1" Text="Edit" />
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                           <asp:Label ID="Label9" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" CssClass="auto-style2"></asp:Label>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T2" TabStyle-Font-Size="Large" Text="student inspection">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td colspan="2">
                                                <asp:Label ID="Label1" runat="server" Text="Month : " CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:DropDownList ID="monthb" runat="server" CssClass="auto-style1">
                                                     <asp:ListItem>1</asp:ListItem>
                                                     <asp:ListItem>2</asp:ListItem>
                                                     <asp:ListItem>3</asp:ListItem>
                                                     <asp:ListItem>4</asp:ListItem>
                                                     <asp:ListItem>5</asp:ListItem>
                                                     <asp:ListItem>6</asp:ListItem>
                                                     <asp:ListItem>7</asp:ListItem>
                                                     <asp:ListItem>8</asp:ListItem>
                                                     <asp:ListItem>9</asp:ListItem>
                                                     <asp:ListItem>10</asp:ListItem>
                                                     <asp:ListItem>11</asp:ListItem>
                                                     <asp:ListItem>12</asp:ListItem>
                                                 </asp:DropDownList>
                                                <asp:Button ID="Button9" runat="server" CssClass="asptoolbutton" Text="Wst_Data" OnClick="Button9_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 80%">
                                                <asp:GridView ID="gvstudentinspection" runat="server" Width="100%" Height="100%" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Style="font-size: large; font-family: 'Times New Roman', Times, serif;">
                                                    <Columns>
                                                        <asp:BoundField DataField="ID" HeaderText="ID" />
                                                        <asp:BoundField DataField="Name" HeaderText="Name" />
                                                        <asp:BoundField DataField="C1 sum" HeaderText="C1 sum" />
                                                        <asp:BoundField DataField="C2 sum" HeaderText="C2 sum" />
                                                        <asp:BoundField DataField="C3 sum" HeaderText="C3 sum" />
                                                        <asp:BoundField DataField="C4 sum" HeaderText="C4 sum" />
                                                        <asp:BoundField DataField="C5 sum" HeaderText="C5 sum" />
                                                        <asp:BoundField DataField="C6 sum" HeaderText="C6 sum" />
                                                        <asp:BoundField DataField="C7 sum" HeaderText="C7 sum" />
                                                        <asp:BoundField DataField="C8 sum" HeaderText="C8 sum" />
                                                        <asp:BoundField DataField="C9 sum" HeaderText="C9 sum" />
                                                        <asp:BoundField DataField="C10 sum" HeaderText="C10 sum" />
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
                                            <td style="width: 20%">
                                                <asp:ListBox ID="lsstudentinspection" runat="server" Width="100%" Height="100%" AutoPostBack="True" OnSelectedIndexChanged="lsstudentinspection_SelectedIndexChanged" Style="font-size: large; font-family: 'Times New Roman', Times, serif;"></asp:ListBox><br />
                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T3" TabStyle-Font-Size="Large" Text="Total View">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="Month : " CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:DropDownList ID="tvddmonth" runat="server" CssClass="auto-style1">
                                                     <asp:ListItem>jan</asp:ListItem>
                                                     <asp:ListItem>feb</asp:ListItem>
                                                     <asp:ListItem>march</asp:ListItem>
                                                     <asp:ListItem>apr</asp:ListItem>
                                                     <asp:ListItem>may</asp:ListItem>
                                                     <asp:ListItem>jun</asp:ListItem>
                                                     <asp:ListItem>jul</asp:ListItem>
                                                     <asp:ListItem>aug</asp:ListItem>
                                                     <asp:ListItem>sep</asp:ListItem>
                                                     <asp:ListItem>oct</asp:ListItem>
                                                     <asp:ListItem>nov</asp:ListItem>
                                                     <asp:ListItem>dec</asp:ListItem>
                                                 </asp:DropDownList>
                                                <asp:ListBox ID="listmid" runat="server" Visible="false" Height="16px" Width="16px"></asp:ListBox>
                                                <asp:ListBox ID="lgid" runat="server" Visible="false" Height="16px" Width="16px"></asp:ListBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" Text="Class number : " CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:DropDownList ID="tvddclassnum" runat="server" OnSelectedIndexChanged="tvddclassnum_SelectedIndexChanged" AutoPostBack="True" CssClass="auto-style1">
                                                     <asp:ListItem>1</asp:ListItem>
                                                     <asp:ListItem>2</asp:ListItem>
                                                     <asp:ListItem>3</asp:ListItem>
                                                     <asp:ListItem>4</asp:ListItem>
                                                     <asp:ListItem>5</asp:ListItem>
                                                     <asp:ListItem>6</asp:ListItem>
                                                     <asp:ListItem>7</asp:ListItem>
                                                     <asp:ListItem>8</asp:ListItem>
                                                     <asp:ListItem>9</asp:ListItem>
                                                     <asp:ListItem>10</asp:ListItem>
                                                 </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:GridView ID="tvgvav" runat="server" Width="100%" Height="100%" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Style="font-size: large; font-family: 'Times New Roman', Times, serif;">
                                                    <Columns>
                                                        <asp:BoundField DataField="Group ID" HeaderText="Group ID" />
                                                        <asp:BoundField DataField="Avg HW" HeaderText="Avg HW" />
                                                        <asp:BoundField DataField="Less than Avg HW" HeaderText="Less than Avg HW" />
                                                        <asp:BoundField DataField="Avg Class" HeaderText="Avg Class" />
                                                        <asp:BoundField DataField="Less than Avg Class" HeaderText="Less than Avg Class" />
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
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T4" TabStyle-Font-Size="Large" Text="remarks">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="Month : " CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:DropDownList ID="rmddmonth" runat="server" CssClass="auto-style1">
                                                     <asp:ListItem>jan</asp:ListItem>
                                                     <asp:ListItem>feb</asp:ListItem>
                                                     <asp:ListItem>march</asp:ListItem>
                                                     <asp:ListItem>apr</asp:ListItem>
                                                     <asp:ListItem>may</asp:ListItem>
                                                     <asp:ListItem>jun</asp:ListItem>
                                                     <asp:ListItem>jul</asp:ListItem>
                                                     <asp:ListItem>aug</asp:ListItem>
                                                     <asp:ListItem>sep</asp:ListItem>
                                                     <asp:ListItem>oct</asp:ListItem>
                                                     <asp:ListItem>nov</asp:ListItem>
                                                     <asp:ListItem>dec</asp:ListItem>
                                                 </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" Text="Class number : " CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:DropDownList ID="rmddclassnum" runat="server" OnSelectedIndexChanged="tvddclassnum_SelectedIndexChanged" AutoPostBack="True" CssClass="auto-style1">
                                                     <asp:ListItem>1</asp:ListItem>
                                                     <asp:ListItem>2</asp:ListItem>
                                                     <asp:ListItem>3</asp:ListItem>
                                                     <asp:ListItem>4</asp:ListItem>
                                                     <asp:ListItem>5</asp:ListItem>
                                                     <asp:ListItem>6</asp:ListItem>
                                                     <asp:ListItem>7</asp:ListItem>
                                                     <asp:ListItem>8</asp:ListItem>
                                                     <asp:ListItem>9</asp:ListItem>
                                                     <asp:ListItem>10</asp:ListItem>
                                                 </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 80%">
                                                <asp:GridView ID="rmgvav" runat="server" Width="100%" Height="100%" AutoGenerateColumns="False" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Style="font-size: large; font-family: 'Times New Roman', Times, serif;">
                                                    <Columns>
                                                        <asp:BoundField DataField="ID" HeaderText="ID" />
                                                        <asp:BoundField DataField="Name" HeaderText="Name" />
                                                        <asp:BoundField DataField="Guide Note HW" HeaderText="Guide Note HW" />
                                                        <asp:BoundField DataField="Admin Note HW" HeaderText="Admin Note HW" />
                                                        <asp:BoundField DataField="HW Result" HeaderText="HW Result" />
                                                        <asp:BoundField DataField="Guide Note Class" HeaderText="Guide Note Class" />
                                                        <asp:BoundField DataField="Admin Note Class" HeaderText="Admin Note Class" />
                                                        <asp:BoundField DataField="Class Result" HeaderText="Class Result" />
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
                                            <td style="width: 20%">
                                                <asp:ListBox ID="rmlsgid" runat="server" OnSelectedIndexChanged="rmlsgid_SelectedIndexChanged" AutoPostBack="True" CssClass="auto-style2" Style="font-size: large; font-family: 'Times New Roman', Times, serif;"></asp:ListBox>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T5" TabStyle-Font-Size="Large" Text="Exam setting">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table style="width: 101%; background-color: #E1F0FF; text-align: center; margin-left: 0px;" class="asptoolbutton">
                                        <tr>
                                            <td class="auto-style10">
                                                <asp:CheckBox ID="CheckBox1" runat="server" Text="General setting" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" />
                                            </td>
                                            <td class="auto-style3"></td>
                                            <td class="auto-style3"></td>
                                            <td class="auto-style3">
                                                <asp:CheckBox ID="CheckBox2" runat="server" Text="Make exam" AutoPostBack="True" OnCheckedChanged="CheckBox2_CheckedChanged" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td></td>
                                            <td></td>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </table>
                                    <div>
                                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="4" OnRowCommand="GridView1_RowCommand" Width="100%" Style="margin-right: 0px; font-size: large; font-family: 'Times New Roman', Times, serif;" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="gd" ItemStyle-HorizontalAlign="Center" HeaderText="Grade">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ext" HeaderText="Exam type" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="dep" HeaderText="Department" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="mn" HeaderText="Month" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="tix" HeaderText="Time exam" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="nr" HeaderText="Nr.of Questions" ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="es" HeaderText="Essay " ItemStyle-HorizontalAlign="Center">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <table style="width: 100%; background-color: #E1F0FF; text-align: center; height: 610px; margin-left: 0px; margin-right: 21px;" class="asptoolbutton" runat="server" id="tbdet" visible="false">
                                        <tr class="auto-style2">
                                            <td class="auto-style6">
                                                <asp:Label ID="Label7" runat="server" Text="Group" Style="font-size: large" CssClass="auto-style2"></asp:Label>
                                                <asp:DropDownList ID="DropDownList1" runat="server" Style="font-size: large" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" CssClass="auto-style2">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style6">
                                                <asp:Label ID="Label10" runat="server" Text="Type : " Style="font-size: large" CssClass="auto-style2"></asp:Label>
                                                <asp:DropDownList ID="DropDownList2" runat="server" Style="font-size: large" CssClass="auto-style2" AutoPostBack="True" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                                                    <asp:ListItem>AL</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style6">
                                                <asp:Label ID="Label11" runat="server" Text="Number Of All Questions:" Style="font-size: large" CssClass="auto-style2"></asp:Label>
                                                <asp:TextBox ID="TextBox8" runat="server" TextMode="Number" Width="100px" Style="font-size: large" CssClass="auto-style1"></asp:TextBox>
                                            </td>
                                            <td class="auto-style8">
                                                <asp:Label ID="Label16" runat="server" Text="Month : " Style="font-size: large" CssClass="auto-style2"></asp:Label>
                                                <asp:DropDownList ID="DropDownList4" runat="server" Style="font-size: large" AutoPostBack="True" CssClass="auto-style2" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged">
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td class="auto-style7">
                                                <asp:Label ID="Label12" runat="server" Text="type" CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:DropDownList ID="DropDownList3" runat="server" CssClass="auto-style1" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
                                                    <asp:ListItem>AL</asp:ListItem>
                                                    <asp:ListItem>GEO</asp:ListItem>
                                                    <asp:ListItem>CL</asp:ListItem>
                                                    <asp:ListItem>TRG</asp:ListItem>
                                                    <asp:ListItem>APP</asp:ListItem>
                                                    <asp:ListItem>DI</asp:ListItem>
                                                    <asp:ListItem>ST</asp:ListItem>
                                                    <asp:ListItem>SO</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style7">
                                                <asp:Label ID="Label13" runat="server" Text="Lesson" CssClass="auto-style1"></asp:Label>

                                                <asp:TextBox ID="TextBox2" runat="server" CssClass="auto-style1" Width="100px"></asp:TextBox>
                                            </td>
                                            <td class="auto-style7">
                                                <asp:Label ID="Label14" runat="server" Text="Number Of Questions" CssClass="auto-style1"></asp:Label>

                                                <asp:TextBox ID="TextBox3" runat="server" TextMode="Number" CssClass="auto-style1" Width="100px"></asp:TextBox>
                                            </td>
                                            <td class="auto-style9">
                                                <asp:Button ID="Button4" runat="server" Text="add" CssClass="asptoolbutton" Width="74px" OnClick="Button4_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style11">
                                                <asp:Calendar ID="Calendar2" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Visible="False" Width="220px">
                                                    <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                    <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                    <OtherMonthDayStyle ForeColor="#999999" />
                                                    <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                    <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                    <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                    <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                    <WeekendDayStyle BackColor="#CCCCFF" />
                                                </asp:Calendar>
                                            </td>
                                            <td class="auto-style11">
                                                <asp:DropDownList ID="DropDownList5" runat="server" CssClass="auto-style1">
                                                    <asp:ListItem>AL</asp:ListItem>
                                                    <asp:ListItem>GEO</asp:ListItem>
                                                    <asp:ListItem>CL</asp:ListItem>
                                                    <asp:ListItem>TRG</asp:ListItem>
                                                    <asp:ListItem>APP</asp:ListItem>
                                                    <asp:ListItem>DI</asp:ListItem>
                                                    <asp:ListItem>ST</asp:ListItem>
                                                    <asp:ListItem>SO</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style11">
                                                <asp:Button ID="Button1" runat="server" CssClass="asptoolbutton" OnClick="Button1_Click" Text="add" Width="90px" />
                                            </td>
                                            <td class="auto-style11">
                                                <asp:CheckBox ID="CheckBox6" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox6_CheckedChanged" Text="Time edite" />
                                            </td>
                                        </tr>
                                        <tr>

                                            <td runat="server" colspan="4">
                                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView1_RowCommand" Style="margin-right: 0px; font-size: large; font-family: 'Times New Roman', Times, serif;" Width="100%">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:BoundField DataField="num">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt1" HeaderText="Type">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt2" HeaderText="Lesson">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt3" HeaderText="N.Q">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="del">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btndel" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="del" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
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
                                            </td>

                                        </tr>
                                        <tr>

                                            <td id="Td1" runat="server" colspan="4">
                                                <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView1_RowCommand" Style="margin-right: 0px; font-size: large; font-family: 'Times New Roman', Times, serif;" Width="100%">
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:BoundField DataField="num">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt1" HeaderText="Type">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt2" HeaderText="Lesson">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="txt3" HeaderText="N.Q">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="del">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btndl" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="dl" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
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
                                            </td>

                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:Label ID="Label15" runat="server" Text="Remain Questions" CssClass="auto-style1"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:TextBox ID="TextBox1" runat="server" Enabled="false" CssClass="auto-style1" Width="100px" Visible="false"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="CheckBox3" runat="server" Text="Essay questions" />
                                            </td>
                                            <td>
                                                <asp:Button ID="Button2" runat="server" Text="save" CssClass="asptoolbutton" Enabled="False" OnClick="Button2_Click" Visible="false" Width="80px" />
                                            </td>
                                        </tr>
                                    </table>
                                    <table style="width: 100%; background-color: #E1F0FF; text-align: center; height: 610px; margin-left: 0px; margin-right: 21px;" class="asptoolbutton" runat="server" id="Tbltime" visible="false">
                                        <tr>
                                            <td>

                                                <asp:CheckBox ID="CheckBox5" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox5_CheckedChanged" Text="Periodic exam" />

                                            </td>
                                            <td>

                                                <asp:CheckBox ID="CheckBox4" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox4_CheckedChanged" Text="Monthly exam" />

                                            </td>
                                            <td>

                                                <asp:DropDownList ID="DropDownList6" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList6_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>

                                                <asp:Calendar ID="Calendar3" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Visible="False" Width="220px">
                                                    <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                    <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                    <OtherMonthDayStyle ForeColor="#999999" />
                                                    <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                    <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                    <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                    <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                    <WeekendDayStyle BackColor="#CCCCFF" />
                                                </asp:Calendar>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="TextBox9" runat="server" Visible="False" TextMode="Time"></asp:TextBox>

                                            </td>
                                            <td>

                                                <asp:Button ID="Button11" runat="server" CssClass="asptoolbutton" Text="Save" Visible="False" OnClick="Button11_Click" />

                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T6" TabStyle-Font-Size="Large" Text="Edit groups">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl1" runat="server" CssClass="asptoollbl">
                                    <table style="width: 100%; text-align: center; background-color: #E1F0FF; height: 176px;" class="asptoollbl">
                                        <tr>
                                            <td style="text-align: center" class="auto-style12">

                                                <asp:CheckBox ID="CheckBox7" runat="server" AutoPostBack="True" Text="Scope" OnCheckedChanged="CheckBox7_CheckedChanged" />

                                            </td>
                                            <td class="auto-style12">

                                                <asp:CheckBox ID="CheckBox8" runat="server" AutoPostBack="True" Text="Classes" OnCheckedChanged="CheckBox8_CheckedChanged" />

                                            </td>
                                            <td class="auto-style12">
                                                <asp:CheckBox ID="CheckBox9" runat="server" AutoPostBack="True" Text="Recovery" OnCheckedChanged="CheckBox9_CheckedChanged" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>Guide ID : 
                                          
                                                <asp:DropDownList ID="DropDownList8" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="DropDownList8_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>

                                            <td>date :
                                       
                                            <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Width="220px">
                                                <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                <OtherMonthDayStyle ForeColor="#999999" />
                                                <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                <WeekendDayStyle BackColor="#CCCCFF" />
                                            </asp:Calendar>
                                            </td>
                                            <td>
                                                <asp:Button ID="Button3" runat="server" Text="show" OnClick="Button3_Click" CssClass="asptoolbutton" /></td>
                                        </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView4" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="name" HeaderText="ID" />
                                                <asp:BoundField DataField="year" HeaderText="Previous session" />
                                                <asp:BoundField DataField="class" HeaderText="Mothly Avg" />
                                                <asp:BoundField DataField="type" HeaderText="Total Avg" />
                                                <asp:BoundField DataField="asd" HeaderText="Class Avg" />
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <table style="width: 100%; background-color: #E1F0FF; text-align :center"  class="asptoollbl" runat="server" id="gdscp" visible="false">

                                        <tr>
                                            <td class="auto-style13">Taskes 1: </td>
                                            <td>
                                                <asp:TextBox ID="txttask1" TextMode="MultiLine" runat="server" Height="150px" Width="100%" Font-Bold="False" Font-Size="Large"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox19" runat="server" TextMode="Number"></asp:TextBox>
                                            <asp:Button ID="Button21" runat="server" CssClass="asptoolbutton" Text="ADD" OnClick="Button21_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style13">Taskes 2: </td>
                                            <td>
                                                <asp:TextBox ID="txttask2" TextMode="MultiLine" runat="server" Height="150px" Width="100%" Font-Size="Large"></asp:TextBox></td>
                                                                                 <td>
                                            <asp:TextBox ID="TextBox20" runat="server" TextMode="Number"></asp:TextBox>
                                            <asp:Button ID="Button7" runat="server" CssClass="asptoolbutton" Text="ADD" />
                                            </td>

                                             </tr>
                                        <tr>
                                            <td class="auto-style13">Taskes 3: </td>
                                            <td>
                                                <asp:TextBox ID="txttask3" TextMode="MultiLine" runat="server" Height="150px" Width="100%" Font-Size="Large"></asp:TextBox></td>
                                                                                 <td>
                                            <asp:TextBox ID="TextBox21" runat="server" TextMode="Number"></asp:TextBox>
                                            <asp:Button ID="Button8" runat="server" CssClass="asptoolbutton" Text="ADD" />
                                            </td>

                                             </tr>
                                        <tr>
                                            <td class="auto-style13">Taskes 4: </td>
                                            <td>
                                                <asp:TextBox ID="txttask4" TextMode="MultiLine" runat="server" Height="150px" Width="100%" Font-Size="Large"></asp:TextBox></td>
                                                                                 <td>
                                            <asp:TextBox ID="TextBox22" runat="server" TextMode="Number"></asp:TextBox>
                                            <asp:Button ID="Button22" runat="server" CssClass="asptoolbutton" Text="ADD" />
                                            </td>

                                             </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T7" Text="Adminstration" TabStyle-Font-Size="Large">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T5" TabStyle-Font-Size="Large" Text="Profile" Visible="false">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T9" TabStyle-Font-Size="Large" Text="Reports edit">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl>
                                    <table style="width: 100%; text-align: center; background-color: #DDEEFF; height: 157px;" class="asptoollbl">
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList9" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList9_SelectedIndexChanged">
                                                    <asp:ListItem>Select exam type</asp:ListItem>
                                                    <asp:ListItem>Monthly exam</asp:ListItem>
                                                    <asp:ListItem>Periodic exam</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList10" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList10_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList11" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList11_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList12" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList12_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:Button ID="Button19" runat="server" CssClass="asptoolbutton" Text="Edit" Visible="False" OnClick="Button19_Click" />
                                                <asp:Button ID="Button20" runat="server" CssClass="asptoolbutton" OnClick="Button20_Click" Text="Honor list" />
                                                <asp:CheckBox ID="CheckBox25" runat="server" Text="Classification" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList13" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList13_SelectedIndexChanged" Visible="False">
                                                    <asp:ListItem>Select Type</asp:ListItem>
                                                    <asp:ListItem>Selecct all</asp:ListItem>
                                                    <asp:ListItem>لغات</asp:ListItem>
                                                    <asp:ListItem>عربي</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList14" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList9_SelectedIndexChanged" Visible="False">
                                                    <asp:ListItem>Select number of months</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td></td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="Button14" runat="server" CssClass="asptoolbutton" OnClick="Button14_Click" Text="Export to excel   " Visible="False" Width="248px" />
                                            </td>
                                            <td>
                                                <asp:Label ID="Label56" runat="server" Text="Label" Visible="False"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Button ID="Button13" runat="server" CssClass="asptoolbutton" Text="Show" Width="83px" Visible="False" OnClick="Button13_Click" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="CheckBox13" runat="server" Text="Rank" Visible="False"/>
                                            </td>
                                        </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView6" runat="server" AutoGenerateColumns="False">
                                               <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="ID" HeaderText="ID">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Name" HeaderText="Name">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="grade" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="level" HeaderText="Level">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="class" HeaderText="Class">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="type" HeaderText="Type">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="parent_phone" HeaderText="Parent_phone">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="date" HeaderText="Date">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rate" HeaderText="Rate">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="mony" HeaderText="Mony">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="fees" HeaderText="Fees">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="hwsum" HeaderText="Hwsum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="clsum" HeaderText="Clsum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="exam" HeaderText="Exam">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Horizon Score" HeaderText="Horizon Score">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Total sum" HeaderText="Total sum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Notes" HeaderText="Notes">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <div>
                                        <asp:GridView ID="GridView18" runat="server" AutoGenerateColumns="False">
                                               <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="ID" HeaderText="ID">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Name" HeaderText="Name">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="grade" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="level" HeaderText="Level">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="class" HeaderText="Class">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="type" HeaderText="Type">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="parent_phone" HeaderText="Parent_phone">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="date" HeaderText="Date">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rate" HeaderText="Rate">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="mony" HeaderText="Mony">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="fees" HeaderText="Fees">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="hwsum" HeaderText="Hwsum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="clsum" HeaderText="Clsum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="exam" HeaderText="Exam">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Horizon Score" HeaderText="Horizon Score">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Total sum" HeaderText="Total sum">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Notes" HeaderText="Notes">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>                                                
                                                 <asp:BoundField DataField="d" HeaderText="Horizon factor">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="aa" HeaderText="HW advice">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="bb" HeaderText="Cl advice">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="cc" HeaderText="Ex advice">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="dd" HeaderText="general advice">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div
                                                                        <div>
                                    <asp:GridView ID="GridView19" runat="server" AutoGenerateColumns="False">
                                               <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="ID" HeaderText="ID">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Name" HeaderText="Name">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="grade" HeaderText="Horizon factor">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>                                          
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>

                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T12" TabStyle-Font-Size="Large" Text="Periodic score">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table class="auto-style2" style="width: 98%; background-color: #E6F2FF; height: 168px;">
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList29" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="DropDownList29_SelectedIndexChanged">
                                                    <asp:ListItem>Select period</asp:ListItem>
                                                    <asp:ListItem>First period</asp:ListItem>
                                                    <asp:ListItem>Second period</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>&nbsp;</td>
                                            <td class="auto-style32">&nbsp;</td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList30" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList30_SelectedIndexChanged">
                                                    <asp:ListItem>Select  months</asp:ListItem>
                                                    <asp:ListItem>One month</asp:ListItem>
                                                    <asp:ListItem>Two months</asp:ListItem>
                                                    <asp:ListItem>Three months</asp:ListItem>
                                                    <asp:ListItem>Four months</asp:ListItem>
                                                    <asp:ListItem>Five months</asp:ListItem>
                                                    <asp:ListItem>Six months</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList31" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList31_SelectedIndexChanged">
                                                    <asp:ListItem>Select first month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb</asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList32" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList32_SelectedIndexChanged">
                                                    <asp:ListItem>Second month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb</asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style32">
                                                <asp:DropDownList ID="DropDownList33" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList33_SelectedIndexChanged">
                                                    <asp:ListItem>Third month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb</asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList34" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList34_SelectedIndexChanged">
                                                    <asp:ListItem>Fourth month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb</asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList35" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList35_SelectedIndexChanged">
                                                    <asp:ListItem>Save table</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb</asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td class="auto-style32"></td>
                                            <td>
                                                <asp:Button ID="Button15" runat="server" CssClass="asptoolbutton" OnClick="Button15_Click" Text="Create" Visible="False" />
                                                <asp:Label ID="Label63" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>

                        <dx:TabPage Name="T8" TabStyle-Font-Size="Large" Text="Import/Export">
                            <TabStyle Font-Size="Large">
                            </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl>
                                    <table style="width: 100%; text-align: center; background-color: #E6F2FF; height: 163px; margin-left: 0px; margin-right: 0px;" class="asptoollbl">
                                        <tr>
                                            <td style="width: 33.3%; text-align: center; background-color: #E6F2FF; height: 163px; margin-left: 0px; margin-right: 0px;" class="asptoollbl">
                                                <asp:DropDownList ID="DropDownList40" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="DropDownList40_SelectedIndexChanged">
                                                    <asp:ListItem>Select type</asp:ListItem>
                                                    <asp:ListItem>Import</asp:ListItem>
                                                    <asp:ListItem>Export</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td colspan="2" style="width: 33.3%; text-align: center; background-color: #E6F2FF; height: 163px; margin-left: 0px; margin-right: 0px;" class="asptoollbl">
                                                <asp:DropDownList ID="DropDownList41" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList41_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>
                                            </td>
                                            <td style="width: 33.3%; text-align: center; background-color: #E6F2FF; height: 163px; margin-left: 0px; margin-right: 0px;" class="asptoollbl">

                                                <asp:DropDownList ID="DropDownList42" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList42_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>

                                            </td>
                                        </tr>

                                        <tr class="auto-style6" >
                                            <td class="auto-style28">

                                                <asp:CheckBox ID="CheckBox14" runat="server" Text="New" AutoPostBack="True" OnCheckedChanged="CheckBox14_CheckedChanged" Visible="False" />

                                                <asp:TextBox ID="TextBox17" runat="server" CssClass="auto-style2" Height="39px" TextMode="MultiLine" Visible="False" Width="270px"></asp:TextBox>

                                                <asp:TextBox ID="TextBox18" runat="server" CssClass="auto-style2" Height="39px" TextMode="MultiLine" Visible="False" Width="270px"></asp:TextBox>

                                            </td>
                                            <td class="auto-style13" colspan="2">
                                                <asp:Calendar ID="Calendar4" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Visible="False" Width="220px">
                                                    <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                    <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                    <OtherMonthDayStyle ForeColor="#999999" />
                                                    <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                    <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                    <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                    <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                    <WeekendDayStyle BackColor="#CCCCFF" />
                                                </asp:Calendar>
                                            </td>
                                            <td class="auto-style18">
                                                <asp:Button ID="Button18" runat="server" CssClass="asptoolbutton" OnClick="Button18_Click" Text="Add" Visible="False" />
                                            </td>
                                        </tr>

                                        <tr class="auto-style6" id="trnewtp" runat="server" visible="false">
                                            <td class="auto-style28">

                                                <asp:CheckBox ID="CheckBox11" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox11_CheckedChanged" Text="Export" />

                                            </td>
                                            <td class="auto-style13" colspan="2">

                                                &nbsp;</td>
                                            <td class="auto-style18">
                                                <asp:CheckBox ID="CheckBox15" runat="server" />
                                                <asp:CheckBox ID="CheckBox16" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox16_CheckedChanged" Text="Credit" />

                                                <asp:CheckBox ID="CheckBox17" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox17_CheckedChanged" Text="Debt" />

                                            </td>
                                        </tr>
                                        <tr class="auto-style6" id="tr1" runat="server" visible="false">
                                            <td class="auto-style28">
                                                &nbsp;</td>
                                            <td class="auto-style13" colspan="2"></td>
                                            <td class="auto-style18">



                                                <asp:DropDownList ID="DropDownList15" runat="server" CssClass="asptooldropdown" Visible="False">
                                                    <asp:ListItem>Select month</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                </asp:DropDownList>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style28">
                                                <asp:TextBox ID="TextBox10" runat="server" CssClass="auto-style2" Height="39px" Visible="False" Width="270px" TextMode="MultiLine"></asp:TextBox>
                                            </td>
                                            <td colspan="2">
                                                <br />
                                                <asp:Label ID="Label58" runat="server" Text="Value :" Visible="False"></asp:Label>
                                                <asp:TextBox ID="TextBox11" runat="server" TextMode="Number" Visible="False" CssClass="asptooltext" Height="26px" Width="53px"></asp:TextBox>
                                                <br />
                                                <asp:Label ID="Label57" runat="server" Text="Financiar" Visible="False"></asp:Label>
                                                <asp:TextBox ID="TextBox12" runat="server" Visible="False"></asp:TextBox>
                                                <br />
                                            </td>
                                            <td class="auto-style18">
                                                <asp:Button ID="Button12" runat="server" CssClass="asptoolbutton" OnClick="Button12_Click" Text="Export" Visible="False" />
                                                <asp:Label ID="Label23" runat="server" ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="text-align:center ; vertical-align:bottom"  >
                                            <td class="auto-style29">
                                                <asp:TextBox ID="TextBox4" runat="server" Height="77px" TextMode="MultiLine" Visible="False" Width="270px" CssClass="auto-style2"></asp:TextBox>
                                            </td>
                                            <td colspan="2" class="auto-style11">
                                                <asp:TextBox ID="TextBox5" runat="server" TextMode="Number" Visible="False" CssClass="asptooltext" Font-Bold="True" Font-Size="Large" ForeColor="#3366CC"></asp:TextBox>
                                            </td>
                                            <td class="auto-style31">
                                                <asp:CheckBox ID="CheckBox12" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox12_CheckedChanged" Text="Show" Visible="False" />
                                                <asp:Label ID="Label17" runat="server" ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style14" colspan="4">
                                                <asp:Label ID="Label59" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#003366"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr >
                                            <td colspan="2" class="auto-style19" style="text-align:center">
                                                <asp:Label ID="Label60" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Overline="False" Font-Size="X-Large" Text="الوارد" Visible="False"></asp:Label>
                                            </td>
                                            <td colspan="2" class="auto-style15">
                                                <asp:Label ID="Label61" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Overline="False" Font-Size="X-Large" Text="الصادر" Visible="False"></asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td class="auto-style24" colspan="2" ; style="width:50% ">
                                                
                                                <asp:GridView ID="GridView24" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="asptooldropdown" Width="401px" >
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <Columns>
                                                        <asp:BoundField DataField="s" HeaderText="الأســم">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="dt" HeaderText="الاساسى">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="vl" HeaderText="التقييم الشهرى">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:BoundField>
                                                         <asp:BoundField DataField="vll" HeaderText="الراتب المقترح">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:BoundField>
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
                                                
                                             </td>
                                             <td class="auto-style17" colspan="2">
                                                 <asp:GridView ID="GridView25" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="asptooldropdown" Width="341px">
                                                     <AlternatingRowStyle BackColor="White" />
                                                     <Columns>
                                                         <asp:BoundField DataField="ss" HeaderText="مسلسل">
                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                         </asp:BoundField>
                                                         <asp:BoundField DataField="dtt" HeaderText="تاريخ الصرف">
                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                         </asp:BoundField>
                                                         <asp:BoundField DataField="vll" HeaderText="القيمه">
                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                         </asp:BoundField>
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
                                             </td>
                                        </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView5" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="rule" HeaderText="ID">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="value" HeaderText="Previous session">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ID" HeaderText="Mothly Avg">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="date" HeaderText="Total Avg">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Name="T13" TabStyle-Font-Size="Large" Text="Over view">
                             <TabStyle Font-Size="Large">
                                 </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl4" runat="server">
                                    <table style ="width:100%;text-align:center;vertical-align:central; background-color: #E6F2FF; height: 60px;" class="asptoollbl">
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="TextBox15" runat="server" CssClass="asptoollbl" TextMode="Password"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="Button16" runat="server" CssClass="asptoolbutton" OnClick="Button16_Click" Text="Go" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList24" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Height="30px" OnSelectedIndexChanged="DropDownList24_SelectedIndexChanged" Width="150px" Visible="False">
                                                    <asp:ListItem>Categories</asp:ListItem>
                                                    <asp:ListItem>Numbers</asp:ListItem>
                                                    <asp:ListItem>Income</asp:ListItem>
                                                    <asp:ListItem>Groups share</asp:ListItem>
                                                    <asp:ListItem>Guides share</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList36" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Height="30px" OnSelectedIndexChanged="DropDownList36_SelectedIndexChanged" Width="150px" Visible="False">
                                                    <asp:ListItem>Select month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>
                                                    <asp:ListItem>feb </asp:ListItem>
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun </asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct </asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView12" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Language">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="General">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                        <asp:GridView ID="GridView13" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Language">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="General">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>                                       
                                        <asp:GridView ID="GridView14" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Class">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Guidance">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Evaluation">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                        <asp:GridView ID="GridView15" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Employee">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="guide">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Evaluator">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total ">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <table style="width: 100%; text-align: center; background-color: #DDEEFF; height: 157px;" class="asptoollbl">
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td></td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>                                   
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Name="T10" TabStyle-Font-Size="Large" Text="Finances">
                             <TabStyle Font-Size="Large">
                                 </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <table style ="width:100%;text-align:center;vertical-align:central; background-color: #DFEFFF; font-family: 'Times New Roman', Times, serif; font-size: x-large; font-weight: bold;" class="asptoollbl">
                                        <tr>
                                         <td class="auto-style15">
                                             <asp:TextBox ID="TextBox16" runat="server" CssClass="asptooltext" TextMode="Password"></asp:TextBox>
                                         </td><td class="auto-style15">
                                                <asp:Button ID="Button17" runat="server" CssClass="asptoolbutton" OnClick="Button17_Click" Text="Go" />
                                         </td><td class="auto-style15">
                                                <asp:DropDownList ID="DropDownList37" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList37_SelectedIndexChanged">
                                                    <asp:ListItem>Choose path</asp:ListItem>
                                                    <asp:ListItem>Reads</asp:ListItem>
                                                    <asp:ListItem>Totals</asp:ListItem>
                                                </asp:DropDownList>
                                            </td><td class="auto-style15">
                                                <asp:DropDownList ID="DropDownList38" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList38_SelectedIndexChanged">
                                                    <asp:ListItem>Select type</asp:ListItem>
                                                    <asp:ListItem>All totals</asp:ListItem>
                                                    <asp:ListItem>Imports</asp:ListItem>
                                                    <asp:ListItem>Exports</asp:ListItem>
                                                </asp:DropDownList>

                                                <asp:DropDownList ID="DropDownList25" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList25_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                     </tr>
                                    </table>
                                    <table style ="width:100%;text-align:center;vertical-align:central; background-color: #DFEFFF; font-family: 'Times New Roman', Times, serif; font-size: x-large; font-weight: bold;" class="asptoollbl">
                                        <tr>
                                         <td class="auto-style15">
                                             <asp:CheckBox ID="CheckBox24" runat="server" Text="Numbers" Visible="False" AutoPostBack="True" OnCheckedChanged="CheckBox24_CheckedChanged" />
                                         </td><td class="auto-style15">
                                             <asp:CheckBox ID="CheckBox23" runat="server" Text="Values" Visible="False" AutoPostBack="True" OnCheckedChanged="CheckBox23_CheckedChanged" />
                                         </td><td class="auto-style15"></td><td class="auto-style15"></td>
                                     </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView7" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Students">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Pay">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Wait">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="daily" HeaderText="Daily income">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <table style="width: 100%; text-align: center; background-color: #DDEEFF; height: 157px;" class="asptoollbl" runat="server" id ="setting" visible="false">
                                        <tr>
                                            <td>
                                               <asp:DropDownList ID="DropDownList7" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList7_SelectedIndexChanged" Height="25px" Width="169px" Visible="False">
                                                    <asp:ListItem>Select month</asp:ListItem>
                                                    <asp:ListItem>jan</asp:ListItem>                                                    
                                                    <asp:ListItem>feb</asp:ListItem>                                                 
                                                    <asp:ListItem>march</asp:ListItem>
                                                    <asp:ListItem>apr</asp:ListItem>
                                                    <asp:ListItem>may</asp:ListItem>
                                                    <asp:ListItem>jun</asp:ListItem>
                                                    <asp:ListItem>jul</asp:ListItem>
                                                    <asp:ListItem>aug</asp:ListItem>
                                                    <asp:ListItem>sep</asp:ListItem>
                                                    <asp:ListItem>oct</asp:ListItem>
                                                    <asp:ListItem>nov</asp:ListItem>
                                                    <asp:ListItem>dec</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Calendar ID="Calendar5" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" OnSelectionChanged="Calendar5_SelectionChanged" Width="220px" Visible="False">
                                                    <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                    <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                    <OtherMonthDayStyle ForeColor="#999999" />
                                                    <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                    <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                    <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                    <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                    <WeekendDayStyle BackColor="#CCCCFF" />
                                                </asp:Calendar>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList18" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList10_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>
                                                &nbsp;</td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList19" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList11_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList20" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList12_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList21" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList13_SelectedIndexChanged" Visible="False">
                                                    <asp:ListItem>Select Type</asp:ListItem>
                                                    <asp:ListItem>Selecct all</asp:ListItem>
                                                    <asp:ListItem>لغات</asp:ListItem>
                                                    <asp:ListItem>عربي</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownList22" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList9_SelectedIndexChanged" Visible="False">
                                                    <asp:ListItem>Select number of months</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td></td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="Button5" runat="server" CssClass="asptoolbutton" OnClick="Button14_Click" Text="Export to excel   " Visible="False" Width="248px" />
                                            </td>
                                            <td>
                                                <asp:Label ID="Label18" runat="server" Text="Label" Visible="False"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Button ID="Button6" runat="server" CssClass="asptoolbutton" Text="Show" Width="83px" Visible="False" OnClick="Button13_Click" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="CheckBox19" runat="server" Text="Rank" Visible="False" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="TextBox14" runat="server" Font-Bold="True" Font-Size="Large" Height="35px" TextMode="Number" Width="200px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label62" runat="server" Text="Tatal amount :"></asp:Label>
                                                &nbsp;<asp:TextBox ID="TextBox13" runat="server" Font-Bold="True" Font-Size="Large" Height="35px" TextMode="Number" Width="200px"></asp:TextBox>
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                <asp:CheckBox ID="CheckBox20" runat="server" Text="Rank" Visible="False" />
                                            </td>
                                        </tr>
                                    </table> 
                                    <div>
                                         <asp:GridView ID="GridView16" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Month">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Credit">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black"/>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Debt">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black"  />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="daily" HeaderText="Fees">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="daly" HeaderText="Salary">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="dily" HeaderText="Expenditure">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="dly" HeaderText="Service">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                                  <asp:BoundField DataField="day" HeaderText="Case">
                                                    <FooterStyle BorderStyle="None" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="Black" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                        <asp:GridView ID="GridView17" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Month">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Values">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>                                  
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Name="T11" TabStyle-Font-Size="Large" Text="Senario">
                             <TabStyle Font-Size="Large">
                                 </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl2" runat="server">
                                    <table style ="width:100%;text-align:center;vertical-align:central; background-color: #E6F2FF; height: 60px;" class="asptoollbl">
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="DropDownList23" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Height="30px" OnSelectedIndexChanged="DropDownList23_SelectedIndexChanged" Width="150px">
                                                    <asp:ListItem></asp:ListItem>
                                                    <asp:ListItem>Select .........</asp:ListItem>
                                                    <asp:ListItem>Group distribution </asp:ListItem>
                                                    <asp:ListItem>Class share</asp:ListItem>
                                                     <asp:ListItem>Guide share</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td></td>
                                            <td></td>
                                            <td></td>
                                        </tr>
                                    </table>
                                    <div class="asptoollbl" style="background-color: #D9ECFF">
                                        <asp:GridView ID="GridView8" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Language">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="General">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                        <asp:GridView ID="GridView9" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Grade">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Language">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="General">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>                                       
                                        <asp:GridView ID="GridView10" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Class">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="Guidance">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Evaluation">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total income">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                        <asp:GridView ID="GridView11" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="st" HeaderText="Employee">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                     <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pay" HeaderText="guide">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="wait" HeaderText="Evaluator">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                   <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="total" HeaderText="Total ">
                                                    <ControlStyle BorderStyle="Solid" />
                                                    <FooterStyle BorderStyle="Solid" />
                                                    <HeaderStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" />
                                                    <ItemStyle Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" ForeColor="#FF3300" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle Height="40px" BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </div>
                                    <table style="width: 100%; text-align: center; background-color: #DDEEFF; height: 157px;" class="asptoollbl">
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td></td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>                                   
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                         <dx:TabPage Name="T12" TabStyle-Font-Size="Large" Text="Exam Dashbord">
                             <TabStyle Font-Size="Large">
                                 </TabStyle>
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl3" runat="server">
                                    <table style ="width:100%;text-align:center;vertical-align:central; background-color: #E6F2FF; height: 60px;" class="asptoollbl">
                                        <tr>
                                            <td colspan="2">Enter Grade / Student ID : <asp:TextBox ID="txtGroupStudentId" runat="server" MaxLength="5"></asp:TextBox></td>
                                            <td >
                                                <asp:Button ID="btnFinshExam" runat="server" CssClass="asptoolbutton" Text="Finsh Exam" OnClick="btnFinshExam_Click" /></td>
                                            <td colspan="2">
                                                <asp:Label ID="lblFinshExamError" ForeColor="Red" Visible="false" runat="server" Text="Error in : "></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>Time in : <asp:TextBox ID="txtUpdateTimein" runat="server" TextMode="Time"></asp:TextBox></td>
                                            <td>Time out : <asp:TextBox ID="txtUpdateTimeout" runat="server" TextMode="Time"></asp:TextBox></td>
                                            <td>Date : <asp:TextBox ID="txtUpdateDate" runat="server" TextMode="Date"></asp:TextBox></td>
                                            <td><asp:Button ID="btnUpdateDateTime" runat="server" CssClass="asptoolbutton" Text="Update DateTime" OnClick="btnUpdateDateTime_Click" /></td>
                                            <td><asp:Label ID="lblUpdateDateTimeError" runat="server" ForeColor="Red" Text="Error in : "></asp:Label></td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>                     
                    </TabPages>
                </dx:ASPxPageControl>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ASPxPageControl1" EventName="ActiveTabChanged" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
