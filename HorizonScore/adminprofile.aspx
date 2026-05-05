<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="adminprofile.aspx.cs" Inherits="HorizonScore.adminprofile" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" />
    <style type="text/css">
        .td1 {
            width: 400px;
        }

        .auto-style2 {
            width: 400px;
            height: 184px;
            font-size: large;
        }

        .auto-style3 {
            height: 184px;
        }

        .auto-style6 {
            width: 296px;
        }

        .auto-style8 {
            font-size: large;
        }

        .auto-style9 {
            height: 19px;
        }

        .auto-style11 {
            height: 38px;
        }

        .auto-style13 {
            width: 400px;
            font-size: large;
        }

        .asptool {
            font-size: large;
            text-align: center;
        }

        .auto-style15 {
            width: 173px;
        }

        .auto-style17 {
            width: 56px;
        }

        .auto-style18 {
            width: 53px;
        }

        .auto-style20 {
            width: 338px;
        }

        .auto-style21 {
            width: 255px;
        }

        .auto-style22 {
            width: 334px;
        }

        .auto-style23 {
            width: 521px;
        }

        .auto-style24 {
            width: 74px;
        }

        .auto-style25 {
            width: 224px;
        }

        .auto-style26 {
            width: 384px;
        }

        .auto-style27 {
            height: 110px;
        }

        .auto-style29 {
            width: 400px;
            height: 138px;
        }

        .auto-style30 {
            font-size: large;
            font-family: 'Times New Roman';
            font-weight: 600;
            font-style: normal;
            height: 43px;
            width: 87px;
            text-align: center;
            vertical-align: central;
        }

        .auto-style31 {
            height: 43px;
        }

        .auto-style32 {
            width: 165px;
        }

        .auto-style33 {
            height: 38px;
            width: 165px;
        }

        .auto-style35 {
            width: 87px;
        }

        .auto-style36 {
            width: 247px;
        }

        .auto-style37 {
            height: 89px;
        }

        .auto-style38 {
            height: 45px;
        }

        .auto-style40 {
            height: 122px;
        }

        .auto-style41 {
            height: 7px;
        }

        .auto-style42 {
            height: 113px;
        }

        .auto-style43 {
            height: 88px;
        }

        .auto-style44 {
            height: 78px;
        }
    </style>
