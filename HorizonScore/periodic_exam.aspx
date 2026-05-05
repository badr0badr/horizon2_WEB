<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="periodic_exam.aspx.cs" Inherits="HorizonScore.periodic_exam" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link rel="stylesheet" href="styleprogram.css" type="text/css" />
    <title>Horizon Acadmy</title>
    <style type="text/css">
        .cellstyle {
            border: solid 4px #000000;
            vertical-align: top;
        }

        .btnds {
            width: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-direction: column;
            text-align: center;
        }

        .btnmrg {
            margin: 5px;
            width: 70px;
        }

        .auto-style2 {
            border: solid 4px #000000;
            vertical-align: top;
            width: 71%;
        }

        .auto-style3 {
            width: 362px;
        }

        .auto-style4 {
            width: 390px;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        window.addEventListener('beforeunload', () => {event.preventDefault();event.returnValue = "";})
    </script>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server" style="background-color: #E8F3FF">
        <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 90%; height: 90%; margin: 30px auto;" />
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div style="text-align: center;">
            Student Name : 
            <asp:Label ID="lblname" runat="server"></asp:Label>
            <br />
            ID : 
            <asp:Label ID="lblid" runat="server"></asp:Label>
        </div>
       
        <asp:UpdatePanel ID="Uptlabl" runat="server" UpdateMode="Always" Visible="false">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Timerr" EventName="Tick" />
            </Triggers>
            <ContentTemplate>
                 <asp:Timer ID="Timerr" runat="server" OnTick="Timer_Tick" Interval="1000" Enabled="false"></asp:Timer>
                <h2 style="text-align: center;">
                    <asp:Label ID="Label1" runat="server" Text="time left :  "></asp:Label>
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Label ID="lblhh" runat="server" Text="00"></asp:Label>
                        &nbsp;:&nbsp;<asp:Label ID="lblmm" runat="server" Text="00"></asp:Label>
                        &nbsp;:&nbsp;<asp:Label ID="lblss" runat="server">00</asp:Label>
                    </asp:Panel>
                    <h2></h2>
                    <h2></h2>
                    <h2></h2>
                </h2>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%--        <asp:UpdatePanel ID="Uptlabl" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <asp:Timer ID="Timerr" runat="server" OnTick="Timer_Tick" Interval="1000" Enabled="false"></asp:Timer>
                <div style="text-align: center;">
                    <h2>
                        <asp:Label ID="Ltime" runat="server" Text=""></asp:Label>
                    </h2>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>--%>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <div>
                    <asp:ListBox ID="lbxQ" runat="server" Width="40px" Height="40px" Visible="False"></asp:ListBox>
                    <asp:Label ID="lbltimeout" runat="server" Visible="false" Text="N"></asp:Label>
                    <asp:Label ID="lblsum" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblsttype" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblstanswers" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblmainanswers" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblNQ" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblmonth" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltimein" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbldate" runat="server" Text="N" Visible="False"></asp:Label>
                </div>
                <div>
                    <asp:Label ID="lblcomplete" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblerror" runat="server" Visible="false"></asp:Label>
                </div>
                <table style="width: 100%;" runat="server" visible="false" id="tbq">
                    <tr>
                        <td class="auto-style2">
                            <asp:Panel ID="Panelq1" runat="server" Font-Size="X-Large">
                                <div>
                                    Q<asp:Label ID="lblstartQ" runat="server" Text="1"></asp:Label>:<br />
                                    <asp:Image ID="Imq1" runat="server" />
                                </div>
                                <div id="divchose" runat="server">
                                    <div>
                                        <asp:RadioButton ID="RadioButton1" runat="server" Text="A" GroupName="q1" OnCheckedChanged="RadioButton1_CheckedChanged" />
                                        <br />
                                        <br />
                                        <asp:RadioButton ID="RadioButton2" runat="server" Text="B" GroupName="q1" OnCheckedChanged="RadioButton2_CheckedChanged" />
                                        <br />
                                        <br />
                                        <asp:RadioButton ID="RadioButton3" runat="server" Text="C" GroupName="q1" OnCheckedChanged="RadioButton3_CheckedChanged" />
                                        <br />
                                        <br />
                                        <asp:RadioButton ID="RadioButton4" runat="server" Text="D" GroupName="q1" OnCheckedChanged="RadioButton4_CheckedChanged" />
                                        <br />
                                        <br />
                                    </div>
                                    <div style="text-align: right">
                                        <asp:Button ID="Bq1" runat="server" CssClass="asptoolbutton" Font-Size="Large" OnClick="Bq1_Click" Text="Save" Visible="False" Width="119px" />
                                    </div>
                                </div>
                            </asp:Panel>
                        </td>
                        <td style="text-align: center; border: solid 4px #000000; vertical-align: top;" runat="server" visible="true" id="tdclassbtn">
                            <asp:Button ID="btnQC1" runat="server" Text="Q 1" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC1_Click" />
                            <asp:Button ID="btnQC2" runat="server" Text="Q 2" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC2_Click" />
                            <asp:Button ID="btnQC3" runat="server" Text="Q 3" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC3_Click" />
                            <asp:Button ID="btnQC4" runat="server" Text="Q 4" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC4_Click" />
                            <asp:Button ID="btnQC5" runat="server" Text="Q 5" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC5_Click" />
                            <asp:Button ID="btnQC6" runat="server" Text="Q 6" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC6_Click" />
                            <asp:Button ID="btnQC7" runat="server" Text="Q 7" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC7_Click" />
                            <asp:Button ID="btnQC8" runat="server" Text="Q 8" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC8_Click" />
                            <asp:Button ID="btnQC9" runat="server" Text="Q 9" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC9_Click" />
                            <asp:Button ID="btnQC10" runat="server" Text="Q 10" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC10_Click" />
                            <asp:Button ID="btnQC11" runat="server" Text="Q 11" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC11_Click" />
                            <asp:Button ID="btnQC12" runat="server" Text="Q 12" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC12_Click" />
                            <asp:Button ID="btnQC13" runat="server" Text="Q 13" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC13_Click" />
                            <asp:Button ID="btnQC14" runat="server" Text="Q 14" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC14_Click" />
                            <asp:Button ID="btnQC15" runat="server" Text="Q 15" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC15_Click" />
                            <asp:Button ID="btnQC16" runat="server" Text="Q 16" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC16_Click" />
                            <asp:Button ID="btnQC17" runat="server" Text="Q 17" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC17_Click" />
                            <asp:Button ID="btnQC18" runat="server" Text="Q 18" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC18_Click" />
                            <asp:Button ID="btnQC19" runat="server" Text="Q 19" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC19_Click" />
                            <asp:Button ID="btnQC20" runat="server" Text="Q 20" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC20_Click" />
                            <asp:Button ID="btnQC21" runat="server" Text="Q 21" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC21_Click" />
                            <asp:Button ID="btnQC22" runat="server" Text="Q 22" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC22_Click" />
                            <asp:Button ID="btnQC23" runat="server" Text="Q 23" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC23_Click" />
                            <asp:Button ID="btnQC24" runat="server" Text="Q 24" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC24_Click" />
                            <asp:Button ID="btnQC25" runat="server" Text="Q 25" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC25_Click" />
                            <asp:Button ID="btnQC26" runat="server" Text="Q 26" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC26_Click" />
                            <asp:Button ID="btnQC27" runat="server" Text="Q 27" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC27_Click" />
                            <asp:Button ID="btnQC28" runat="server" Text="Q 28" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC28_Click" />
                            <asp:Button ID="btnQC29" runat="server" Text="Q 29" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC29_Click" />
                            <asp:Button ID="btnQC30" runat="server" Text="Q 30" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC30_Click" />
                            <asp:Button ID="btnQC31" runat="server" Text="Q 31" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC31_Click" />
                            <asp:Button ID="btnQC32" runat="server" Text="Q 32" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC32_Click" />
                            <asp:Button ID="btnQC33" runat="server" Text="Q 33" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC33_Click" />
                            <asp:Button ID="btnQC34" runat="server" Text="Q 34" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC34_Click" />
                            <asp:Button ID="btnQC35" runat="server" Text="Q 35" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC35_Click" />
                            <asp:Button ID="btnQC36" runat="server" Text="Q 36" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC36_Click" />
                            <asp:Button ID="btnQC37" runat="server" Text="Q 37" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC37_Click" />
                            <asp:Button ID="btnQC38" runat="server" Text="Q 38" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC38_Click" />
                            <asp:Button ID="btnQC39" runat="server" Text="Q 39" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC39_Click" />
                            <asp:Button ID="btnQC40" runat="server" Text="Q 40" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC40_Click" />
                            <asp:Button ID="btnQC41" runat="server" Text="Q 41" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC41_Click" />
                            <asp:Button ID="btnQC42" runat="server" Text="Q 42" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC42_Click" />
                            <asp:Button ID="btnQC43" runat="server" Text="Q 43" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC43_Click" />
                            <asp:Button ID="btnQC44" runat="server" Text="Q 44" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC44_Click" />
                            <asp:Button ID="btnQC45" runat="server" Text="Q 45" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC45_Click" />
                            <asp:Button ID="btnQC46" runat="server" Text="Q 46" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC46_Click" />
                            <asp:Button ID="btnQC47" runat="server" Text="Q 47" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC47_Click" />
                            <asp:Button ID="btnQC48" runat="server" Text="Q 48" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC48_Click" />
                            <asp:Button ID="btnQC49" runat="server" Text="Q 49" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC49_Click" />
                            <asp:Button ID="btnQC50" runat="server" Text="Q 50" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC50_Click" />

                            <br />
                        </td>
                    </tr>
                </table>
                <table style="width: 100%; text-align: center" id="tbfinsh" runat="server" visible="false">
                    <tr>
                        <td class="auto-style3">
                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnCheckedChanged="CheckBox1_CheckedChanged" Text="Finish exam" />
                        </td>
                        <td class="auto-style4"></td>
                        <td>
                            <asp:Button ID="btnfinsh" runat="server" CssClass="asptoolbutton" OnClick="btnfinsh_Click" Style="width: 100%; margin: 0px;" Text="Finsh" Visible="False" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
