<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="studentprofile.aspx.cs" Inherits="HorizonScore.studentprofile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" type="text/css" />
    <link rel="stylesheet" href="styles/navegator.css" type="text/css" />
    <link rel="stylesheet" href="styles/cubestyle.css" type="text/css" />
    <title>Horizon Acadmy</title>
    <style type="text/css">
        .btnmrg {
            margin: 5px;
            width: 70px;
        }

        .sliderss {
            width: 100%;
            height: 600px;
            overflow: hidden;
            overflow-y: scroll;
        }

        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        :root {
            --cb: #a2fcff;
            --cid: #067d73;
            --ctx: #171b83;
            --cdark: #050505;
        }

        .divbody {
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 50px;
            width: 100%;
            background: var(--cb);
        }

        .navegator {
            background: #FFF;
            width: 460px;
            height: 70px;
            position: relative;
            display: flex;
            justify-content: center;
            align-items: center;
            border-radius: 10px;
        }

            .navegator ul {
                display: flex;
                width: 500px;
                justify-content: center;
                align-items: center;
                text-align: center;
            }

                .navegator ul li {
                    position: relative;
                    list-style: none;
                    width: 80px;
                    height: 80px;
                    margin-right: 4px;
                    margin-left: 4px;
                }

                    .navegator ul li a {
                        position: relative;
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        text-align: center;
                        flex-direction: column;
                        width: 100%;
                        font-weight: 500;
                    }

                        .navegator ul li a .icon1 {
                            position: relative;
                            display: block;
                            line-height: 70px;
                            justify-content: center;
                            align-items: center;
                            text-align: center;
                            transform: translateY(-25px);
                            border: solid 5px #fff;
                            border-radius: 50%;
                            width: 70px;
                            height: 70px;
                            background: url(datay/home_1.png);
                        }

                        .navegator ul li a .icon2 {
                            position: relative;
                            display: block;
                            line-height: 70px;
                            text-align: center;
                            justify-content: center;
                            align-items: center;
                            transform: translateY(-25px);
                            border: solid 5px #fff;
                            border-radius: 50%;
                            width: 70px;
                            height: 70px;
                            background: url(datay/profile_1.png);
                        }

                        .navegator ul li a .icon3 {
                            position: relative;
                            display: block;
                            line-height: 70px;
                            text-align: center;
                            justify-content: center;
                            align-items: center;
                            transform: translateY(-25px);
                            border: solid 5px #fff;
                            border-radius: 50%;
                            width: 70px;
                            height: 70px;
                            background: url(datay/revison_1.png);
                        }

                        .navegator ul li a .icon4 {
                            position: relative;
                            display: block;
                            line-height: 70px;
                            text-align: center;
                            justify-content: center;
                            align-items: center;
                            transform: translateY(-25px);
                            border: solid 5px #fff;
                            border-radius: 50%;
                            width: 70px;
                            height: 70px;
                            background: url(datay/recovery_1.png);
                        }

                        .navegator ul li a .icon5 {
                            position: relative;
                            display: block;
                            line-height: 70px;
                            text-align: center;
                            justify-content: center;
                            align-items: center;
                            transform: translateY(-25px);
                            border: solid 5px #fff;
                            border-radius: 50%;
                            width: 70px;
                            height: 70px;
                            background: url(datay/about_1.png);
                        }


                        .navegator ul li a .text {
                            position: absolute;
                            color: var(--ctx);
                            font-weight: 400;
                            font-size: 0.75em;
                            letter-spacing: 0.05em;
                            transform: translateY(20px);
                        }

        #tdprofile li {
            background-color: transparent;
        }

        .auto-style1 {
            direction: ltr;
        }

        .auto-style2 {
            width: 395px;
            height: 74px;
        }

        .auto-style3 {
            height: 44px;
        }

        .auto-style4 {
            height: 74px;
        }

        .auto-style5 {
            height: 84px;
        }

        .auto-style8 {
            height: 24px;
        }
        .auto-style9 {
            width: 395px;
        }
        .auto-style10 {
            height: 29px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server" class="asptoollbl" style="background-color: #E1F0FF">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="Panelhaed" runat="server" Font-Size="X-Large">
                    <table style="width: 100%;" dir="rtl">
                        <tr>
                            <td style="text-align: right"><span style="font-family: Andalus;">
                                <asp:Label ID="Label3" runat="server"></asp:Label></span>
                            </td>
                            <td style="text-align: left;">ID : 
                                <asp:Label ID="Label4" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <hr />

        <asp:Panel ID="Pdata" runat="server" Visible="false">
            <asp:Label ID="lblfid" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblsttype" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwmonth" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwnum" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblunits" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblclassentr" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblclassmonentr" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbllinklessmore" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbluts" runat="server" Text="N"></asp:Label>
            <asp:Label ID="Lbeqs" runat="server" Text="N"></asp:Label>
            <asp:Label ID="rec" runat="server" Text="N"></asp:Label>
            <asp:Label ID="tpyrv" runat="server" Font-Size="Larger" Visible="False"></asp:Label>
             <asp:Label ID="lbltme" runat="server" Text="N"></asp:Label>
             <asp:Label ID="lbltyp" runat="server" Text="N"></asp:Label>
             <asp:Label ID="lblmon" runat="server" Text="N"></asp:Label>
             <asp:Label ID="lbldte" runat="server" Text="N"></asp:Label>
             <asp:Label ID="lblout" runat="server" Text="N"></asp:Label>
            <%--lists--%>
            <asp:ListBox ID="lcrorect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lpath" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lwrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lunits" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lunits0" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lshwcorrect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lshwwrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lqpath" runat="server" Height="24px"></asp:ListBox>
        </asp:Panel>
        <asp:UpdatePanel ID="updatepanelall" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div runat="server" id="divbodynav" class="divbody" dir="rtl">
                    <div class="navegator">
                        <ul>
                            <li class="list active">
                                <a href="#">
                                    <asp:Button ID="btn_home" runat="server" CssClass="icon1" OnClick="btn_home_Click" />
                                    <span class="text">Home</span>
                                </a>
                            </li>
                            <li class="list">
                                <a href="#">
                                    <asp:Button ID="btn_profile" runat="server" CssClass="icon2" OnClick="btn_profile_Click" Style="right: 0px; top: 0px" />
                                    <span class="text">Profile</span>
                                </a>
                            </li>
                            <li class="list">
                                <a href="#">
                                    <asp:Button ID="btn_revision" runat="server" CssClass="icon3" OnClick="btn_revision_Click" Style="right: 0px; top: 1px" />
                                    <span class="text">Revison</span>
                                </a>
                            </li>
                            <li class="list">
                                <a href="#">
                                    <asp:Button ID="btn_recovery" runat="server" CssClass="icon4" OnClick="btn_recovery_Click" />
                                    <span class="text">Recovery</span>
                                </a>
                            </li>
                            <li class="list">
                                <a href="#">
                                    <asp:Button ID="btn_about" runat="server" CssClass="icon5" OnClick="btn_about_Click" />
                                    <span class="text">About</span>
                                </a>
                            </li>
                        </ul>
                    </div>
                </div>
                <table style="width: 100%; vertical-align: top">
                    <tr runat="server" id="tdrevision" visible="false">
                        <td>
                            <table style="width: 100%;">
                                <tr>
                                    <td runat="server" id="tdselectclass">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left" class="auto-style9">
                                                    <asp:CheckBox ID="CheckBox1" runat="server" Text="Exam type :  " OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="true" />

                                                </td>
                                                <td class="auto-style8">
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">
                                                    <asp:DropDownList ID="DropDownList4" runat="server" CssClass="asptooldropdown" Height="26px" Width="195px" Visible="false" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem>Select exam type</asp:ListItem>
                                                        <asp:ListItem>Test your self</asp:ListItem>
                                                        <asp:ListItem>Weekly exam</asp:ListItem>
                                                        <asp:ListItem>Monthly exam</asp:ListItem>
                                                        <asp:ListItem>Periodic exam</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DropDownList1" CssClass="asptooldropdown" Width="172px" runat="server" Height="40px" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style4">
                                                    <asp:DropDownList ID="DropDownList2" CssClass="asptooldropdown" Width="335px" runat="server" Height="50px" Visible="False" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="auto-style4">
                                                    <asp:DropDownList ID="DropDownList3" runat="server" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                <asp:CheckBox ID="CheckBox2" runat="server" OnCheckedChanged="CheckBox2_CheckedChanged" Text="Select lessons" Visible="False" AutoPostBack="true" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="text-align: center" class="auto-style5">
                                                    <asp:Label ID="Label101" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center" class="auto-style9">
                                                    
                                                   </td>
                                                 <td style="text-align:right">
                                                        <asp:Button ID="Button1" runat="server" Text="Start " CssClass="asptoolbutton" OnClick="Button1_Click" Visible="False" Width="123px" />
                                                  <asp:Button ID="Button12" runat="server" Text="Exam" CssClass="asptoolbutton" OnClick="Button12_Click" Visible="False" Width="123px" />
                                                       </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center" class="auto-style9">
                                                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" Visible="False" AutoPostBack="True">
                                                    </asp:CheckBoxList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="100%" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView1_RowCommand">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField HeaderText="Class number" DataField="cnum" />
                                                            <asp:BoundField HeaderText="Class Title" DataField="ctitle" />
                                                            <asp:TemplateField HeaderText="Download Home work">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnhw" runat="server" CommandName="dhw" Text="Download" CommandArgument='<%# Eval("cnum") %>'></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Download Summary">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnsam" runat="server" CommandName="dsam" Text="Download" CommandArgument='<%# Eval("cnum") %>'></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Download Examples">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnex" runat="server" CommandName="dex" Text="Download" CommandArgument='<%# Eval("cnum") %>'></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Enter Class">
                                                                <ItemTemplate>
                                                                    <asp:Button ID="btnenter" runat="server" CommandArgument='<%# Eval("cnum") %>' CommandName="btnenter" CssClass="asptoolbutton" Font-Bold="False" Font-Size="Medium" Height="29px" Text="Show" Width="60px" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <EditRowStyle BackColor="#2461BF" />
                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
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
                                        </table>

                                        <br />


                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%" id="tbloldhw" runat="server" visible="false">
                                            <tr>
                                                <td colspan="2" style="text-align: center" class="auto-style10">
                                                   
                                                        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="text-align: center" class="auto-style10">
                                                   
                                                        <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="#BF2600"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 73%; border: solid 4px #000000; vertical-align: top;">
                                                    <span style="font-size: x-large">Q</span><asp:Label ID="lblQnum" runat="server" Font-Size="Larger"></asp:Label>
                                                    <br />
                                                    <br />
                                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Data/sec_data2/Q14 1 C1.png" Width="100%" />
                                                    <br />
                                                    <br />
                                                    <br />
                                                    <table style="width: 100%; height: 303px;">
                                                        <tr>
                                                            <td class="auto-style3">
                                                                <div style="text-align: left">
                                                                    <asp:Label ID="lblresultcorect" runat="server" Font-Size="Larger"></asp:Label>
                                                                </div>
                                                            </td>
                                                            <td>
                                                                <div style="text-align: left">
                                                                    <asp:Label ID="lblresultrwong" runat="server" Font-Size="Larger"></asp:Label>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                                            <tr>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton1" runat="server" GroupName="ans" Text="a)" TextAlign="Left" OnCheckedChanged="RadioButton1_CheckedChanged"  AutoPostBack="true"/>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton2" runat="server" GroupName="ans" Text="b)" TextAlign="Left" OnCheckedChanged="RadioButton2_CheckedChanged" AutoPostBack="true" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton3" runat="server" GroupName="ans" Text="c)" TextAlign="Left" OnCheckedChanged="RadioButton3_CheckedChanged" AutoPostBack="true" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:RadioButton ID="RadioButton4" runat="server" GroupName="ans" Text="d)" TextAlign="Left" OnCheckedChanged="RadioButton4_CheckedChanged" AutoPostBack="true" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <br />
                                                    <table style="width:100%; height: 249px;">
                                    
                                                    </table>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td class="auto-style3">
                                                                <div style="text-align: left;">
                                                                    <asp:Button ID="Button4" runat="server" CssClass="asptoolbutton" Text="تم الحل" OnClick="Button4_Click" />
                                                                </div>
                                                            </td>
                                                            <td>
                                                                <div style="text-align: right">
                                                                    <asp:Button ID="Button3" runat="server" CssClass="asptoolbutton" Text="تخطي" OnClick="Button3_Click" Visible="False" Width="101px" />
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <br />
                                                                <asp:Label ID="lblresultnote" runat="server" Font-Size="Larger"></asp:Label>

                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <div style="text-align: right;" class="auto-style1">
                                                        <asp:Button ID="Button6" runat="server" Text="انهاء المراجعه" CssClass="asptoolbutton" OnClick="Button6_Click" Visible="False" />
                                                    </div>
                                                </td>
                                                <td style="text-align: center; border: solid 4px #000000; vertical-align: top;" runat="server" visible="false" id="tdclassbtn">
                                                    <asp:Button ID="btnQ1" runat="server" Text="Q 1" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ1_Click" />
                                                    <asp:Button ID="btnQ2" runat="server" Text="Q 2" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ2_Click" />
                                                    <asp:Button ID="btnQ3" runat="server" Text="Q 3" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ3_Click" />
                                                    <asp:Button ID="btnQ4" runat="server" Text="Q 4" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ4_Click" />
                                                    <asp:Button ID="btnQ5" runat="server" Text="Q 5" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ5_Click" />
                                                    <asp:Button ID="btnQ6" runat="server" Text="Q 6" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ6_Click" />
                                                    <asp:Button ID="btnQ7" runat="server" Text="Q 7" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ7_Click" />
                                                    <asp:Button ID="btnQ8" runat="server" Text="Q 8" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ8_Click" />
                                                    <asp:Button ID="btnQ9" runat="server" Text="Q 9" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ9_Click" />
                                                    <asp:Button ID="btnQ10" runat="server" Text="Q 10" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ10_Click" />
                                                    <asp:Button ID="btnQ11" runat="server" Text="Q 11" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ11_Click" />
                                                    <asp:Button ID="btnQ12" runat="server" Text="Q 12" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ12_Click" />
                                                    <asp:Button ID="btnQ13" runat="server" Text="Q 13" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ13_Click" />
                                                    <asp:Button ID="btnQ14" runat="server" Text="Q 14" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ14_Click" />
                                                    <asp:Button ID="btnQ15" runat="server" Text="Q 15" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ15_Click" />
                                                    <asp:Button ID="btnQ16" runat="server" Text="Q 16" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ16_Click" />
                                                    <asp:Button ID="btnQ17" runat="server" Text="Q 17" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ17_Click" />
                                                    <asp:Button ID="btnQ18" runat="server" Text="Q 18" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ18_Click" />
                                                    <asp:Button ID="btnQ19" runat="server" Text="Q 19" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ19_Click" />
                                                    <asp:Button ID="btnQ20" runat="server" Text="Q 20" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ20_Click" />
                                                    <asp:Button ID="btnQ21" runat="server" Text="Q 21" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ21_Click" />
                                                    <asp:Button ID="btnQ22" runat="server" Text="Q 22" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ22_Click" />
                                                    <asp:Button ID="btnQ23" runat="server" Text="Q 23" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ23_Click" />
                                                    <asp:Button ID="btnQ24" runat="server" Text="Q 24" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ24_Click" />
                                                    <asp:Button ID="btnQ25" runat="server" Text="Q 25" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ25_Click" />
                                                    <asp:Button ID="btnQ26" runat="server" Text="Q 26" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ26_Click" />
                                                    <asp:Button ID="btnQ27" runat="server" Text="Q 27" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ27_Click" />
                                                    <asp:Button ID="btnQ28" runat="server" Text="Q 28" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ28_Click" />
                                                    <asp:Button ID="btnQ29" runat="server" Text="Q 29" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ29_Click" />
                                                    <asp:Button ID="btnQ30" runat="server" Text="Q 30" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ30_Click" />
                                                    <asp:Button ID="btnQ31" runat="server" Text="Q 31" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ31_Click" />
                                                    <asp:Button ID="btnQ32" runat="server" Text="Q 32" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ32_Click" />
                                                    <asp:Button ID="btnQ33" runat="server" Text="Q 33" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ33_Click" />
                                                    <asp:Button ID="btnQ34" runat="server" Text="Q 34" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ34_Click" />
                                                    <asp:Button ID="btnQ35" runat="server" Text="Q 35" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ35_Click" />
                                                    <asp:Button ID="btnQ36" runat="server" Text="Q 36" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ36_Click" />
                                                    <asp:Button ID="btnQ37" runat="server" Text="Q 37" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ37_Click" />
                                                    <asp:Button ID="btnQ38" runat="server" Text="Q 38" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ38_Click" />
                                                    <asp:Button ID="btnQ39" runat="server" Text="Q 39" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ39_Click" />
                                                    <asp:Button ID="btnQ40" runat="server" Text="Q 40" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ40_Click" />
                                                    <asp:Button ID="btnQ41" runat="server" Text="Q 41" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ41_Click" />
                                                    <asp:Button ID="btnQ42" runat="server" Text="Q 42" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ42_Click" />
                                                    <asp:Button ID="btnQ43" runat="server" Text="Q 43" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ43_Click" />
                                                    <asp:Button ID="btnQ44" runat="server" Text="Q 44" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ44_Click" />
                                                    <asp:Button ID="btnQ45" runat="server" Text="Q 45" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ45_Click" />
                                                    <asp:Button ID="btnQ46" runat="server" Text="Q 46" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ46_Click" />
                                                    <asp:Button ID="btnQ47" runat="server" Text="Q 47" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ47_Click" />
                                                    <asp:Button ID="btnQ48" runat="server" Text="Q 48" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ48_Click" />
                                                    <asp:Button ID="btnQ49" runat="server" Text="Q 49" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ49_Click" />
                                                    <asp:Button ID="btnQ50" runat="server" Text="Q 50" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ50_Click" />
                                                    <asp:Button ID="btnQ51" runat="server" Text="Q 51" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ51_Click" />
                                                    <asp:Button ID="btnQ52" runat="server" Text="Q 52" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ52_Click" />
                                                    <asp:Button ID="btnQ53" runat="server" Text="Q 53" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ53_Click" />
                                                    <asp:Button ID="btnQ54" runat="server" Text="Q 54" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ54_Click" />
                                                    <asp:Button ID="btnQ55" runat="server" Text="Q 55" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ55_Click" />
                                                    <asp:Button ID="btnQ56" runat="server" Text="Q 56" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ56_Click" />
                                                    <asp:Button ID="btnQ57" runat="server" Text="Q 57" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ57_Click" />
                                                    <asp:Button ID="btnQ58" runat="server" Text="Q 58" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ58_Click" />
                                                    <asp:Button ID="btnQ59" runat="server" Text="Q 59" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ59_Click" />
                                                    <asp:Button ID="btnQ60" runat="server" Text="Q 60" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ60_Click" />
                                                    <asp:Button ID="btnQ61" runat="server" Text="Q 61" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ61_Click" />
                                                    <asp:Button ID="btnQ62" runat="server" Text="Q 62" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ62_Click" />
                                                    <asp:Button ID="btnQ63" runat="server" Text="Q 63" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ63_Click" />
                                                    <asp:Button ID="btnQ64" runat="server" Text="Q 64" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ64_Click" />
                                                    <asp:Button ID="btnQ65" runat="server" Text="Q 65" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ65_Click" />
                                                    <asp:Button ID="btnQ66" runat="server" Text="Q 66" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ66_Click" />
                                                    <asp:Button ID="btnQ67" runat="server" Text="Q 67" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ67_Click" />
                                                    <asp:Button ID="btnQ68" runat="server" Text="Q 68" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ68_Click" />
                                                    <asp:Button ID="btnQ69" runat="server" Text="Q 69" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ69_Click" />
                                                    <asp:Button ID="btnQ70" runat="server" Text="Q 70" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ70_Click" />
                                                    <asp:Button ID="btnQ71" runat="server" Text="Q 71" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ71_Click" />
                                                    <asp:Button ID="btnQ72" runat="server" Text="Q 72" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ72_Click" />
                                                    <asp:Button ID="btnQ73" runat="server" Text="Q 73" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ73_Click" />
                                                    <asp:Button ID="btnQ74" runat="server" Text="Q 74" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ74_Click" />
                                                    <asp:Button ID="btnQ75" runat="server" Text="Q 75" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ75_Click" />
                                                    <asp:Button ID="btnQ76" runat="server" Text="Q 76" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ76_Click" />
                                                    <asp:Button ID="btnQ77" runat="server" Text="Q 77" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ77_Click" />
                                                    <asp:Button ID="btnQ78" runat="server" Text="Q 78" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ78_Click" />
                                                    <asp:Button ID="btnQ79" runat="server" Text="Q 79" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ79_Click" />
                                                    <asp:Button ID="btnQ80" runat="server" Text="Q 80" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ80_Click" />
                                                    <asp:Button ID="btnQ81" runat="server" Text="Q 81" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ81_Click" />
                                                    <asp:Button ID="btnQ82" runat="server" Text="Q 82" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ82_Click" />
                                                    <asp:Button ID="btnQ83" runat="server" Text="Q 83" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ83_Click" />
                                                    <asp:Button ID="btnQ84" runat="server" Text="Q 84" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ84_Click" />
                                                    <asp:Button ID="btnQ85" runat="server" Text="Q 85" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ85_Click" />
                                                    <asp:Button ID="btnQ86" runat="server" Text="Q 86" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ86_Click" />
                                                    <asp:Button ID="btnQ87" runat="server" Text="Q 87" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ87_Click" />
                                                    <asp:Button ID="btnQ88" runat="server" Text="Q 88" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ88_Click" />
                                                    <asp:Button ID="btnQ89" runat="server" Text="Q 89" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ89_Click" />
                                                    <asp:Button ID="btnQ90" runat="server" Text="Q 90" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ90_Click" />
                                                    <asp:Button ID="btnQ91" runat="server" Text="Q 91" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ91_Click" />
                                                    <asp:Button ID="btnQ92" runat="server" Text="Q 92" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ92_Click" />
                                                    <asp:Button ID="btnQ93" runat="server" Text="Q 93" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ93_Click" />
                                                    <asp:Button ID="btnQ94" runat="server" Text="Q 94" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ94_Click" />
                                                    <asp:Button ID="btnQ95" runat="server" Text="Q 95" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ95_Click" />
                                                    <asp:Button ID="btnQ96" runat="server" Text="Q 96" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ96_Click" />
                                                    <asp:Button ID="btnQ97" runat="server" Text="Q 97" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ97_Click" />
                                                    <asp:Button ID="btnQ98" runat="server" Text="Q 98" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ98_Click" />
                                                    <asp:Button ID="btnQ99" runat="server" Text="Q 99" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ99_Click" />
                                                    <asp:Button ID="btnQ100" runat="server" Text="Q 100" Visible="false" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQ100_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%;" id="tbsammary" runat="server" visible="false">
                                            <tr>
                                                <td colspan="2" style="width: 50%; border: solid 4px #000000; text-align: center;">
                                                    <div style="text-align: center; padding: 10px">
                                                        <asp:Label ID="lbllessonnames" runat="server" Font-Size="Larger"></asp:Label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 50%; border: solid 4px #000000; vertical-align: top;">
                                                    <div style="height: 600px" class="sliderss">
                                                        <div id="ex1" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label5" runat="server" Text="Ex: 1"></asp:Label>
                                                            <asp:Image ID="imgex1" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex2" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Lael5" runat="server" Text="Ex: 2"></asp:Label>
                                                            <asp:Image ID="imgex2" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex3" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Labl5" runat="server" Text="Ex: 3"></asp:Label>
                                                            <asp:Image ID="imgex3" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex4" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Labe5" runat="server" Text="Ex: 4"></asp:Label>
                                                            <asp:Image ID="imgex4" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex5" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Labe1" runat="server" Text="Ex: 5"></asp:Label>
                                                            <asp:Image ID="imgex5" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex6" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label6" runat="server" Text="Ex: 6"></asp:Label>
                                                            <asp:Image ID="imgex6" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex7" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label7" runat="server" Text="Ex: 7"></asp:Label>
                                                            <asp:Image ID="imgex7" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex8" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label8" runat="server" Text="Ex: 8"></asp:Label>
                                                            <asp:Image ID="imgex8" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex9" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label9" runat="server" Text="Ex: 9"></asp:Label>
                                                            <asp:Image ID="imgex9" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex10" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label10" runat="server" Text="Ex: 10"></asp:Label>
                                                            <asp:Image ID="imgex10" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex11" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label11" runat="server" Text="Ex: 11"></asp:Label>
                                                            <asp:Image ID="imgex11" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex12" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label12" runat="server" Text="Ex: 12"></asp:Label>
                                                            <asp:Image ID="imgex12" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex13" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label13" runat="server" Text="Ex: 13"></asp:Label>
                                                            <asp:Image ID="imgex13" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex14" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label14" runat="server" Text="Ex: 14"></asp:Label>
                                                            <asp:Image ID="imgex14" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex15" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label15" runat="server" Text="Ex: 15"></asp:Label>
                                                            <asp:Image ID="imgex15" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex16" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label16" runat="server" Text="Ex: 16"></asp:Label>
                                                            <asp:Image ID="imgex16" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex17" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label17" runat="server" Text="Ex: 17"></asp:Label>
                                                            <asp:Image ID="imgex17" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex18" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label18" runat="server" Text="Ex: 18"></asp:Label>
                                                            <asp:Image ID="imgex18" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex19" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label19" runat="server" Text="Ex: 19"></asp:Label>
                                                            <asp:Image ID="imgex19" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex20" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label20" runat="server" Text="Ex: 20"></asp:Label>
                                                            <asp:Image ID="imgex20" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex21" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label21" runat="server" Text="Ex: 21"></asp:Label>
                                                            <asp:Image ID="imgex21" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex22" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label22" runat="server" Text="Ex: 22"></asp:Label>
                                                            <asp:Image ID="imgex22" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex23" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label23" runat="server" Text="Ex: 23"></asp:Label>
                                                            <asp:Image ID="imgex23" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex24" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label24" runat="server" Text="Ex: 24"></asp:Label>
                                                            <asp:Image ID="imgex24" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex25" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label25" runat="server" Text="Ex: 25"></asp:Label>
                                                            <asp:Image ID="imgex25" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex26" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label26" runat="server" Text="Ex: 26"></asp:Label>
                                                            <asp:Image ID="imgex26" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex27" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label27" runat="server" Text="Ex: 27"></asp:Label>
                                                            <asp:Image ID="imgex27" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex28" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label28" runat="server" Text="Ex: 28"></asp:Label>
                                                            <asp:Image ID="imgex28" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex29" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label29" runat="server" Text="Ex: 29"></asp:Label>
                                                            <asp:Image ID="imgex29" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex30" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label30" runat="server" Text="Ex: 30"></asp:Label>
                                                            <asp:Image ID="imgex30" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex31" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label31" runat="server" Text="Ex: 31"></asp:Label>
                                                            <asp:Image ID="imgex31" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex32" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label32" runat="server" Text="Ex: 32"></asp:Label>
                                                            <asp:Image ID="imgex32" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex33" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label33" runat="server" Text="Ex: 33"></asp:Label>
                                                            <asp:Image ID="imgex33" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex34" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label34" runat="server" Text="Ex: 34"></asp:Label>
                                                            <asp:Image ID="imgex34" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex35" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label35" runat="server" Text="Ex: 35"></asp:Label>
                                                            <asp:Image ID="imgex35" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex36" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label36" runat="server" Text="Ex: 36"></asp:Label>
                                                            <asp:Image ID="imgex36" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex37" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label37" runat="server" Text="Ex: 37"></asp:Label>
                                                            <asp:Image ID="imgex37" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex38" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label38" runat="server" Text="Ex: 38"></asp:Label>
                                                            <asp:Image ID="imgex38" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex39" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label39" runat="server" Text="Ex: 39"></asp:Label>
                                                            <asp:Image ID="imgex39" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex40" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label40" runat="server" Text="Ex: 40"></asp:Label>
                                                            <asp:Image ID="imgex40" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex41" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label41" runat="server" Text="Ex: 41"></asp:Label>
                                                            <asp:Image ID="imgex41" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex42" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label42" runat="server" Text="Ex: 42"></asp:Label>
                                                            <asp:Image ID="imgex42" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex43" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label43" runat="server" Text="Ex: 43"></asp:Label>
                                                            <asp:Image ID="imgex43" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex44" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label44" runat="server" Text="Ex: 44"></asp:Label>
                                                            <asp:Image ID="imgex44" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex45" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label45" runat="server" Text="Ex: 45"></asp:Label>
                                                            <asp:Image ID="imgex45" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex46" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label46" runat="server" Text="Ex: 46"></asp:Label>
                                                            <asp:Image ID="imgex46" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex47" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label47" runat="server" Text="Ex: 47"></asp:Label>
                                                            <asp:Image ID="imgex47" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex48" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label48" runat="server" Text="Ex: 48"></asp:Label>
                                                            <asp:Image ID="imgex48" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex49" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label49" runat="server" Text="Ex: 49"></asp:Label>
                                                            <asp:Image ID="imgex49" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex50" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label50" runat="server" Text="Ex: 50"></asp:Label>
                                                            <asp:Image ID="imgex50" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex51" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label51" runat="server" Text="Ex: 51"></asp:Label>
                                                            <asp:Image ID="imgex51" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex52" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label52" runat="server" Text="Ex: 52"></asp:Label>
                                                            <asp:Image ID="imgex52" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex53" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label53" runat="server" Text="Ex: 53"></asp:Label>
                                                            <asp:Image ID="imgex53" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex54" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label54" runat="server" Text="Ex: 54"></asp:Label>
                                                            <asp:Image ID="imgex54" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex55" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label55" runat="server" Text="Ex: 55"></asp:Label>
                                                            <asp:Image ID="imgex55" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex56" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label56" runat="server" Text="Ex: 56"></asp:Label>
                                                            <asp:Image ID="imgex56" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex57" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label57" runat="server" Text="Ex: 57"></asp:Label>
                                                            <asp:Image ID="imgex57" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex58" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label58" runat="server" Text="Ex: 58"></asp:Label>
                                                            <asp:Image ID="imgex58" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex59" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label59" runat="server" Text="Ex: 59"></asp:Label>
                                                            <asp:Image ID="imgex59" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex60" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label60" runat="server" Text="Ex: 60"></asp:Label>
                                                            <asp:Image ID="imgex60" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex61" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label61" runat="server" Text="Ex: 61"></asp:Label>
                                                            <asp:Image ID="imgex61" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex62" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label62" runat="server" Text="Ex: 62"></asp:Label>
                                                            <asp:Image ID="imgex62" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex63" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label63" runat="server" Text="Ex: 63"></asp:Label>
                                                            <asp:Image ID="imgex63" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex64" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label64" runat="server" Text="Ex: 64"></asp:Label>
                                                            <asp:Image ID="imgex64" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex65" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label65" runat="server" Text="Ex: 65"></asp:Label>
                                                            <asp:Image ID="imgex65" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex66" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label66" runat="server" Text="Ex: 66"></asp:Label>
                                                            <asp:Image ID="imgex66" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex67" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label67" runat="server" Text="Ex: 67"></asp:Label>
                                                            <asp:Image ID="imgex67" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex68" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label68" runat="server" Text="Ex: 68"></asp:Label>
                                                            <asp:Image ID="imgex68" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex69" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label69" runat="server" Text="Ex: 69"></asp:Label>
                                                            <asp:Image ID="imgex69" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex70" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label70" runat="server" Text="Ex: 70"></asp:Label>
                                                            <asp:Image ID="imgex70" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex71" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label71" runat="server" Text="Ex: 71"></asp:Label>
                                                            <asp:Image ID="imgex71" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex72" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label72" runat="server" Text="Ex: 72"></asp:Label>
                                                            <asp:Image ID="imgex72" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex73" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label73" runat="server" Text="Ex: 73"></asp:Label>
                                                            <asp:Image ID="imgex73" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex74" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label74" runat="server" Text="Ex: 74"></asp:Label>
                                                            <asp:Image ID="imgex74" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex75" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label75" runat="server" Text="Ex: 75"></asp:Label>
                                                            <asp:Image ID="imgex75" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex76" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label76" runat="server" Text="Ex: 76"></asp:Label>
                                                            <asp:Image ID="imgex76" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex77" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label77" runat="server" Text="Ex: 77"></asp:Label>
                                                            <asp:Image ID="imgex77" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex78" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label78" runat="server" Text="Ex: 78"></asp:Label>
                                                            <asp:Image ID="imgex78" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex79" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label79" runat="server" Text="Ex: 79"></asp:Label>
                                                            <asp:Image ID="imgex79" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex80" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label80" runat="server" Text="Ex: 80"></asp:Label>
                                                            <asp:Image ID="imgex80" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex81" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label81" runat="server" Text="Ex: 81"></asp:Label>
                                                            <asp:Image ID="imgex81" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex82" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label82" runat="server" Text="Ex: 82"></asp:Label>
                                                            <asp:Image ID="imgex82" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex83" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label83" runat="server" Text="Ex: 83"></asp:Label>
                                                            <asp:Image ID="imgex83" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex84" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label84" runat="server" Text="Ex: 84"></asp:Label>
                                                            <asp:Image ID="imgex84" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex85" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label85" runat="server" Text="Ex: 85"></asp:Label>
                                                            <asp:Image ID="imgex85" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex86" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label86" runat="server" Text="Ex: 86"></asp:Label>
                                                            <asp:Image ID="imgex86" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex87" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label87" runat="server" Text="Ex: 87"></asp:Label>
                                                            <asp:Image ID="imgex87" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex88" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label88" runat="server" Text="Ex: 88"></asp:Label>
                                                            <asp:Image ID="imgex88" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex89" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label89" runat="server" Text="Ex: 89"></asp:Label>
                                                            <asp:Image ID="imgex89" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex90" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label90" runat="server" Text="Ex: 90"></asp:Label>
                                                            <asp:Image ID="imgex90" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex91" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label91" runat="server" Text="Ex: 91"></asp:Label>
                                                            <asp:Image ID="imgex91" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex92" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label92" runat="server" Text="Ex: 92"></asp:Label>
                                                            <asp:Image ID="imgex92" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex93" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label93" runat="server" Text="Ex: 93"></asp:Label>
                                                            <asp:Image ID="imgex93" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex94" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label94" runat="server" Text="Ex: 94"></asp:Label>
                                                            <asp:Image ID="imgex94" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex95" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label95" runat="server" Text="Ex: 95"></asp:Label>
                                                            <asp:Image ID="imgex95" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex96" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label96" runat="server" Text="Ex: 96"></asp:Label>
                                                            <asp:Image ID="imgex96" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex97" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label97" runat="server" Text="Ex: 97"></asp:Label>
                                                            <asp:Image ID="imgex97" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex98" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label98" runat="server" Text="Ex: 98"></asp:Label>
                                                            <asp:Image ID="imgex98" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex99" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label99" runat="server" Text="Ex: 99"></asp:Label>
                                                            <asp:Image ID="imgex99" runat="server" Width="100%" />
                                                        </div>
                                                        <div id="ex100" runat="server" visible="false" class="exsty">
                                                            <asp:Label ID="Label100" runat="server" Text="Ex: 100"></asp:Label>
                                                            <asp:Image ID="imgex100" runat="server" Width="100%" />
                                                        </div>
                                                    </div>
                                                </td>
                                                <td style="text-align: center; width: 50%; border: solid 4px #000000; vertical-align: top;">
                                                    <div style="height: 600px" class="sliderss">
                                                        <asp:Image ID="imgs1" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs2" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs3" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs4" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs5" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs6" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs7" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs8" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs9" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs10" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs11" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs12" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs13" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs14" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs15" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs16" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs17" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs18" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs19" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs20" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs21" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs22" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs23" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs24" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs25" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs26" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs27" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs28" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs29" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs30" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs31" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs32" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs33" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs34" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs35" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs36" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs37" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs38" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs39" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs40" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs41" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs42" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs43" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs44" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs45" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs46" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs47" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs48" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs49" runat="server" Width="100%" Visible="false" />
                                                        <asp:Image ID="imgs50" runat="server" Width="100%" Visible="false" />
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr runat="server" id="tdhome" visible="true" dir="rtl">
                        <td>
                            <div style="width: 100%; height: 150px; text-align: center">
                                <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 530px; height: 150px; margin: 30px auto;" />
                            </div>
                            <div style="width: 100%; height: 400px; text-align: center;">
                                <video autoplay="autoplay" controls="controls" loop="loop" src="datay/htmlvideo.mp4" style="width: 500px; height: 400px;"></video>
                            </div>
                            <div>
                                <br />
                                <h1 style="text-align: center; margin: 20px; font-weight: 900; font-size: 40px;">أكاديميه هورايزون للتنميه البشريه وتطوير التفكير</h1>
                                <div class="about_div">
                                    <h3>أول مكان مخصص لتنميه وتطوير الاطفال</h3>
                                    <h3>يستخدم الرياضيات كوسيله للتطوير</h3>
                                    <h3>يوسع افق الطفل ويساعده على تحقيق اهدافه</h3>
                                    <h3>أكاديميه هورايزون تقدم برنامج لتطوير الذات وليس درسا</h3>
                                </div>
                            </div>
                            <br />
                            <div>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <h1 style="text-align: center;">خريجي هورايزون</h1>
                                        <div style="width: 100%; text-align: left; font-size: 20px;">
                                            <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">عرض الكل..</asp:LinkButton>
                                        </div>
                                        <asp:GridView ID="GridView2" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" />
                                            <Columns>
                                                <asp:BoundField DataField="name" HeaderText="الاسم" />
                                                <asp:BoundField DataField="year" HeaderText="السنة" />
                                                <asp:BoundField DataField="class" HeaderText="التخصص" />
                                                <asp:BoundField DataField="type" HeaderText="النوع" />
                                            </Columns>
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" Height="40px" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <RowStyle HorizontalAlign="Center" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <br />
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr runat="server" id="tdprofile" visible="false" dir="rtl">
                        <td>
                            <table style="width: 100%; text-align: right; font-size: larger;">
                                <tr>
                                    <td colspan="2" style="width: 50%;">
                                        <span style="font-size: larger; font-weight: 700;">الاشتراك</span>&nbsp;&nbsp;<span><asp:Label ID="lblhmfees" runat="server" Text="Label"></asp:Label></span>
                                    </td>
                                    <td colspan="3" style="width: 50%;">
                                        <span>
                                            <span style="font-size: larger; font-weight: 700;">المجموعة</span>&nbsp;&nbsp;<asp:Label ID="lblhmgroup" runat="server" Text="Label"></asp:Label>
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5" style="text-align: center; width: 100%">
                                        <h2 class="asptoolbutton" style="font-size: xx-large; font-weight: bolder">البرامج الدراسيه</h2>
                                    </td>
                                </tr>
                                <tr style="height: 80px; text-align: center;">
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubj1" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubj2" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubj3" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubj4" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubj5" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 80px; text-align: center;">
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjper1" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjper2" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjper3" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjper4" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjper5" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan="5" style="text-align: center; width: 100%">
                                        <h2 class="asptoolbutton" style="font-size: xx-large; font-weight: bolder">متابعه المستوى</h2>
                                    </td>
                                </tr>
                                <tr style="height: 80px; text-align: center;">
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubje1" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubje2" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubje3" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubje4" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubje5" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="height: 80px; text-align: center;">
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjeper1" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjeper2" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjeper3" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjeper4" runat="server"></asp:Label></td>
                                    <td style="width: 20%;">
                                        <asp:Label ID="lblsubjeper5" runat="server"></asp:Label></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr runat="server" id="tdabout" visible="false" dir="rtl">
                        <td style="text-align: right;">
                            <h1 style="text-align: center;">نظره عامه</h1>
                            <h3 style="margin: 20px;">تم انشاء هورايزون فى عام 2014 لتكون ايقونة علمية تهدف الى تطوير الموارد البشرية والوصول الى اهداف علمية وتنموية محددة باستخدام الرياضيات</h3>
                            <h2 style="margin: 10px; margin-bottom: 0;">الاهداف العامة لتطوير عناصر هورايزون</h2>
                            <div class="about_div">
                                <h4>تنمية نواحى التفكير والابتكار واعمال العقل فى حل المشكلات</h4>
                                <h4>تطوير الثقة بالنفس والايمان بالقدرة على النجاح والتفوق</h4>
                                <h4>تربية مفهوم اهمية الوقت واحترام المواعيد</h4>
                                <h4>القدرة على التخطيط للوصول الى الاهداف كاختيار الهدف , متطلبات تحقيقه , التخطيط لتحقيقه , التركيز والاستمرارية للوصول للهدف , تحقيق الهدف</h4>
                                <h4>القضاء على الخوف الناتج عن عدم اعمال العقل وعن عدم الثقة بالنفس</h4>
                                <h4>اعمال العقل والحكم على الامور</h4>
                                <h4>التفوق الدراسي الناتج عن الفهم الحقيقى </h4>
                                <br />
                            </div>
                            <h2 style="margin: 10px; margin-bottom: 0;">تنقسم عناصر هورايزون الى 10 مستويات لكل مستوى اهداف عامه تعمل هورايزون على تحقيقها طبقا للآتى</h2>
                            <div class="div_levels">
                                <table>
                                    <tr>
                                        <th>الهدف</th>
                                        <th>المستوي</th>
                                    </tr>
                                    <tr>
                                        <td>الابتكار</td>
                                        <td>الاول</td>
                                    </tr>
                                    <tr>
                                        <td>التفكير البناء</td>
                                        <td>الثاني</td>
                                    </tr>
                                    <tr>
                                        <td>التفكير الناقد</td>
                                        <td>الثالث</td>
                                    </tr>
                                    <tr>
                                        <td>التفكير الاستقرائي</td>
                                        <td>الرابع</td>
                                    </tr>
                                    <tr>
                                        <td>التفكير التحليلي</td>
                                        <td>الخامس</td>
                                    </tr>
                                    <tr>
                                        <td>التفاني في العمل</td>
                                        <td>السادس</td>
                                    </tr>
                                    <tr>
                                        <td>الإصرار وحب العمل</td>
                                        <td>السابع</td>
                                    </tr>
                                    <tr>
                                        <td>الدقه و الموضوعيه</td>
                                        <td>الثامن</td>
                                    </tr>
                                    <tr>
                                        <td>التركيز و الانتظام</td>
                                        <td>التاسع</td>
                                    </tr>
                                    <tr>
                                        <td>الإلتزام</td>
                                        <td>العاشر</td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr runat="server" id="tdrecovery" visible="false">
                        <td>
                            <div class="bodycube" id="cub" style="background-color: #B3D9FF">
                                <div class="cube">
                                    <div class="top"></div>
                                    <div>
                                        <span style="--i: 0"></span>
                                        <span style="--i: 1"></span>
                                        <span style="--i: 2"></span>
                                        <span style="--i: 3; background-color: #B7DBFF;"></span>
                                    </div>
                                </div>
                            </div>
                            <div dir="ltr" class="bodycubeunder" style="background-color: #D2E9FF">
                                <div>H</div>
                                <div>O</div>
                                <div>R</div>
                                <div>I</div>
                                <div>Z</div>
                                <div>O</div>
                                <div>N</div>
                                <br />
                            </div>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