</head>
<body style="font-size: x-large">
    <%--    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>--%>
    <form id="form1" runat="server" class="asptool" style="background-color: #DFEFFF">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="effect">
            <img id="logoimg" src="datay/ll.png" alt="Horizon" />
        </div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div>
                    <asp:Label ID="lblid" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltit" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="gradee" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="typee" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="evnr" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="incr" runat="server" Text="1" Visible="false"></asp:Label>
                    <asp:Label ID="datt" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="god" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="hol" runat="server" Text="N" Visible="false"></asp:Label>
                </div>
                <div class="asptool" style="background-color: #D7EBFF">
                    <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" ActiveTabIndex="0" OnActiveTabChanged="ASPxPageControl1_ActiveTabChanged" TabPosition="Left" Theme="Office2010Blue" Width="100%" AutoPostBack="True" CssClass="asptool" Font-Bold="True">
                        <TabPages>
                            <dx:TabPage Name="T12" TabStyle-Font-Size="Larger" Text="">
                                <TabStyle Font-Size="Larger">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl3" runat="server">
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
                                                        <asp:GridView ID="GridView20" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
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
                                                    <asp:Label ID="Label55" runat="server" Text="Office works" CssClass="asptoollbl" Font-Bold="True"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div>
                                                        <asp:GridView ID="GridView21" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                            
                                                                <asp:BoundField DataField="ID" HeaderText="Group" />
                                                                <asp:BoundField DataField="name" HeaderText="H.W Evaluatio" />
                                                                <asp:BoundField DataField="hwre" HeaderText="CL.Evaluation" />
                                                                <asp:BoundField DataField="clrev" HeaderText="Revision" />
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

                            <dx:TabPage Name="T1" TabStyle-Font-Size="Large" Text="Students adminstration">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl1" runat="server">
                                        <table style="border: thin groove #000080; width: 100%; background-color: #DFEFFF; height: 130px; text-align: center; vertical-align: central" class="asptoollbl">
                                            <tr class="dxm-rtl">
                                                <td class="auto-style29" style="vertical-align: central">

                                                    <asp:RadioButton ID="RadioButton13" runat="server" AutoPostBack="True" CssClass="asptooldropdown" GroupName="pt" OnCheckedChanged="RadioButton13_CheckedChanged" Text="Homework revision" />

                                                </td>
                                                <td class="auto-style29" style="vertical-align: top">&nbsp;</td>
                                                <td class="auto-style29">
                                                    <asp:RadioButton ID="RadioButton14" runat="server" AutoPostBack="True" CssClass="asptooldropdown" GroupName="pt" OnCheckedChanged="RadioButton14_CheckedChanged" Text="Class revision" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td1">
                                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="auto-style7" Width="300px" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" Height="40px"></asp:DropDownList>
                                                </td>
                                                <td class="td1">
                                                    <asp:Button ID="btnfind" runat="server" CssClass="asptoolbutton" Text="مراجعه" OnClick="btnfind_Click" Visible="False" />
                                                </td>
                                                <td class="td1">
                                                    <asp:Label ID="lblgroupcheak" runat="server" Visible="False"></asp:Label>
                                                    <asp:ListBox ID="listmid" runat="server" Height="23px" Visible="False"></asp:ListBox>
                                                     <asp:ListBox ID="listmid2" runat="server" Height="23px" Visible="False"></asp:ListBox>
                                                    <asp:Label ID="lblmessage" runat="server" Visible="False" Style="font-size: large">لا يوجد مراجعه لهذه المجموعة</asp:Label>
                                                    <asp:Label ID="lblback" runat="server" BackColor="White" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblcheakhwcl" runat="server" Visible="false"></asp:Label>
                                                    <asp:Label ID="lblday" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblmonth" runat="server" Visible="False"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <table style="border: thin groove #000080; width: 100%; background-color: #DFEFFF;" runat="server" id="tableedit" visible="false" class="asptoollbl">
                                            <tr>
                                                <td class="td1">
                                                    <asp:Label ID="Label21" runat="server" Visible="False" BackColor="#D5EAFF" BorderStyle="Groove" CssClass="asptoollbl"></asp:Label>
                                                </td>
                                                <td class="td1" style="text-align: right">
                                                    <asp:TextBox ID="TextBox1" runat="server" CssClass="asptooltext" ReadOnly="True"></asp:TextBox>
                                                </td>
                                                <td class="td1">
                                                    <asp:Label ID="lblnumber" runat="server" CssClass="auto-style8"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="td1">&nbsp;</td>
                                                <td class="td1" style="text-align: right">
                                                    <asp:TextBox ID="TextBox2" runat="server" CssClass="asptooltext" ReadOnly="True"></asp:TextBox>
                                                </td>
                                                <td class="auto-style13">: Group Average</td>
                                            </tr>
                                            <tr>
                                                <td class="td1"><span class="auto-style8">Guide : </span>
                                                    <asp:TextBox ID="TextBox4" runat="server" ReadOnly="True" CssClass="asptooltext"></asp:TextBox>
                                                </td>
                                                <td class="td1" style="text-align: right">
                                                    <asp:TextBox ID="TextBox3" runat="server" CssClass="asptooltext" ReadOnly="True"></asp:TextBox>
                                                </td>
                                                <td class="auto-style13">: Less than Average</td>
                                            </tr>
                                            <tr>
                                                <td class="td1" style="text-align: center">
                                                    <asp:Button ID="Button14" runat="server" Text=" Scopes dates" CssClass="asptoolbutton" OnClick="Button14_Click" Visible="False" Width="128px" />
                                                </td>
                                                <td class="td1">&nbsp;<asp:Button ID="button3" runat="server" CssClass="asptoolbutton" Text="Search" Width="87px" OnClick="button3_Click" Visible="False" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                  <asp:TextBox ID="TextBox5" runat="server" CssClass="asptooltext" Visible="False"></asp:TextBox>
                                                </td>
                                                <td class="td1">
                                                    <asp:Label ID="Label6" runat="server" Visible="False" Style="font-size: large"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2" style="vertical-align: top">Tasks :
                                                     <asp:DropDownList ID="DropDownList3" runat="server" CssClass="auto-style7" Width="300px" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" Height="40px"></asp:DropDownList>
                                                </td>
                                                <td colspan="2" class="auto-style3">
                                                    <asp:TextBox ID="richTextBox1" runat="server" Height="174px" CssClass="asptool" TextMode="MultiLine" Width="795px" ReadOnly="True" Font-Size="Larger"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:Panel ID="Panel2" runat="server">
                                                        <div>
                                                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="ID" HeaderText="ID" />
                                                                    <asp:BoundField DataField="name" HeaderText="Name" />
                                                                    <asp:TemplateField HeaderText="H.W.Score">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtres" runat="server" Height="30px" Text='<%# Bind("class") %>' Width="100px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Class.Score">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txres" runat="server" Height="30px" Text='<%# Bind("classs") %>' Width="100px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="date" HeaderText="Entry date" Visible="False" />
                                                                    <asp:BoundField DataField="Gnote" HeaderText="Guide Note" />
                                                                    <asp:TemplateField HeaderText="Note">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtnote" runat="server" Height="30px" Text='<%# Bind("Note") %>' Width="250px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Case">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtletter" runat="server" CssClass="auto-style8" Height="21px" Text='<%# Bind("rate") %>' Width="50px" TextMode="Number"></asp:TextBox>
                                                                            &nbsp;
                                                                              <asp:Button ID="btnshownote" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="shoow" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="Show" Width="50px" />
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="H.W. not completed" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="CheckBox1" runat="server" Font-Size="XX-Large" Text=" " />
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Rondom performance" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="CheckBox2" runat="server" />
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Without conscience" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="CheckBox3" runat="server" />
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Weak response" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="CheckBox4" runat="server" />
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                    </asp:TemplateField>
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
                                                        <br />
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>
                                                                    <div style="text-align: left">
                                                                        <asp:Button ID="btnlastsave" runat="server" CssClass="asptoolbutton" Text="Delay" OnClick="btnlastsave_Click" Width="120px" />
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <div style="text-align: right">
                                                                        <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="asptoolbutton" OnClick="btnsave_Click" Width="120px" />
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                            <tr runat="server" id="tdshownote" visible="false">
                                                <td colspan="3">
                                                    <div style="text-align: center">
                                                        <h2>
                                                            <asp:Label ID="lblidshow" runat="server"></asp:Label>
                                                        </h2>
                                                    </div>
                                                    <div>
                                                        <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" Style="font-size: large">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="num" HeaderText="Note numder">
                                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="GN" HeaderText="Guide Note">
                                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="AN" HeaderText="Admin Note">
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
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T2" TabStyle-Font-Size="Large" Text="Monthely score revision">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl2" runat="server">
                                        <table id="Table1" runat="server" style="width: 100%; background-color: #E8F3FF;" class="auto-style2">
                                            <tr>
                                                <td class="auto-style44">
                                                    <asp:CheckBox ID="CheckBox111" runat="server" Text="Monthly exam" AutoPostBack="True" OnCheckedChanged="CheckBox111_CheckedChanged" />
                                                </td>
                                                <td class="auto-style44">
                                                    <asp:CheckBox ID="CheckBox112" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox112_CheckedChanged" Text="Periodic exam" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style6" style="background-color: #E8F3FF">
                                                    <asp:Label ID="Label1" runat="server" CssClass="asptool" Text="Group : "></asp:Label>
                                                    <asp:DropDownList ID="dpexam" runat="server" CssClass="asptooldropdown" Width="199px" OnSelectedIndexChanged="dpexam_SelectedIndexChanged" AutoPostBack="true" Visible="False">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Label ID="Label2" runat="server" CssClass="asptool" Text="Month : "></asp:Label>
                                                    <asp:DropDownList ID="dpmonthexam" runat="server" CssClass="asptooldropdown" Width="195px" Visible="False" OnSelectedIndexChanged="dpmonthexam_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="asptool" style="background-color: #E6F2FF">
                                                    <asp:Button ID="btnadd" runat="server" CssClass="asptoolbutton" OnClick="btnadd_Click" Text="Add" Width="115px" Visible="False" Height="46px" />
                                                    <asp:Label ID="lblcountgrid" runat="server" Visible="False" Style="font-size: large"></asp:Label>

                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td id="Td1" runat="server" colspan="3">
                                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" Width="1195px">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="ID" HeaderText="ID" />
                                                            <asp:BoundField DataField="name" HeaderText="Name" />
                                                            <asp:BoundField DataField="hw" HeaderText="H.W. Sum" />
                                                            <asp:BoundField DataField="cl" HeaderText="CL. Sum" />
                                                            <asp:BoundField DataField="hrscr" HeaderText="Horizon Score" />
                                                            <asp:TemplateField HeaderText="Monthely exam result">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtres0" runat="server" CssClass="asptooltext" Height="30px" Text='<%# Bind("class") %>' Width="250px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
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
                                                </td>
                                            </tr>
                                            <tr>
                                                <td id="Td2" runat="server" colspan="3">
                                                    <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" Width="1195px">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="ID" HeaderText="ID" />
                                                            <asp:BoundField DataField="name" HeaderText="Name" />
                                                            <asp:BoundField DataField="hw" HeaderText="H.W. Sum" />
                                                            <asp:BoundField DataField="cl" HeaderText="Cl. Sum" />
                                                            <asp:BoundField DataField="Score" HeaderText="Hoizon Score" />
                                                            <asp:TemplateField HeaderText="Exam result">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtres0" runat="server" CssClass="asptooltext" Height="30px" Text='<%# Bind("class") %>' Width="250px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Monthely total">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txttotalres" runat="server" CssClass="asptooltext" Height="30px" Text='<%# Bind("totalclass") %>' Width="250px"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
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
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style6">
                                                    <asp:Button ID="btnsaveexam" runat="server" CssClass="asptoolbutton" OnClick="btnsaveexam_Click" Text="Save" Visible="False" Width="115px" Height="46px" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T11" TabStyle-Font-Size="Large" Text="Groups notes">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl8" runat="server">
                                        <asp:DropDownList ID="Drepshow" runat="server" CssClass="asptooldropdown" Width="281px"></asp:DropDownList>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                           <asp:Button ID="btnrepshow" runat="server" Text="عرض" OnClick="btnrepshow_Click" CssClass="asptoolbutton" />
                                        <asp:Label ID="lblQNn" runat="server" Text="Label" Visible="False"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:GridView ID="GridViewnt" runat="server" CellPadding="4" Font-Size="Large" Height="500px" Width="1200px" AutoGenerateColumns="False" Visible="False" ForeColor="#333333" AllowSorting="True" CssClass="asptoolbutton" HorizontalAlign="Center">
                                            <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" />
                                            <Columns>
                                                <asp:BoundField DataField="ID" HeaderText="ID" />
                                                <asp:BoundField DataField="name" HeaderText="Name" />
                                                <asp:BoundField DataField="hwscore" HeaderText="HW Score" />
                                                <asp:BoundField DataField="clscore" HeaderText="CL Score" />
                                                <asp:BoundField DataField="hwn" HeaderText="GD Notes" />
                                                <asp:BoundField DataField="cln" HeaderText="AD Notes" />
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" />
                                            <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" HorizontalAlign="Center" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                                            <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#2461BF" />
                                            <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T18" TabStyle-Font-Size="Large" Text="Students review">
                                <TabStyle Font-Size="Large"></TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="border: thin groove #000080; width: 100%; height: 110px; background-color: #E1F0FF;" id="tbldata" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style17" style="text-align: center">
                                                    <asp:Label ID="Label22" runat="server" Text="Month :" Font-Bold="False" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td class="auto-style15">
                                                    <asp:DropDownList ID="DropDownList4" runat="server" Height="21px" Width="156px" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem>Select month</asp:ListItem>
                                                        <asp:ListItem>aug</asp:ListItem>
                                                        <asp:ListItem>sep</asp:ListItem>
                                                        <asp:ListItem>oct</asp:ListItem>
                                                        <asp:ListItem>nov</asp:ListItem>
                                                        <asp:ListItem>dec</asp:ListItem>
                                                        <asp:ListItem>jan</asp:ListItem>
                                                        <asp:ListItem>feb</asp:ListItem>
                                                        <asp:ListItem>march</asp:ListItem>
                                                        <asp:ListItem>apr</asp:ListItem>
                                                        <asp:ListItem>may</asp:ListItem>
                                                        <asp:ListItem>jun</asp:ListItem>
                                                        <asp:ListItem>jul</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style18"></td>
                                                <td>
                                                    <asp:CheckBox ID="CheckBox113" runat="server" Text="Admin Notes" OnCheckedChanged="CheckBox113_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style17" style="text-align: center">
                                                    <asp:Label ID="Label23" runat="server" Text="Group" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td class="auto-style15">
                                                    <asp:DropDownList ID="DropDownList5" runat="server" Height="21px" Width="156px" OnSelectedIndexChanged="DropDownList5_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style18" style="text-align: center">
                                                    <asp:Label ID="Label24" runat="server" Text="St.name" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList6" runat="server" Height="21px" Width="250px" OnSelectedIndexChanged="DropDownList6_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                    <asp:Button ID="Button15" runat="server" CssClass="asptoolbutton" Text="Show" OnClick="Button15_Click" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView5" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" Style="font-size: large" BorderColor="#003366" BorderStyle="Solid">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="num" HeaderText="Session  number">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="hw" HeaderText="H.W. score">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="cl" HeaderText="CL. score">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ng" HeaderText="Notes by guide" />
                                                    <asp:BoundField DataField="na" HeaderText="Notes by admin" />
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
                                        <table style="border: thin groove #000080; width: 100%; height: 112px; background-color: #DFEFFF;" id="avg" runat="server" visible="false" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style20" style="text-align: right">
                                                    <asp:Label ID="Label25" runat="server" Text="H.W. sum:" Font-Size="Medium" Font-Bold="True"></asp:Label>
                                                </td>
                                                <td class="auto-style6" style="text-align: left">
                                                    <asp:Label ID="Label26" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                                                </td>
                                                <td class="auto-style21" style="text-align: right">
                                                    <asp:Label ID="Label27" runat="server" Text="CL. sum :" Font-Bold="True" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td class="auto-style6" style="text-align: left">
                                                    <asp:Label ID="Label28" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                                                </td>
                                                <td class="auto-style22" style="text-align: right">
                                                    <asp:Label ID="Label29" runat="server" Text="Horizon score :" Font-Bold="True" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td class="auto-style6" style="text-align: left">
                                                    <asp:Label ID="Label30" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>
                                                </td>
                                                <td class="auto-style22" style="text-align: right">
                                                    <asp:Label ID="Label31" runat="server" Text="Exam score :" Font-Bold="True" Font-Size="Medium"></asp:Label>
                                                </td>
                                                <td class="auto-style6" style="text-align: left">
                                                    <asp:Label ID="Label32" runat="server" Text="" Font-Bold="True" Font-Size="Medium" ForeColor="Red"></asp:Label>

                                                </td>
                                            </tr>
                                        </table>
                                        <table style="border: thin groove #000080; width: 100%; height: 93px; background-color: #B9DCFF;" id="nte" runat="server" visible="false" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style23">
                                                    <asp:TextBox ID="TextBox14" runat="server" Height="76px" Width="519px"></asp:TextBox>
                                                </td>
                                                <td style="vertical-align: bottom">
                                                    <asp:Button ID="Button16" runat="server" Text="Save" CssClass="asptoolbutton" OnClick="Button16_Click" Style="width: 54px" />
                                                </td>
                                            </tr>
                                        </table>
                                        <table style="border: thin groove #000080; width: 100%; height: 93px; background-color: #B9DCFF;" id="TBAdminNote" runat="server" visible="false" class="asptoollbl">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="GridView24" runat="server" Visible="false" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" Style="font-size: large" BorderColor="#003366" BorderStyle="Solid">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="ID" HeaderText="ID">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="name" HeaderText="Name">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="gnote" HeaderText="Guid Note">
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
                                                <td><asp:Button ID="Button12" CssClass="asptoolbutton" runat="server" Text="Save" OnClick="Button12_Click" /></td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T8" TabStyle-Font-Size="Large" Text="Add new student">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="border: thin groove #000080; width: 105%; height: 672px; background-color: #DFEFFF;" border="1" class="asptoollbl">
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td style="text-align: right">
                                                    <asp:TextBox ID="TextBox8" runat="server" CssClass="asptooltext"></asp:TextBox></td>
                                                <td class="auto-style32">
                                                    <asp:Label ID="Label7" runat="server" Text=": الاسم " CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style11"></td>
                                                <td style="text-align: right" class="auto-style11">
                                                    <asp:TextBox ID="TextBox9" runat="server" MaxLength="11" CssClass="asptooltext"></asp:TextBox></td>
                                                <td class="auto-style33">
                                                    <asp:Label ID="Label10" runat="server" Text=": هاتف ولي الامر" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td style="text-align: right">
                                                    <asp:TextBox ID="TextBox10" runat="server" MaxLength="11" CssClass="asptooltext"></asp:TextBox></td>
                                                <td class="auto-style32">
                                                    <asp:Label ID="Label11" runat="server" Text=": هاتف الطالب" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center" colspan="3">
                                                    <asp:Label ID="Label12" runat="server" Text=" المرحلة" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:RadioButton ID="RadioButton1" runat="server" GroupName="stdge" OnCheckedChanged="RadioButton1_CheckedChanged" Text="ثانوي" AutoPostBack="True" CssClass="asptoollbl" /></td>
                                                <td style="text-align: center">
                                                    <asp:RadioButton ID="RadioButton2" runat="server" GroupName="stdge" OnCheckedChanged="RadioButton2_CheckedChanged" Text="اعدادي" AutoPostBack="True" CssClass="asptoollbl" /></td>
                                                <td style="text-align: center" class="auto-style32">
                                                    <asp:RadioButton ID="RadioButton3" runat="server" GroupName="stdge" OnCheckedChanged="RadioButton3_CheckedChanged" Text="ابتدائي" AutoPostBack="True" CssClass="asptoollbl" /></td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td style="text-align: right">
                                                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="asptooldropdown"></asp:DropDownList></td>
                                                <td class="auto-style32">
                                                    <asp:Label ID="Label13" runat="server" Text=": المستوي" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">&nbsp;
                                                      <asp:Label ID="lblnewstudentid" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblnewstudenttype" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblnewstudentclass" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblnewstudentgride" runat="server" Visible="False"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center" colspan="3">
                                                    <asp:Label ID="Label14" runat="server" Text=": الفصل" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:RadioButton ID="RadioButton4" runat="server" GroupName="cls" Text="C" CssClass="asptoollbl" /></td>
                                                <td style="text-align: center">
                                                    <asp:RadioButton ID="RadioButton5" runat="server" GroupName="cls" Text="B" CssClass="asptoollbl" /></td>
                                                <td style="text-align: center" class="auto-style32">
                                                    <asp:RadioButton ID="RadioButton6" runat="server" GroupName="cls" Text="A" CssClass="asptoollbl" /></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" class="auto-style9"></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center" colspan="3" class="auto-style9">
                                                    <asp:Label ID="Label15" runat="server" Text=": النوع" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td style="text-align: center">
                                                    <asp:RadioButton ID="RadioButton7" runat="server" GroupName="typ" Text="لغات" CssClass="asptoollbl" /></td>
                                                <td style="text-align: center" class="auto-style32">
                                                    <asp:RadioButton ID="RadioButton8" runat="server" GroupName="typ" Text="عربي" CssClass="asptoollbl" /></td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:Label ID="Label16" runat="server" BackColor="White" CssClass="asptoollbl" ForeColor="Red" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                                <td style="text-align: center" colspan="2">
                                                    <asp:Button ID="Button1" runat="server" Text="ادخال" OnClick="Button1_Click" CssClass="asptoolbutton" Width="97px" />
                                                    <asp:Button ID="Button4" runat="server" Text="الغاء" OnClick="Button4_Click" Visible="False" CssClass="asptoolbutton" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;
                                                      <asp:Button ID="Button2" runat="server" Text="تأكيد" OnClick="Button2_Click" Visible="False" CssClass="asptoolbutton" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T3" TabStyle-Font-Size="Large" Text=" Student data confirm">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl4" runat="server">
                                        <div class="dxm-rtl">
                                            <asp:GridView ID="gridaddstudent" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="num" HeaderText="Number" />
                                                    <asp:BoundField DataField="id" HeaderText="ID" />
                                                    <asp:BoundField DataField="nm" HeaderText="Name" />
                                                    <asp:BoundField DataField="gr" HeaderText="Grade" />
                                                    <asp:BoundField DataField="lvl" HeaderText="Level" />
                                                    <asp:BoundField DataField="cl" HeaderText="Class" />
                                                    <asp:BoundField DataField="sp" HeaderText="Student Phone" />
                                                    <asp:BoundField DataField="pp" HeaderText="Parent Phone" />
                                                    <asp:BoundField DataField="ty" HeaderText="Type" />
                                                    <asp:BoundField DataField="ps" HeaderText="Password" />
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnadd" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="add" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="Add" Width="50px" />
                                                            <asp:Button ID="btndel" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="del" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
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
                                        </div>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T13" TabStyle-Font-Size="Large" Text=" Booking student confirm">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl12" runat="server">
                                        <table style="width: 100%; background-color: #E1F0FF;" class="asptool">
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList20" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="DropDownList20_SelectedIndexChanged">
                                                        <asp:ListItem>Select stage</asp:ListItem>
                                                        <asp:ListItem>ابتدائي</asp:ListItem>
                                                        <asp:ListItem>اعدادي</asp:ListItem>
                                                        <asp:ListItem>ثانوي</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList23" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList23_SelectedIndexChanged" Visible="False">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList21" runat="server" CssClass="asptooldropdown" Visible="False" AutoPostBack="True" OnSelectedIndexChanged="DropDownList21_SelectedIndexChanged">
                                                        <asp:ListItem>Select type</asp:ListItem>
                                                        <asp:ListItem>لغات</asp:ListItem>
                                                        <asp:ListItem>عربي</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList22" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList22_SelectedIndexChanged">
                                                        <asp:ListItem>Salact class</asp:ListItem>
                                                        <asp:ListItem>A</asp:ListItem>
                                                        <asp:ListItem>B</asp:ListItem>
                                                        <asp:ListItem>C</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                        <div class="dxm-rtl">
                                            <asp:GridView ID="GridView23" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView23_RowCommand" Width="100%" Style="font-size: large">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="num" HeaderText="Number" />
                                                    <asp:BoundField DataField="id" HeaderText="ID" />
                                                    <asp:BoundField DataField="nm" HeaderText="Name" />
                                                    <asp:BoundField DataField="gr" HeaderText="Grade" />
                                                    <asp:BoundField DataField="lvl" HeaderText="Level" />
                                                    <asp:BoundField DataField="cl" HeaderText="Class" />
                                                    <asp:BoundField DataField="sp" HeaderText="Student Phone" />
                                                    <asp:BoundField DataField="pp" HeaderText="Parent Phone" />
                                                    <asp:BoundField DataField="ty" HeaderText="Type" />
                                                    <asp:BoundField DataField="ps" HeaderText="Password" />
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Button ID="btadd" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="add" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="Add" Width="50px" />
                                                            <asp:Button ID="btdel" runat="server" CommandArgument='<%# Eval("num") %>' CommandName="del" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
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
                                        </div>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T12" TabStyle-Font-Size="Large" Text="Edit student data">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl9" runat="server">
                                        <table style="border: thin groove #0057AE; width: 102%; height: 485px; background-color: #DFEFFF;" border="1" class="asptoollbl">
                                            <tr>
                                                <td colspan="2" style="text-align: right">ID : </td>
                                                <td>
                                                    <asp:TextBox ID="txteditid" runat="server" BorderStyle="Solid"></asp:TextBox></td>
                                                <td>
                                                    <asp:Button ID="btnshowedit" runat="server" Text="show" OnClick="btnshowedit_Click" CssClass="asptoolbutton" Width="96px" /></td>
                                            </tr>

                                            <tr>
                                                <td colspan="2" style="text-align: right">Name : </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txteditname" runat="server" BorderStyle="Solid"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">parent phone : </td>
                                                <td class="auto-style24">
                                                    <asp:TextBox ID="txteditpp" runat="server" BorderStyle="Solid" Style="margin-right: 55px"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">student phone : </td>
                                                <td class="auto-style24">
                                                    <asp:TextBox ID="txteditsp" runat="server" BorderStyle="Solid"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">student phone : </td>
                                                <td class="auto-style24">
                                                    <asp:Button ID="btneditsave" CssClass="asptoolbutton" runat="server" Text="save" OnClick="btneditsave_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T9" TabStyle-Font-Size="Large" Text="Delete student">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="border: thin groove #000080; width: 100%; background-color: #DDEEFF; height: 483px;" class="asptoollbl" id="del" runat="server" visible="true">
                                            <tr>
                                                <td class="auto-style35">
                                                    <asp:TextBox ID="TextBox11" runat="server" Width="75px" TextMode="Number" CssClass="asptooltext">0</asp:TextBox></td>
                                                <td>
                                                    <asp:Label ID="Label18" runat="server" Text=" : الشهور المستحقه" CssClass="asptoollbl"></asp:Label></td>
                                                <td style="text-align: right" class="auto-style11">
                                                    <asp:TextBox ID="TextBox12" runat="server" Width="200px" OnTextChanged="TextBox12_TextChanged" CssClass="asptooltext" AutoPostBack="True" MaxLength="5"></asp:TextBox></td>
                                                <td class="auto-style11">
                                                    <asp:Label ID="Label17" runat="server" Text=" : ID" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style35"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="text-align: right" class="asptoollbl">
                                                    <asp:TextBox ID="TextBox13" runat="server" Width="400px" ReadOnly="True" CssClass="asptooltext"></asp:TextBox></td>
                                                <td>
                                                    <asp:Label ID="Label19" runat="server" Text=" : الاسم" CssClass="asptoollbl"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="text-align: right" class="asptoollbl">
                                                    <asp:TextBox runat="server" AutoPostBack="True" CssClass="asptooltext" Width="100%" ID="TextBox18" OnTextChanged="TextBox12_TextChanged" Height="62px" TextMode="MultiLine"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label42" runat="server" Text=" : سبب الرحيل" CssClass="asptoollbl"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" class="asptoollbl">
                                                    <asp:CheckBox ID="CheckBox5" runat="server" Text="حذف من قاعده البيانات" CssClass="asptoollbl" />
                                                </td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" class="asptoollbl">
                                                    <asp:CheckBox ID="CheckBox104" runat="server" CssClass="asptoollbl" Text="عرض الراحلين" OnCheckedChanged="CheckBox104_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style30" style="background-color: #FFFFFF;">
                                                    <asp:Label ID="Label20" runat="server" BackColor="White" CssClass="asptoollbl" ForeColor="Red" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                                <td colspan="3" style="background-color: #FFFFFF;" class="auto-style31">
                                                    <asp:Button ID="Button5" runat="server" Text="الغاء" OnClick="Button5_Click" CssClass="BTN" Visible="False" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                      <asp:Button ID="Button6" runat="server" Text="تأكيد" OnClick="Button6_Click" CssClass="BTN" Visible="False" />
                                                    <asp:Button ID="Button7" runat="server" Text="حذف" OnClick="Button7_Click" CssClass="BTN" />
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="GridView14" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="ID">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="nm" HeaderText="Name">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="lvl" HeaderText="Reason">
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
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T20" TabStyle-Font-Size="Large" Text="Tasks distributions">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="width: 102%; background-color: #E1F0FF; height: 157px; text-align: center" class="asptool">
                                            <tr>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton9" runat="server" Text="New group" GroupName="gr" AutoPostBack="True" OnCheckedChanged="RadioButton9_CheckedChanged" /></td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton16" runat="server" AutoPostBack="True" GroupName="gr" OnCheckedChanged="RadioButton16_CheckedChanged" Text="Close group" />
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton12" runat="server" AutoPostBack="True" GroupName="gr" Text="Edit dates" OnCheckedChanged="RadioButton12_CheckedChanged1" />
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton15" runat="server" AutoPostBack="True" GroupName="gr" Text="Change guide" OnCheckedChanged="RadioButton15_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr class="asptool" id="tredt" runat="server" visible="false">
                                                <td>
                                                    <asp:RadioButton ID="RadioButton17" runat="server" Text="Change day" GroupName="gmr" AutoPostBack="True" OnCheckedChanged="RadioButton17_CheckedChanged" /></td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton18" runat="server" AutoPostBack="True" GroupName="gmr" OnCheckedChanged="RadioButton18_CheckedChanged" Text="Change start time" />
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton19" runat="server" AutoPostBack="True" GroupName="gmr" Text="Change end time" OnCheckedChanged="RadioButton19_CheckedChanged" />
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="RadioButton20" runat="server" AutoPostBack="True" GroupName="gmr" Text="Change date" OnCheckedChanged="RadioButton20_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList8" runat="server" AutoPostBack="True" Visible="False" OnSelectedIndexChanged="DropDownList8_SelectedIndexChanged" CssClass="asptooldropdown"></asp:DropDownList>

                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList9" runat="server" Visible="False" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList9_SelectedIndexChanged"></asp:DropDownList></td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList17" runat="server" AutoPostBack="True" CssClass="asptooldropdown" Visible="False" OnSelectedIndexChanged="DropDownList17_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList14" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList14_SelectedIndexChanged" Visible="False">
                                                        <asp:ListItem>Select day</asp:ListItem>
                                                        <asp:ListItem>Saturday</asp:ListItem>
                                                        <asp:ListItem>Sunday</asp:ListItem>
                                                        <asp:ListItem>Monday</asp:ListItem>
                                                        <asp:ListItem>Tuesday</asp:ListItem>
                                                        <asp:ListItem>Wednesday</asp:ListItem>
                                                        <asp:ListItem>Thursday</asp:ListItem>
                                                        <asp:ListItem>Friday</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="Label49" runat="server" ForeColor="Red" Font-Bold="True"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="auto-style11" runat="server" id="trdt" visible="false">
                                                <td>
                                                    <asp:Label ID="Label52" runat="server" Text="Hall"></asp:Label>
                                                    <asp:TextBox ID="TextBox26" runat="server" TextMode="Number" Width="52px" CssClass="asptooltext"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:Label ID="Label50" runat="server" Text="Begin at :"></asp:Label>
                                                    <asp:TextBox ID="TextBox24" runat="server" TextMode="Time" CssClass="asptooltext" Width="149px"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label51" runat="server" Text="End at :"></asp:Label>
                                                    <asp:TextBox ID="TextBox25" runat="server" TextMode="Time" Width="121px" CssClass="asptooltext"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button19" runat="server" Text="Add" CssClass="asptoolbutton" OnClick="Button19_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView19" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView19_RowCommand" Width="100%" Style="font-size: large" Height="196px">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="rnk" HeaderText="rnk">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ID" HeaderText="Group ID">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="nm" HeaderText="Day">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="lvl" HeaderText="Starting time">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="cs" HeaderText="End time">
                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="del">
                                                        <ItemTemplate>
                                                            <asp:Button ID="btndell" runat="server" CommandArgument='<%# Eval("rnk") %>' CommandName="dell" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="del" Width="50px" />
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
                                        </div>
                                        <table style="width: 100%; background-color: #E8F3FF; text-align: center">
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Button ID="Button8" runat="server" Text="Save" CssClass="asptoolbutton" OnClick="Button8_Click" Width="81px" Visible="False" /></td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T14" TabStyle-Font-Size="Large" Text="Guide attendence">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="border: thin groove #000080; width: 100%; height: 66px; background-color: #E6F2FF;" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style26" style="text-align: center">
                                                    <asp:CheckBox ID="CheckBox10" runat="server" OnCheckedChanged="CheckBox10_CheckedChanged" Text="Edite previous days" AutoPostBack="true" />
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Calendar ID="Calendar1" runat="server" FirstDayOfWeek="Saturday" Visible="False" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Width="220px" OnSelectionChanged="Calendar1_SelectionChanged">
                                                        <DayHeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                        <DayStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                        <OtherMonthDayStyle ForeColor="#999999" />
                                                        <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                        <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                        <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                        <TodayDayStyle BorderStyle="Solid" ForeColor="White" BackColor="#99CCCC" />
                                                        <WeekendDayStyle BackColor="#CCCCFF" />
                                                    </asp:Calendar>
                                                </td>
                                            </tr>
                                        </table>
                                        <table style="border: thin groove #000080; width: 100%; height: 139px; background-color: #D2E9FF;" class="asptoollbl">
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:CheckBox ID="CheckBox6" runat="server" Text="Attendenc edit" OnCheckedChanged="CheckBox6_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:CheckBox ID="CheckBox7" runat="server" Text="Departure edit" OnCheckedChanged="CheckBox7_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                                <td style="text-align: center" class="auto-style25">
                                                    <asp:CheckBox ID="CheckBox8" runat="server" Text="Day time edit" OnCheckedChanged="CheckBox8_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:CheckBox ID="CheckBox9" runat="server" Text="Departuer canceled" OnCheckedChanged="CheckBox9_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                            </tr>
                                            <tr class="auto-style6" runat="server" id="edt" visible="false" style="text-align: center">
                                                <td>
                                                    <asp:Label ID="Label33" runat="server" Text="Guide ID"></asp:Label>
                                                    <asp:DropDownList ID="DropDownList7" runat="server" Height="25px" Width="137px" OnSelectedIndexChanged="DropDownList7_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label34" runat="server" Text="Label"></asp:Label></td>
                                                <td style="text-align: left">
                                                    <asp:TextBox ID="TextBox15" runat="server" TextMode="Time"></asp:TextBox>
                                                    <asp:TextBox ID="TextBox16" runat="server" MaxLength="4" Width="40px"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button17" runat="server" CssClass="asptoolbutton" OnClick="Button17_Click" Text="Save" Width="98px" />
                                                </td>
                                            </tr>
                                        </table>
                                        <div class="dxm-rtl">
                                            <asp:GridView ID="GridView6" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large" HorizontalAlign="Center">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="ID" />
                                                    <asp:BoundField DataField="nm" HeaderText="Name" />
                                                    <asp:BoundField DataField="at" HeaderText="Attendence" />
                                                    <asp:BoundField DataField="dp" HeaderText="Departure" />
                                                    <asp:BoundField DataField="dt" HeaderText="Day time" />
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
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
                            <dx:TabPage Name="T15" TabStyle-Font-Size="Large" Text="Guides adminstration">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl10" runat="server">
                                        <table style="border: thin groove #000080; text-align: center; width: 100%; height: 153px; background-color: #E6F1FF;" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style27">
                                                    <asp:RadioButton ID="RadioButton10" runat="server" AutoPostBack="True" GroupName="tp" OnCheckedChanged="RadioButton10_CheckedChanged" Text="Select guide average" />
                                                </td>
                                                <td class="auto-style27"></td>
                                                <td class="auto-style27">
                                                    <asp:RadioButton ID="RadioButton11" runat="server" AutoPostBack="True" GroupName="tp" OnCheckedChanged="RadioButton11_CheckedChanged" Text="Select guide tasks" />
                                                </td>
                                                <td class="auto-style27">
                                                    <asp:DropDownList ID="DropDownList10" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList10_SelectedIndexChanged" Visible="False">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="month" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="taskdt" runat="server" Visible="False" ForeColor="#0099FF"></asp:Label>
                                                    <asp:Label ID="Label37" runat="server" Text="Label" Visible="False"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="taskdt0" runat="server" ForeColor="#0099FF" Visible="False"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="taskdt1" runat="server" ForeColor="#0099FF" Visible="False"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="taskdt2" runat="server" ForeColor="#0099FF" Visible="False"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Label ID="Label60" runat="server" ForeColor="#0099FF"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView13" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large" HorizontalAlign="Center">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="hw" HeaderText="HW entry">
                                                        <ControlStyle BackColor="#D5EAFF" BorderColor="#003871" />
                                                        <HeaderStyle BorderStyle="Groove" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" ForeColor="#0058B0" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="cl" HeaderText="CLass entry">
                                                        <ControlStyle BackColor="#D5EAFF" ForeColor="#002D59" Font-Bold="True" />
                                                        <HeaderStyle BorderStyle="Groove" Font-Bold="True" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" ForeColor="#002953" Font-Bold="True" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="hwav" HeaderText="H.W. review">
                                                        <ControlStyle BackColor="#DFEFFF" Font-Bold="True" ForeColor="#002851" />
                                                        <HeaderStyle BorderStyle="Groove" Font-Bold="True" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" Font-Bold="True" ForeColor="#00254A" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="clav" HeaderText="CL. review">
                                                        <ControlStyle BackColor="#DDEEFF" ForeColor="#004F9D" />
                                                        <HeaderStyle BorderStyle="Groove" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" ForeColor="#004488" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                        <div>
                                            <asp:GridView ID="GridView7" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large" HorizontalAlign="Center">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="gr" HeaderText="Group">
                                                        <HeaderStyle BorderColor="#001E3C" BorderStyle="Groove" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="hw" HeaderText="Home work">
                                                        <ControlStyle BackColor="#D5EAFF" BorderColor="#003871" />
                                                        <HeaderStyle BorderStyle="Groove" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" ForeColor="#0058B0" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="hwav" HeaderText="H.w. avrage">
                                                        <ControlStyle BackColor="#DFEFFF" Font-Bold="True" ForeColor="#002851" />
                                                        <HeaderStyle BorderStyle="Groove" Font-Bold="True" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" Font-Bold="True" ForeColor="#00254A" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="cl" HeaderText="CLass">
                                                        <ControlStyle BackColor="#DDEEFF" ForeColor="#004F9D" />
                                                        <HeaderStyle BorderStyle="Groove" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" ForeColor="#004488" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="clav" HeaderText="Cl. avrage">
                                                        <ControlStyle BackColor="#D5EAFF" Font-Bold="True" ForeColor="#002D59" />
                                                        <HeaderStyle BorderStyle="Groove" Font-Bold="True" />
                                                        <ItemStyle BorderColor="#00254A" BorderStyle="Groove" Font-Bold="True" ForeColor="#002953" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                        <div>
                                            <asp:GridView ID="GridView8" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="gridaddstudent_RowCommand" Width="100%" Style="font-size: large" HorizontalAlign="Center">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="Guide ID" />
                                                    <asp:BoundField DataField="hw" HeaderText="Previous H.W." />
                                                    <asp:BoundField DataField="cl" HeaderText="Class" />
                                                    <asp:BoundField DataField="ls" HeaderText="Lesson" />
                                                    <asp:BoundField DataField="nhw" HeaderText="Next H.W." />
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                        <table style="border: thin groove #003366; width: 100%; height: 53px; background-color: #D9ECFF;" class="asptoollbl">
                                            <tr class="asptoollbl" runat="server" id="editee" visible="false">
                                                <td>
                                                    <asp:Label ID="Label35" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label36" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label39" runat="server" Visible="False"></asp:Label>
                                                    <asp:CheckBox ID="CheckBox11" runat="server" Font-Bold="True" ForeColor="#002448" OnCheckedChanged="CheckBox11_CheckedChanged" Text="Technical evaluation" AutoPostBack="true" />
                                                    <div>
                                                        <asp:GridView ID="GridView9" runat="server" AutoGenerateColumns="False" BorderStyle="None" CellPadding="4" CssClass="asptool" ForeColor="#333333" HorizontalAlign="Center" OnRowCommand="GridView1_RowCommand" Width="100%">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="gr" HeaderText="Technical Topics" />
                                                                <asp:TemplateField HeaderText="Select">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="CheckBox101" runat="server" Font-Size="XX-Large" Text=" " />
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="sd" HeaderText="Session adminsration" />
                                                                <asp:TemplateField HeaderText="Select">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="CheckBox102" runat="server" Font-Size="XX-Large" Text=" " />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="ow" HeaderText="Office work" />
                                                                <asp:TemplateField HeaderText="Select">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="CheckBox103" runat="server" Font-Size="XX-Large" Text=" " />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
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
                                                    <asp:Label ID="Label38" runat="server" Visible="False"></asp:Label>
                                                    <asp:CheckBox ID="CheckBox105" runat="server" OnCheckedChanged="CheckBox105_CheckedChanged" Text="View " AutoPostBack="true" Visible="False" />

                                                    <asp:DropDownList ID="DropDownList11" runat="server" Visible="False" CssClass="asptoollbl">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView12" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnRowCommand="gridaddstudent_RowCommand" Style="font-size: large" Width="100%">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" />
                                                    <asp:BoundField DataField="te" HeaderText="Technical " />
                                                    <asp:BoundField DataField="ca" HeaderText="class adminstration" />
                                                    <asp:BoundField DataField="ow" HeaderText="Office work" />
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" BorderStyle="Solid" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>

                                        <table class="asptoollbl" style="width: 100%; background-color: #E8F3FF;" runat="server" id="zee" visible="false">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label40" runat="server" Text="Notes for guide: "></asp:Label>

                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TextBox17" runat="server" Height="105px" Width="420px" TextMode="MultiLine"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:Button ID="Button11" runat="server" CssClass="asptoolbutton" OnClick="Button11_Click" Text="Save " Visible="False" Width="78px" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                            <dx:TabPage Name="T16" TabStyle-Font-Size="Large" Text="Guides review">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <div>
                                            <asp:GridView ID="GridView10" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnRowCommand="gridaddstudent_RowCommand" Style="font-size: large" Width="100%">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="Guide ID" />
                                                    <asp:BoundField DataField="te" HeaderText="Technical " />
                                                    <asp:BoundField DataField="ca" HeaderText="class adminstration" />
                                                    <asp:BoundField DataField="ow" HeaderText="Office work" />
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" BorderStyle="Solid" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                        <table style="width: 100%">
                                            <tr>
                                                <td class="asptoollbl">
                                                    <asp:Label ID="Label41" runat="server" Text="Guide Notes :" CssClass="asptoollbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="DropDownList12" runat="server" OnSelectedIndexChanged="DropDownList12_SelectedIndexChanged" AutoPostBack="true" CssClass="asptoollbl">
                                                    </asp:DropDownList>
                                                </td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView11" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnRowCommand="gridaddstudent_RowCommand" Style="font-size: large" Width="100%">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="Rank" />
                                                    <asp:BoundField DataField="te" HeaderText="Notes" />
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" BorderStyle="Solid" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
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

                            <dx:TabPage Name="T19" TabStyle-Font-Size="Large" Text="Monthly reports">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <table style="width: 100%; height: 56px; background-color: #DDEEFF;">
                                            <tr>
                                                <td style="text-align: right">

                                                    <asp:Label ID="Label48" runat="server" CssClass="asptoollbl" Text="Select month :"></asp:Label>

                                                </td>
                                                <td style="text-align: left">

                                                    <asp:DropDownList ID="DropDownList13" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList13_SelectedIndexChanged">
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
                                        <div>
                                            <asp:GridView ID="GridView17" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnRowCommand="gridaddstudent_RowCommand" Style="font-size: large" Width="100%">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="Guide ID">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="te" HeaderText="Technical">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="cl" HeaderText="Class adminstration">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ow" HeaderText="Office work">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="at" HeaderText="Attendence">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="tot" HeaderText="Total perfomance">
                                                        <ControlStyle BorderStyle="Solid" />
                                                        <FooterStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <HeaderStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle BorderStyle="Solid" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <HeaderStyle BackColor="#507CD1" BorderStyle="Solid" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center" VerticalAlign="Middle" />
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

                            <dx:TabPage Name="T5" TabStyle-Font-Size="Large" Text="Payment">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl6" runat="server">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td colspan="3" style="text-align: center; background-color: #ECFAFF;" class="asptool">
                                                    <asp:CheckBox ID="chfeespicial" runat="server" AutoPostBack="True" OnCheckedChanged="chfeespicial_CheckedChanged" Text="Spicial Fees" />
                                                    <asp:ListBox ID="liststfeday" runat="server" Visible="false"></asp:ListBox>
                                                    <asp:ListBox ID="listmonthfees" runat="server" Visible="false"></asp:ListBox>
                                                    <asp:Label ID="lblfeesvalues" runat="server" Visible="False"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trspicial1" runat="server" visible="false">
                                                <td style="background-color: #E6F9FF"><span class="auto-style8">Value</span> :
                                                      <asp:TextBox ID="txtspicialvalue" runat="server"></asp:TextBox>
                                                </td>
                                                <td colspan="2" style="background-color: #E8FAFF"></td>
                                            </tr>
                                            <tr id="trspicial2" runat="server" visible="false">
                                                <td style="background-color: #E8FAFF">
                                                    <asp:Label ID="Label3" runat="server" CssClass="auto-style8" Text="Info"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtfeespicial" runat="server" CssClass="auto-style8" Height="120px" TextMode="MultiLine" Width="100%"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr id="trspicial3" runat="server" visible="false">
                                                <td colspan="2" style="background-color: #E8FAFF">
                                                    <asp:Label ID="lblspicialfeeerror" runat="server" BackColor="Red" CssClass="auto-style8"></asp:Label>
                                                </td>
                                                <td style="text-align: right; background-color: #E1F8FF;" class="asptool">
                                                    <asp:Button ID="btnspicialpaycancel" runat="server" CssClass="BTN" Text="Cancel" Visible="False" OnClick="btnspicialpaycancel_Click" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeespicialpay" runat="server" CssClass="BTN" Text="pay" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeespicialconfirm" runat="server" CssClass="BTN" OnClick="btnfeespicialconfirm_Click" Text="confirm" />
                                                </td>
                                            </tr>
                                            <tr id="trfeemain1" runat="server">
                                                <td style="background-color: #E6F9FF"><span class="auto-style8">ID</span> :
                                                      <asp:TextBox ID="txtfeeid" runat="server" AutoPostBack="True" CssClass="auto-style8" OnTextChanged="txtfeeid_TextChanged"></asp:TextBox>
                                                </td>
                                                <td colspan="2" style="background-color: #EAFAFF"><span class="auto-style8">Name</span> :
                                                      <asp:Label ID="lblfeename" runat="server" CssClass="auto-style8"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trfeemain2" runat="server" class="dxm-rtl">
                                                <td style="background-color: #ECFBFF">
                                                    <asp:Label ID="Label5" runat="server" CssClass="auto-style8" Text="Value :"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td style="background-color: #EAFAFF">
                                                                <asp:TextBox ID="txtfeevalue" runat="server" CssClass="auto-style8" Enabled="False"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="asptool" style="background-color: #DFF8FF">
                                                                <asp:ListBox ID="lsfeevalues" runat="server" AutoPostBack="True" CssClass="auto-style8" Height="220px" OnSelectedIndexChanged="lsfeevalues_SelectedIndexChanged" Width="150px" Visible="False"></asp:ListBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr id="trfeemain3" runat="server">
                                                <td colspan="2" style="text-align: left; background-color: #E8FAFF;">
                                                    <asp:Label ID="lblfeeerror" runat="server" BackColor="Red" CssClass="auto-style8"></asp:Label>
                                                </td>
                                                <td style="text-align: right; background-color: #E8FAFF;">
                                                    <asp:Button ID="btnfeepaycancel" runat="server" CssClass="BTN" Text="Cancel" Visible="False" OnClick="btnfeepaycancel_Click" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeeconfirm1" runat="server" CssClass="BTN" OnClick="btnfeeconfirm1_Click" Text="Confirm" Visible="False" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeepay1" runat="server" CssClass="BTN" OnClick="btnfeepay1_Click" Text="Pay" Visible="False" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeeconfirm2" runat="server" CssClass="BTN" OnClick="btnfeeconfirm2_Click" Text="Confirm" Visible="False" />
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="btnfeepay2" runat="server" CssClass="BTN" OnClick="btnfeepay2_Click" Text="Other pay" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView25" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="gr" HeaderText="Group ID" />
                                                    <asp:BoundField DataField="vl" HeaderText="Value" />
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
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T6" TabStyle-Font-Size="Large" Text="Daily Payment review">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <div>
                                            <asp:GridView ID="GVdalyfees" Width="100%" runat="server" CellPadding="4" Style="font-size: large" ForeColor="#333333" GridLines="None" RowStyle-HorizontalAlign="Center" RowStyle-VerticalAlign="Middle">
                                                <AlternatingRowStyle BackColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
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
                                        <table style="width: 100%; font-size: larger; background-color: #E6F2FF; text-align: center; height: 183px;" class="asptoollbl">

                                            <tr>
                                                <td class="auto-style36"><span class="asptool">
                                                    <asp:Label ID="Label46" runat="server" Text="Total daily income :"></asp:Label>
                                                </span></td>
                                                <td>
                                                    <asp:TextBox ID="txttotalfees" Enabled="false" runat="server" Style="font-size: large" CssClass="asptooltext" ReadOnly="True"></asp:TextBox></td>

                                            </tr>

                                            <tr>
                                                <td class="auto-style36"><span class="asptool">
                                                    <asp:Label ID="Label45" runat="server" Text="Total daily outcome :" Visible="False"></asp:Label>
                                                </span></td>
                                                <td>
                                                    <asp:TextBox ID="TextBox22" Enabled="false" runat="server" Style="font-size: large" CssClass="asptooltext" ReadOnly="True" Visible="False"></asp:TextBox></td>

                                            </tr>

                                            <tr>
                                                <td class="auto-style36"><span class="asptool">
                                                    <asp:Label ID="Label44" runat="server" Text="Net Value :" Visible="False"></asp:Label>
                                                </span></td>
                                                <td>
                                                    <asp:TextBox ID="TextBox23" Enabled="false" runat="server" Style="font-size: large" CssClass="asptooltext" ReadOnly="True" Visible="False" ForeColor="Red"></asp:TextBox></td>

                                            </tr>
                                        </table>
                                        <table style="width: 100%; background-color: #DDEEFF; height: 155px; text-align: center;" class="asptoollbl">
                                            <tr>
                                                <td class="auto-style37">
                                                    <asp:DropDownList ID="DropDownList24" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="DropDownList24_SelectedIndexChanged">
                                                        <asp:ListItem>Select type</asp:ListItem>
                                                    <asp:ListItem>Import</asp:ListItem>
                                                    <asp:ListItem>Export</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style37">
                                                    <asp:DropDownList ID="DropDownList15" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList15_SelectedIndexChanged" Visible="False">
                                                        <asp:ListItem>Select type</asp:ListItem>
                                                        <asp:ListItem>expenditure</asp:ListItem>
                                                        <asp:ListItem>Salary</asp:ListItem>
                                                        <asp:ListItem>Fees</asp:ListItem>
                                                        <asp:ListItem>Service price</asp:ListItem>
                                                        <asp:ListItem>debt</asp:ListItem>
                                                        <asp:ListItem>credit</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style37">
                                                    <asp:DropDownList ID="DropDownList16" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList16_SelectedIndexChanged" Visible="False">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style37">
                                                    &nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="TextBox27" runat="server" Visible="False"></asp:TextBox>
                                                </td><td rowspan="2">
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
                                                </td><td></td><td rowspan="2">
                                                <asp:Button ID="Button24" runat="server" CssClass="asptoolbutton" Height="27px" OnClick="Button24_Click" Text="Add" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="TextBox33" runat="server" Visible="False"></asp:TextBox>
                                                </td><td></td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <br />
                                                    <asp:TextBox ID="TextBox19" runat="server" CssClass="asptooltext" Height="25px" TextMode="MultiLine" Visible="False" Width="172px"></asp:TextBox>
                                                </td>
                                                <td colspan="2">
                                                    <br />
                                                    <asp:TextBox ID="TextBox20" runat="server" CssClass="asptooltext" TextMode="Number" Width="87px" Visible="False" Height="26px"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button18" runat="server" CssClass="asptoolbutton" Text="Export" Visible="False" OnClick="Button18_Click" />
                                                    <asp:Label ID="Label47" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label43" runat="server" Text="Total value" Visible="False"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox21" runat="server" CssClass="asptooltext" ReadOnly="True" TextMode="Number" Width="98px" Visible="False"></asp:TextBox>
                                                </td>
                                                <td>
                                                     <asp:CheckBox ID="CheckBox107" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox107_CheckedChanged" Text="Monthly export" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="CheckBox12" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox12_CheckedChanged" Text="Monthly import" />
                                                </td><td>
                                                    <asp:DropDownList ID="DropDownList25" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList25_SelectedIndexChanged" Visible="False">
                                                    </asp:DropDownList>
                                                </td><td></td><td>
                                                <asp:DropDownList ID="DropDownList26" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList26_SelectedIndexChanged" Visible="False">
                                                </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                        <div>
                                            <asp:GridView ID="GridView16" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:BoundField DataField="rule" HeaderText="ID">
                                                        <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="value" HeaderText="Previous session">
                                                        <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ID" HeaderText="Mothly Avg">
                                                        <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="date" HeaderText="Total Avg">
                                                        <HeaderStyle Font-Bold="True" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <ItemStyle Font-Bold="False" Font-Size="Large" HorizontalAlign="Center" VerticalAlign="Middle" />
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

                            <dx:TabPage Name="T7" TabStyle-Font-Size="Large" Text="Payment history">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl>
                                        <table style="width: 100%; font-size: larger;">
                                            <tr>
                                                <td><span class="asptool">ID :</span>
                                                    <asp:TextBox ID="txtfeeidsearch" runat="server" MaxLength="5" Style="font-size: large"></asp:TextBox>
                                                    &nbsp;&nbsp;
                                                      <asp:Button ID="searchfees" runat="server" Text="search" OnClick="searchfees_Click" CssClass="BTN" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="gvstfees" Width="100%" runat="server" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4">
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
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T17" TabStyle-Font-Size="Large" Text="Debtors">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <table style="width: 100%">
                                            <tr>
                                                <td>
                                                    <asp:ListBox ID="listidds" runat="server" Visible="false"></asp:ListBox>
                                                    <asp:ListBox ID="liststfecheak" runat="server" Visible="false"></asp:ListBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="GridView15" Width="100%" runat="server" CellPadding="4" CssClass="asptoollbl" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="st" HeaderText="Student name" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="ph" HeaderText="Phone" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="sph" HeaderText="Student phone" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="mn" HeaderText="Months" ReadOnly="True" SortExpression="descending" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="vl" HeaderText="Debt value" ReadOnly="True" ItemStyle-HorizontalAlign="NotSet" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                                <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                                <ItemStyle Font-Size="Large" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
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
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>

                            <dx:TabPage Name="T10" TabStyle-Font-Size="Large" Text="download and upload">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl7" runat="server">
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                            <dx:TabPage Name="T24" TabStyle-Font-Size="Large" Text="Booking">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl11" runat="server">
                                        <table style="width: 100%; background-color: #DDEDFF; text-align: center; vertical-align: central; height: 375px; font-family: 'Times New Roman', Times, serif; font-size: x-large;" class="asptool">
                                            <tr>
                                                <td class="auto-style40">
                                                    <asp:CheckBox ID="CheckBox109" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox109_CheckedChanged" Text="New student" CssClass="asptoollbl" />
                                                </td>
                                                <td class="auto-style40"></td>
                                                <td class="auto-style40"></td>
                                                <td class="auto-style40">
                                                    <asp:CheckBox ID="CheckBox110" runat="server" AutoPostBack="True" OnCheckedChanged="CheckBox110_CheckedChanged" Text="Show group" CssClass="asptoollbl" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style41"></td>
                                                <td class="auto-style41"></td>
                                                <td class="auto-style41"></td>
                                                <td class="auto-style41"></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style42">
                                                    <asp:DropDownList ID="DropDownList18" runat="server" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList18_SelectedIndexChanged" AutoPostBack="True" Visible="False">
                                                        <asp:ListItem>Select stage</asp:ListItem>
                                                        <asp:ListItem>Primary</asp:ListItem>
                                                        <asp:ListItem>Prepratory</asp:ListItem>
                                                        <asp:ListItem>Secondary</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style42">
                                                    <asp:DropDownList ID="DropDownList19" runat="server" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList19_SelectedIndexChanged" Visible="False" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style42"></td>
                                                <td class="auto-style42">
                                                    <asp:CheckBox ID="CheckBox108" runat="server" Text="General" Visible="False" CssClass="asptoollbl" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style43">
                                                    <asp:Button ID="Button22" runat="server" BackColor="#33CCFF" CssClass="asptoolbutton" Visible="False" Width="84px" OnClick="Button22_Click" />
                                                </td>
                                                <td class="auto-style43">
                                                    <asp:Button ID="Button20" runat="server" BackColor="Yellow" CssClass="asptoolbutton" Visible="False" Width="84px" OnClick="Button20_Click" />
                                                </td>
                                                <td class="auto-style43"></td>
                                                <td class="auto-style43">
                                                    <asp:Button ID="Button21" runat="server" BackColor="#33CC33" CssClass="asptoolbutton" Visible="False" Width="84px" OnClick="Button21_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label61" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label62" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label63" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label64" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="Label65" runat="server" Visible="False"></asp:Label>
                                                </td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="GridView22" Width="100%" runat="server" CellPadding="4" CssClass="asptoollbl" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="nm" HeaderText="Name" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ev" HeaderText="Evaluation" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="in" HeaderText="Periodic exam" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="tot" HeaderText="Total" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rt" HeaderText="Rate" ReadOnly="True" SortExpression="descending" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#6600CC" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#7400E8" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#962DFF" />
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
                                        <asp:GridView ID="GridView18" Width="100%" runat="server" CellPadding="4" CssClass="asptoollbl" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="Group id" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="dy" HeaderText="Day" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="in" HeaderText="IN" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F9F9F9" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="out" HeaderText="Out" ReadOnly="True" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#F2F2F2" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#000099" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#88C4FF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rdy" HeaderText="Ramadan day" ReadOnly="True" SortExpression="descending" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#6600CC" />
                                                    <ItemStyle Font-Size="Medium" ForeColor="#7400E8" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#962DFF" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rin" HeaderText="Ramadan IN" ReadOnly="True" ItemStyle-HorizontalAlign="NotSet" HeaderStyle-BorderStyle="Solid" HeaderStyle-ForeColor="#000099">
                                                    <HeaderStyle Font-Size="X-Large" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#6600CC" />
                                                    <ItemStyle Font-Size="Large" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" BorderStyle="Solid" BorderColor="#6600CC" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="rout" HeaderText="Ramadan OUT">
                                                    <HeaderStyle BorderColor="#6600CC" BorderStyle="Solid" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle BorderColor="#9900FF" BorderStyle="Solid" ForeColor="#6600CC" HorizontalAlign="Center" VerticalAlign="Middle" />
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
                                        <table style="width: 100%; background-color: #D9ECFF; text-align: center; height: 174px;" class="auto-style30" id="add" runat="server" visible="false">
                                            <tr>
                                                <td class="auto-style38">
                                                    <asp:Button ID="Button9" CssClass="asptoolbutton" runat="server" Text="بحث" OnClick="Button9_Click" /></td>
                                                <td class="auto-style38">
                                                    <asp:TextBox ID="TextBox31" runat="server" Width="307px" Height="25px" CssClass="auto-style30"></asp:TextBox>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label67" runat="server" Text="ID"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style38">&nbsp;</td>
                                                <td class="auto-style38">
                                                    <asp:TextBox ID="TextBox28" runat="server" MaxLength="100000" Width="307px" Height="25px" CssClass="auto-style30"></asp:TextBox>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label66" runat="server" Text=":الاســـم باللغه العربيه "></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style38">&nbsp;</td>
                                                <td class="auto-style38">
                                                    <asp:TextBox ID="TextBox29" runat="server" Width="307px" Height="25px" MaxLength="11" TextMode="Number" CssClass="auto-style30"></asp:TextBox>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label57" runat="server" Text=":رقــم تليفون ولـــى الأمر"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style38">&nbsp;</td>
                                                <td class="auto-style38">
                                                    <asp:TextBox ID="TextBox30" runat="server" Width="307px" Height="25px" MaxLength="11" TextMode="Number" CssClass="auto-style30"></asp:TextBox>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label58" runat="server" Text=":رقــم تليفون الطالب"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style38">&nbsp;</td>
                                                <td class="auto-style38">
                                                    <asp:TextBox ID="TextBox32" runat="server" Width="307px" Height="25px" TextMode="Number" CssClass="auto-style30"></asp:TextBox>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label68" runat="server" Text="درجة امتحان تحديد المستوى"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style38">
                                                    <asp:Label ID="Label59" runat="server"></asp:Label>
                                                </td>
                                                <td class="auto-style38">
                                                    <asp:Button ID="Button23" runat="server" CssClass="asptoolbutton" OnClick="Button23_Click" Text="Save date" Width="183px" />
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                            <dx:TabPage Name="T4" TabStyle-Font-Size="Large" Text="Profile">
                                <TabStyle Font-Size="Large">
                                </TabStyle>
                                <ContentCollection>
                                    <dx:ContentControl ID="ContentControl5" runat="server">
                                        <table style="border: thin groove #000080; width: 92%; height: 302px; background-color: #DFEFFF;" border="0" class="asptoollbl">
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label4" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="Old Password :"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TextBox6" runat="server" CssClass="asptooltext" Font-Size="Large" OnTextChanged="TextBox6_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">
                                                    <asp:Label ID="Label8" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large" Text="New PassWord :" Visible="False"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TextBox7" runat="server" AutoPostBack="True" CssClass="asptooltext" Font-Size="Large" OnTextChanged="TextBox7_TextChanged" Visible="False"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:Button ID="Button10" runat="server" CssClass="asptoolbutton" OnClick="Button10_Click1" Text="Edit" Width="123px" Visible="False" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label9" runat="server" Font-Bold="True" Font-Names="Times New Roman" Font-Size="Large"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:Button ID="Button13" runat="server" CssClass="asptoolbutton" OnClick="Button13_Click" Text="تسجيل خروج" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                        </TabPages>
                    </dx:ASPxPageControl>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ASPxPageControl1" EventName="ActiveTabChanged" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
