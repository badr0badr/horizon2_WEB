<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProfileGuide.aspx.cs" Inherits="HorizonScore.Profile" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Horizon</title>
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" />
    <style type="text/css">
        .td400 {
            height: auto;
            width: 400px;
        }

        .auto-style6 {
            width: 50%;
            height: 44px;
        }

        .auto-style8 {
            font-size: large;
        }

        .auto-style11 {
            height: auto;
            width: 162px;
        }

        .auto-style14 {
            width: 122px;
        }

        .auto-style15 {
            height: 54px;
            width: 122px;
        }

        .auto-style16 {
            width: 319px;
        }

        .auto-style20 {
            width: 319px;
            height: 54px;
        }

        .auto-style21 {
            width: 122px;
            height: 12px;
        }

        .auto-style22 {
            width: 319px;
            height: 12px;
        }

        .auto-style24 {
            height: 12px;
        }

        .auto-style26 {
            height: auto;
            width: 102px;
        }
        .auto-style27 {
            height: auto;
            width: 542px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server" class="asptoollbl" style="background-color: #D5EAFF">
        &nbsp;<div style="font-size: x-large">
            <div class="effect">
                <img id="logoimg" src="datay/ll.png" alt="Horizon" />
            </div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdatePanel ID="Uppanelall" runat="server">
                <ContentTemplate>
                    <asp:Panel ID="Panelall" runat="server">
                        <table style="background-color: #D7EBFF; width: 100%; height: 79px;">
                            <tr>
                                <td>

                                    <asp:Label ID="rec" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="htyp" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="mnth" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="Label24" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="Label25" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="Label13" runat="server" Visible="False" ForeColor="Red"></asp:Label>
                                    <asp:ListBox ID="ListBox1" runat="server" Visible="False"></asp:ListBox>

                                    <asp:Button ID="Button8" runat="server" CssClass="asptoolbutton" Height="50px" OnClick="Button8_Click" Text="Admin page" Visible="False" Width="57px" />
                                    <asp:Button ID="Button6" runat="server" CssClass="asptoolbutton" OnClick="Button6_Click" Text="profile" Visible="False" Width="62px" />

                                </td>
                            </tr>
                        </table>
                        <table class="asptoollbl" style="border: thin groove #000080; background-color: #D9ECFF; width: 100%; height: 131px;" border="0">
                            <tr>
                                <td class="auto-style26">ID :
                                <asp:Label ID="lblid" runat="server"></asp:Label></td>
                                <td class="auto-style27" style="text-align:center; font-size:larger; font-weight: bold;">Name :
                                <asp:Label ID="lblname" runat="server" Font-Bold="True" Font-Size="Larger" ForeColor="#006FDD"></asp:Label></td>
                                <td class="auto-style11">Type :
                                <asp:Label ID="lbltybe" runat="server"></asp:Label>

                                </td>
                            </tr>
                        </table>
                        </td>
                            </tr>
                        <table style="width: 100%">
                            <tr style="background-color: #D9ECFF">
                                <td>
                                    <asp:Label ID="lblautoman" runat="server" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="sthwindex" runat="server" Text="0" Visible="False"></asp:Label>
                                    <asp:Label ID="lblQNn" runat="server" Text="0" Visible="False"></asp:Label>
                                    <asp:Label ID="rept" runat="server" Text="n" Visible="False"></asp:Label>
                                    <asp:Label ID="lblhworcl" runat="server" Visible="False"></asp:Label>
                                </td>
                                <td style="text-align: right">
                                    <asp:Label ID="Label6" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <tr>
                            <td colspan="3">
                                <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" ActiveTabIndex="0" Theme="Office2010Blue" TabPosition="Left" OnActiveTabChanged="ASPxPageControl1_ActiveTabChanged" AutoPostBack="True" CssClass="asptoollbl" BackColor="#DFEFFF">
                                    <TabPages>
                                        <dx:TabPage TabStyle-Font-Size="Larger" Text="">
                                            <ActiveTabStyle BackColor="#DFEFFF">
                                                <HoverStyle BackColor="#DFEFFF">
                                                </HoverStyle>
                                            </ActiveTabStyle>
                                            <TabStyle Font-Size="Larger" BackColor="#DFEFFF">
                                            </TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table style="width: 100%; background-color: #D9ECFF; text-align: center; height: 57px;" class="asptool">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label53" runat="server" Text="AGENDA" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                            </tr>
                                        </table>
                                                    <table style="width: 100%; background-color: #D9ECFF; text-align: center" class="asptool">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label54" runat="server" Text="Technical works" CssClass="asptoollbl" Font-Bold="True"></asp:Label></td>
                                               
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div>
                                                        <asp:GridView ID="GridView11" runat="server" AutoGenerateColumns="False" CellPadding="4" CssClass="auto-style1" Font-Size="Large" ForeColor="#333333" GridLines="None" OnRowCommand="GridViewT4_RowCommand" Width="100%">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="ID" HeaderText="Group ID">
                                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="name" HeaderText="Strat">
                                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="date" HeaderText="End">
                                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Gnote" HeaderText="Case">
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
                                                    </div>
                                                </td>
                                                </tr><tr>
                                                     <td>
                                                    <asp:Label ID="Label55" runat="server" Text="Office works" CssClass="asptoollbl" Font-Bold="True"></asp:Label></td>
                                                    </tr><tr>
                                                <td>
                                                    <div>
                                                        <asp:GridView ID="GridView6" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="100%" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT4_RowCommand" ForeColor="#333333" GridLines="None">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="gr" HeaderText="Group" >
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ID" HeaderText="H.W. evaluation" >
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="name" HeaderText="Class Evaluation" >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="rev" HeaderText="Revision" />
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
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                        <dx:TabPage Text="Students data entry" Name="T1">
                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>
                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table style="width: 100%; height: 92px; background-color: #DFEFFF;" class="asptoollbl" runat="server">
                                                        <tr style="vertical-align: central; text-align: center">
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton1" runat="server" OnCheckedChanged="RadioButton1_CheckedChanged" Text="H.W. score entry" AutoPostBack="true" GroupName="tpo" />
                                                            </td>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton2" runat="server" OnCheckedChanged="RadioButton2_CheckedChanged" Text="Class score entry" AutoPostBack="true" GroupName="tpo" />
                                                            </td>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton3" runat="server" GroupName="tpo" Text="Exam score entry" OnCheckedChanged="RadioButton3_CheckedChanged" AutoPostBack="true" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table style="width: 100%; height: 100%; background-color: #E1F0FF;" runat="server" id="tblv" visible="False" class="asptoollbl">
                                                        <tr style="font-size: larger" runat="server">
                                                            <td runat="server" class="auto-style14">
                                                                <asp:DropDownList ID="DroplisthwGR" runat="server" CssClass="asptooldropdown" Width="200px" OnSelectedIndexChanged="DroplisthwGR_SelectedIndexChanged" AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <asp:Label ID="lblGRID" runat="server" Style="font-size: large"></asp:Label>
                                                            </td>
                                                            <td runat="server" class="auto-style16">
                                                                <asp:DropDownList ID="DroplisthwST" runat="server" CssClass="asptooldropdown" Visible="False" Width="200px" OnSelectedIndexChanged="DroplisthwST_SelectedIndexChanged" AutoPostBack="true">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td runat="server">&nbsp;</td>
                                                        </tr>
                                                        <tr style="font-size: larger" runat="server">
                                                            <td runat="server" class="auto-style14">
                                                                <asp:Label ID="Label5" runat="server" Visible="False" ForeColor="Red"></asp:Label>
                                                            </td>
                                                            <td runat="server" class="auto-style16" style="text-align: right"></td>
                                                            <td runat="server">
                                                                <asp:CheckBox ID="CheckBox5" runat="server" Text="Applied exam" OnCheckedChanged="CheckBox5_CheckedChanged" AutoPostBack="true" /></td>
                                                        </tr>
                                                        <tr style="font-size: larger" runat="server">
                                                            <td class="auto-style15" runat="server"><span class="auto-style8">ID :</span>
                                                                <asp:Label ID="lblidst" runat="server" CssClass="auto-style8"></asp:Label></td>
                                                            <td class="auto-style20">
                                                                <asp:Label ID="lblnamest" runat="server" Style="font-size: large"></asp:Label>
                                                                <span class="auto-style8">: الاسم</span>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="auto-style21">
                                                                <asp:Label ID="Label10" runat="server" Text="Result : " CssClass="auto-style8"></asp:Label>
                                                                <asp:TextBox ID="TextBox5" runat="server" CssClass="asptooltext" Width="145px"></asp:TextBox>
                                                                <asp:Label ID="Label1" runat="server" Text="Label" Visible="False"></asp:Label>
                                                            </td>
                                                            <td class="auto-style22">
                                                                <asp:Label ID="Label19" runat="server" Font-Size="Large" ForeColor="Red" Text="الدرجه بين 0 , 10" Visible="False"></asp:Label>
                                                            </td>
                                                            <td class="auto-style24" runat="server">

                                                                <div style="text-align: left">
                                                                    <asp:Button ID="Button3" runat="server" CssClass="asptoolbutton" OnClick="Button3_Click" Text="Add" />
                                                                </div>
                                                            </td>
                                                            <td class="auto-style24" runat="server"></td>
                                                        </tr>
                                                        <tr runat="server">
                                                            <td>
                                                                <asp:Label ID="Label12" runat="server" Text="Note :   " CssClass="auto-style8"></asp:Label>
                                                                <asp:TextBox ID="TextBox6" runat="server" CssClass="asptooltext" Width="200px"></asp:TextBox>
                                                            </td>
                                                        </tr>


                                                        <tr style="font-size: larger" runat="server">
                                                            <td colspan="3" style="height: 36px;" runat="server">

                                                                <asp:GridView ID="GridViewhw" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Height="470px" OnRowCommand="GridViewhw_RowCommand" Width="100%" Style="font-size: large">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="ID" HeaderText="ID">
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="name" HeaderText="الاسم" InsertVisible="False">
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="results" HeaderText="الدرجة">
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="Note" HeaderText="Note" InsertVisible="False">
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="const" HeaderText="تعليمات">
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:BoundField>
                                                                        <asp:TemplateField HeaderText="غير ملتزم بخطوات الحل">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="CheckBox1" runat="server" />
                                                                            </ItemTemplate>
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="اخطاء دون سبب">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="CheckBox2" runat="server" />
                                                                            </ItemTemplate>
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="خطواط غير مرتبه">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="CheckBox3" runat="server" />
                                                                            </ItemTemplate>
                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="تصحيح الواجب">
                                                                            <ItemTemplate>
                                                                                <asp:Button ID="btnshowhw" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="shoow" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="Show" Width="50px" />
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
                                                        <tr runat="server">
                                                            <td colspan="3" style="height: 36px;" runat="server"></td>
                                                        </tr>
                                                        <tr runat="server">
                                                            <td colspan="3" style="height: 36px; font-size: larger" runat="server">
                                                                <br />
                                                                <div class="dxm-rtl">
                                                                    <asp:TextBox ID="txtanswers" runat="server" ReadOnly="True" TextMode="MultiLine" Width="50%" Height="250px" Style="font-size: large"></asp:TextBox>
                                                                </div>
                                                                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                     <asp:Label ID="Label30" runat="server"></asp:Label>
                                                                <br />
                                                                <asp:Button ID="btnsavehw" runat="server" Text="Save" OnClick="btnsavehw_Click" Visible="False" CssClass="asptoolbutton" Width="195px" />
                                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                <asp:CheckBox ID="CheckBox6" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox6_CheckedChanged" Text="Old homework" ToolTip=" " />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table style="width: 100%; background-color: #D7EBFF; height: 204px;" runat="server" id="tbew" visible="false" class="asptoollbl">
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label2" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label3" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label11" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label16" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label17" runat="server"></asp:Label></td>
                                                        </tr>
                                                    </table>
                                                    <table style="width: 100%; background-color: #D7EBFF; height: 238px;" runat="server" id="Table1" visible="false" class="asptoollbl">
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label14" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label15" runat="server" Text="HW number :    "></asp:Label>
                                                                <asp:TextBox ID="TextBox7" runat="server" Height="18px" TextMode="Number" Width="32px"></asp:TextBox>
                                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:Label ID="Label27" runat="server" Text="month :  "></asp:Label>
                                                                <asp:TextBox ID="TextBox8" runat="server" TextMode="Number" Width="50px"></asp:TextBox>
                                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:RadioButton ID="RadioButton6" runat="server" Text="Recovery" />
                                                                &nbsp;&nbsp;&nbsp;
                                                                    <asp:Button ID="Button14" runat="server" CssClass="asptoolbutton" OnClick="Button14_Click" Text="Button" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label18" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label20" runat="server"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label21" runat="server"></asp:Label></td>
                                                        </tr>
                                                    </table>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                        <dx:TabPage Text="Student advice" Name="T3" TabStyle-Font-Size="Larger">
                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>
                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <asp:DropDownList ID="Drepshow" runat="server" CssClass="asptooldropdown" Width="281px"></asp:DropDownList>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                         <asp:Button ID="btnrepshow" runat="server" Text="عرض" OnClick="btnrepshow_Click" CssClass="asptoolbutton" />
                                                    <asp:Label ID="Label7" runat="server" Text="Label" Visible="False"></asp:Label>
                                                    <br />
                                                    <br />
                                                    <asp:GridView ID="GridView1" runat="server" CellPadding="4" Font-Size="Large" Height="500px" Width="1200px" AutoGenerateColumns="False" Visible="False" ForeColor="#333333" GridLines="None">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="ID" HeaderText="ID" />
                                                            <asp:BoundField DataField="name" HeaderText="Name" />
                                                            <asp:BoundField DataField="hwn" HeaderText="HW Notes" />
                                                            <asp:BoundField DataField="cln" HeaderText="Class Notes" />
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
                                                </dx:ContentControl>
                                            </ContentCollection>

                                        </dx:TabPage>

                                        <dx:TabPage Text="Add new scope" Name="T4" TabStyle-Font-Size="Larger">

                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>

                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server" TabStyle-Font-Size="Larger">
                                                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" Width="100%" GridLines="None" Style="font-size: large">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Doing &amp; Correct quiz">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="t1" runat="server" Height="30px" CssClass="txt" Text='<%# Bind("t1") %>' Width="98%"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Passing part of the syllabus">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="t2" runat="server" Height="30px" CssClass="txt" Text='<%# Bind("t2") %>' Width="98%"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Suggestion H.W">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="t3" runat="server" Height="30px" CssClass="txt" Text='<%# Bind("t3") %>' Width="98%"></asp:TextBox>
                                                                </ItemTemplate>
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
                                                    <table style="width: 100%">
                                                        <tr>
                                                            <td style="text-align: left;" class="auto-style6">
                                                                <asp:Button ID="Button11" runat="server" CssClass="asptoolbutton" Text="Save Scope" OnClick="btnsavetask_Click" />
                                                            </td>
                                                            <td style="text-align: right;" class="auto-style6">
                                                                <asp:Label ID="Label28" runat="server" CssClass="asptooltext" ForeColor="Red"></asp:Label>
                                                                <asp:Button ID="Button12" runat="server" CssClass="asptoolbutton" Text="+" Visible="False" OnClick="Button12_Click" Width="86px" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>

                                        <dx:TabPage Text="Technical constraction" Name="T5" TabStyle-Font-Size="Larger">

                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>

                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table style="width: 100%;">
                                                        <tr style="vertical-align: top">
                                                            <td id="tb1" runat="server">
                                                                <asp:GridView ID="GridViewT1" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT1_RowCommand" ForeColor="#333333" GridLines="None">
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
                                                                <asp:GridView ID="GridViewT2" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT2_RowCommand" ForeColor="#333333" GridLines="None">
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
                                                                <asp:GridView ID="GridViewT3" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT3_RowCommand" ForeColor="#333333" GridLines="None">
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
                                                                <asp:GridView ID="GridViewT4" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="400px" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT4_RowCommand" ForeColor="#333333" GridLines="None">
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
                                                </dx:ContentControl>
                                            </ContentCollection>

                                        </dx:TabPage>

                                        <dx:TabPage Name="T9" Text="Performance review" TabStyle-Font-Size="Larger">
                                            <TabStyle Font-Size="Larger">
                                            </TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                                <asp:GridView ID="GridView10" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="100%" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT4_RowCommand" ForeColor="#333333" GridLines="None">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="te" HeaderText="Technical Performance" >
                                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="cf" HeaderText="Class adminstration" >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ow" HeaderText="Office works" >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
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
                                                    <table style ="width:100%; background-color: #E1F0FF; text-align:center">
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="CheckBox4" runat="server" Text="Monthely notes" OnCheckedChanged="CheckBox4_CheckedChanged" AutoPostBack="true" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                     <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="100%" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT4_RowCommand" ForeColor="#333333" GridLines="None">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="te" HeaderText="Rank" >
                                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="cf" HeaderText="Notes" />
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
                                       
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>

                                        <dx:TabPage Name="T10" Text="Monthely report" TabStyle-Font-Size="Larger">
                                            <TabStyle Font-Size="Larger">
                                            </TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table style="width:100%; text-align:center;vertical-align:middle; background-color: #DDEEFF; height: 59px;" class="asptoollbl"  >
                                                    <tr>
                                                        <td>

                                                            <asp:Label ID="Label29" runat="server" CssClass="asptoollbl" Text="Select month"></asp:Label>

                                                        </td>
                                                        <td>

                                                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true">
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
                                                    </table>
                                                     <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" CellPadding="4" Width="100%" CssClass="auto-style1" Font-Size="Large" OnRowCommand="GridViewT4_RowCommand" ForeColor="#333333" GridLines="None">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="te" HeaderText="Technical Performance " >
                                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="cf" HeaderText="Class adminstration" >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ow" HeaderText="Office works" >
                                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="ob" HeaderText="Attendence" >
                                                                         <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                         <asp:BoundField DataField="sm" HeaderText="Total" >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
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
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>

                                        <dx:TabPage Text="Upload &amp; Download" Name="T6" TabStyle-Font-Size="Larger">
                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>
                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <asp:FileUpload ID="FileUpload1" runat="server" CssClass="asptoolbutton" Width="400px" Visible="false" />
                                                    <asp:Button ID="Button9" runat="server" CssClass="asptoolbutton" OnClick="Button9_Click" Visible="false" Text="رفع الملف" /><br />
                                                    <asp:Label ID="lblupload" runat="server" Visible="False" Font-Size="Larger" Text="برجاء اعادة تحديد الملف ورفعه"></asp:Label>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>

                                        <dx:TabPage Text="download files" Name="T7" TabStyle-Font-Size="Larger" Visible="false">

                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <asp:GridView ID="GridViewdwonfile" runat="server" AutoGenerateColumns="False" CellPadding="4" OnRowCommand="GridViewdownfile_RowCommand" Width="1148px" ForeColor="#333333" GridLines="None">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="File" HeaderText="File" />
                                                            <asp:BoundField DataField="Size" HeaderText="Size" />
                                                            <asp:BoundField DataField="Type" HeaderText="File type" />
                                                            <asp:ButtonField Text="download" ItemStyle-CssClass="asptoolbutton" CommandName="Download" ButtonType="Button">
                                                                <ControlStyle CssClass="asptoolbutton" />
                                                                <ItemStyle CssClass="asptoolbutton" />
                                                            </asp:ButtonField>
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

                                                </dx:ContentControl>
                                            </ContentCollection>

                                        </dx:TabPage>

                                        <dx:TabPage Name="T11" Text="Class session">
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                        <dx:TabPage Name="T12" Text="Recovery session">
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                        <dx:TabPage Name="T13" Text="Student Notes">
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table style="border: thin groove #000080; width: 100%; height: 93px; background-color: #B9DCFF;" class="asptoollbl">
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList5" runat="server" Height="21px" Width="156px" OnSelectedIndexChanged="DropDownList5_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                                        <tr>
                                                <td>
                                                    <asp:GridView ID="GridView24" runat="server" AutoGenerateColumns="False" CellPadding="4" Visible="false" ForeColor="#333333" GridLines="None" Width="100%" Style="font-size: large" BorderColor="#003366" BorderStyle="Solid">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="ID" HeaderText="ID">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="name" HeaderText="Name">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="Note">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtnote" runat="server" Height="30px" Text='<%# Bind("Note") %>' Width="250px"></asp:TextBox>
                                                        </ItemTemplate>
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
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                                <td><asp:Button ID="Button1" CssClass="asptoolbutton" runat="server" Text="Save" OnClick="Button1_Click" /></td>
                                            </tr>
                                        </table>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                        <dx:TabPage Text="Profile" Name="T8" TabStyle-Font-Size="Larger">

                                            <ActiveTabStyle BackColor="#E8F3FF">
                                            </ActiveTabStyle>

                                            <TabStyle Font-Size="Larger"></TabStyle>
                                            <ContentCollection>
                                                <dx:ContentControl runat="server">
                                                    <table class="asptoollbl" style="background-color: #D9ECFF; width: 100%; height: 100%; margin-left: 0px;">
                                                        <tr>
                                                            <td style="text-align: right">
                                                                <asp:Label ID="Label4" runat="server" Text="Old Password :" Font-Size="Large" Font-Bold="True" Font-Names="Times New Roman"></asp:Label></td>
                                                            <td style="text-align: left">
                                                                <asp:TextBox ID="TextBox3" runat="server" CssClass="asptooltext" Font-Size="Large" OnTextChanged="TextBox3_TextChanged"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: right">
                                                                <asp:Label ID="Label8" Text="New PassWord :" runat="server" Font-Size="Large" Font-Bold="True" Font-Names="Times New Roman"></asp:Label></td>
                                                            <td style="text-align: left">
                                                                <asp:TextBox ID="TextBox4" runat="server" CssClass="asptooltext" Font-Size="Large" AutoPostBack="True"></asp:TextBox><br />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: right">
                                                                <asp:Button ID="Button10" runat="server" Text="Edit" CssClass="asptoolbutton" OnClick="Button10_Click1" Height="41px" Width="87px" /></td>
                                                            <td style="text-align: left">
                                                                <asp:Label ID="Label9" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td></td>
                                                            <td style="text-align: right">
                                                                <asp:Button ID="Button13" runat="server" CssClass="asptoolbutton" OnClick="Button13_Click" Text="تسجيل خروج" /></td>
                                                        </tr>
                                                    </table>
                                                </dx:ContentControl>
                                            </ContentCollection>
                                        </dx:TabPage>
                                    </TabPages>
                                    <TabStyle Font-Size="Larger">
                                    </TabStyle>
                                    <Border BorderColor="#DDEEFF" />
                                </dx:ASPxPageControl>
                            </td>
                        </tr>
                        </table>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ASPxPageControl1" EventName="ActiveTabChanged" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
