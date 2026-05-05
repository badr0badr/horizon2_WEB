<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="exam.aspx.cs" Inherits="HorizonScore.exam" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>EXAM</title>
    <meta charset="utf-8" />
    <style>
        .BTN {
            background-color: #28AFDC;
            border: solid medium #000000
        }

        .IMGSTYLE {
            /*width: 1500px;*/
        }
    </style>
</head>
<body style="background-color: #ffffff; width: 1500px;">
    <script type="text/javascript">
        window.addEventListener('beforeunload', () => {
            event.preventDefault();
            event.returnValue = "";
        })
    </script>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="fm" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div style="text-align:center">
        <asp:Image ID="Image1" runat="server" ImageUrl="~/datay/ll.png" />
        </div>
        <asp:Timer ID="Timerr" runat="server" OnTick="Timer_Tick" Interval="1000" Enabled="false"></asp:Timer>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <asp:Panel ID="Panelhaed" runat="server" Visible="false" Font-Size="X-Large" HorizontalAlign="Center">
                    <h3 style="text-align: center;">Student Name : 
                        <asp:Label ID="Label3" runat="server"></asp:Label>
                        <br />
                        ID : 
                        <asp:Label ID="Label4" runat="server"></asp:Label></h3>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="Uptlabl" runat="server" UpdateMode="Always" Visible="false">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Timerr" EventName="Tick" />
            </Triggers>
            <ContentTemplate>
                <h2 style="text-align: center;">
                    <asp:Label ID="Label1" runat="server" Text="time left :  "></asp:Label>
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Label ID="lblhh" runat="server" Text="00"></asp:Label>
                        &nbsp;:&nbsp;<asp:Label ID="lblmm" runat="server" Text="00"></asp:Label>
                        &nbsp;:&nbsp;<asp:Label ID="lblss" runat="server">00</asp:Label>
                    </asp:Panel>
                    <h2></h2>
                </h2>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:Panel ID="Panelcheack" runat="server">
            Enter Your ID :&nbsp;&nbsp;&nbsp; &nbsp;<asp:TextBox ID="txtcheckid" runat="server" BorderStyle="Inset" Font-Names="Times New Roman" MaxLength="5"></asp:TextBox>
            &nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;<asp:Button ID="btncheckid" runat="server" Text="Submit" OnClick="Btncheckid_Click" Style="height: 29px" BackColor="#28AFDC" BorderColor="#000000" />
            &nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label6" runat="server"></asp:Label>
            <br />
            <br />
            <asp:RadioButton ID="rbtnpure" runat="server" GroupName="p" Text="Pure" Visible="False" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="rbtnapp" runat="server" GroupName="p" Text="Application" Visible="False" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnenterEX" runat="server" BackColor="#28AFDC" BorderColor="#000000" OnClick="Btncheckid_Click" Style="height: 29px" Text="Enter Exam" Visible="False" />
        </asp:Panel>

        <asp:UpdatePanel ID="UpQustions" runat="server" BackColor="#DADADA" Width="1500px" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="PanelQANS" runat="server" Font-Size="X-Large" Visible="false">
                    <asp:ListBox ID="lbxQ" runat="server" Width="42px" Height="42px" Visible="False"></asp:ListBox>
                    <asp:Label ID="lblsum" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblsubtime" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblsttype" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblHQN" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblentertimer" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblouttimer" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltimein" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltimeout" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblprestart" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblcheakexam" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblentercheak" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lbltimelogin" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblmonth" runat="server" Text="N" Visible="False"></asp:Label>
                </asp:Panel>

                <asp:Panel ID="Panelq1" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q1:<asp:Image ID="Imq1" runat="server" CssClass="IMGSTYLE" />
                    </div>
                    <br />
                    <br />
                    <div id="qm1" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton1" runat="server" Text="A" GroupName="q1" OnCheckedChanged="RadioButton1_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton2" runat="server" Text="B" GroupName="q1" OnCheckedChanged="RadioButton2_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton3" runat="server" Text="C" GroupName="q1" OnCheckedChanged="RadioButton3_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton4" runat="server" Text="D" GroupName="q1" OnCheckedChanged="RadioButton4_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq1" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq1_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq2" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q2:<asp:Image CssClass="IMGSTYLE" ID="Imq2" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm2" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton5" runat="server" Text="A" GroupName="q2" OnCheckedChanged="RadioButton5_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton6" runat="server" Text="B" GroupName="q2" OnCheckedChanged="RadioButton6_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton7" runat="server" Text="C" GroupName="q2" OnCheckedChanged="RadioButton7_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton8" runat="server" Text="D" GroupName="q2" OnCheckedChanged="RadioButton8_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq2" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq2_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq3" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q3:<asp:Image CssClass="IMGSTYLE" ID="Imq3" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm3" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton9" runat="server" Text="A" GroupName="q3" OnCheckedChanged="RadioButton9_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton10" runat="server" Text="B" GroupName="q3" OnCheckedChanged="RadioButton10_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton11" runat="server" Text="C" GroupName="q3" OnCheckedChanged="RadioButton11_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton12" runat="server" Text="D" GroupName="q3" OnCheckedChanged="RadioButton12_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq3" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq3_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq4" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q4:<asp:Image CssClass="IMGSTYLE" ID="Imq4" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm4" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton13" runat="server" Text="A" GroupName="q4" OnCheckedChanged="RadioButton13_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton14" runat="server" Text="B" GroupName="q4" OnCheckedChanged="RadioButton14_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton15" runat="server" Text="C" GroupName="q4" OnCheckedChanged="RadioButton15_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton16" runat="server" Text="D" GroupName="q4" OnCheckedChanged="RadioButton16_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq4" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq4_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq5" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q5:<asp:Image CssClass="IMGSTYLE" ID="Imq5" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm5" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton17" runat="server" Text="A" GroupName="q5" OnCheckedChanged="RadioButton17_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton18" runat="server" Text="B" GroupName="q5" OnCheckedChanged="RadioButton18_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton19" runat="server" Text="C" GroupName="q5" OnCheckedChanged="RadioButton19_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton20" runat="server" Text="D" GroupName="q5" OnCheckedChanged="RadioButton20_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq5" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq5_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq6" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q6:<asp:Image CssClass="IMGSTYLE" ID="Imq6" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm6" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton21" runat="server" Text="A" GroupName="q6" OnCheckedChanged="RadioButton21_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton22" runat="server" Text="B" GroupName="q6" OnCheckedChanged="RadioButton22_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton23" runat="server" Text="C" GroupName="q6" OnCheckedChanged="RadioButton23_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton24" runat="server" Text="D" GroupName="q6" OnCheckedChanged="RadioButton24_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq6" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq6_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq7" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q7:<asp:Image CssClass="IMGSTYLE" ID="Imq7" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm7" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton25" runat="server" Text="A" GroupName="q7" OnCheckedChanged="RadioButton25_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton26" runat="server" Text="B" GroupName="q7" OnCheckedChanged="RadioButton26_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton27" runat="server" Text="C" GroupName="q7" OnCheckedChanged="RadioButton27_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton28" runat="server" Text="D" GroupName="q7" OnCheckedChanged="RadioButton28_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq7" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq7_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq8" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q8:<asp:Image CssClass="IMGSTYLE" ID="Imq8" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm8" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton29" runat="server" Text="A" GroupName="q8" OnCheckedChanged="RadioButton29_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton30" runat="server" Text="B" GroupName="q8" OnCheckedChanged="RadioButton30_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton31" runat="server" Text="C" GroupName="q8" OnCheckedChanged="RadioButton31_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton32" runat="server" Text="D" GroupName="q8" OnCheckedChanged="RadioButton32_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            &nbsp;<asp:Button ID="Bq8" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq8_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq9" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q9:<asp:Image CssClass="IMGSTYLE" ID="Imq9" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm9" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton33" runat="server" Text="A" GroupName="q9" OnCheckedChanged="RadioButton33_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton34" runat="server" Text="B" GroupName="q9" OnCheckedChanged="RadioButton34_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton35" runat="server" Text="C" GroupName="q9" OnCheckedChanged="RadioButton35_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton36" runat="server" Text="D" GroupName="q9" OnCheckedChanged="RadioButton36_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq9" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq9_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq10" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q10:<asp:Image CssClass="IMGSTYLE" ID="Imq10" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm10" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton37" runat="server" Text="A" GroupName="q10" OnCheckedChanged="RadioButton37_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton38" runat="server" Text="B" GroupName="q10" OnCheckedChanged="RadioButton38_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton39" runat="server" Text="C" GroupName="q10" OnCheckedChanged="RadioButton39_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton40" runat="server" Text="D" GroupName="q10" OnCheckedChanged="RadioButton40_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq10" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq10_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq11" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q11:<asp:Image CssClass="IMGSTYLE" ID="Imq11" runat="server" /><br />
                        <br />
                        <br />
                        <div id="qm11" runat="server">
                            <div>
                                <asp:RadioButton ID="RadioButton41" runat="server" Text="A" GroupName="q11" OnCheckedChanged="RadioButton41_CheckedChanged" AutoPostBack="True" />
                                <br />
                                <br />
                                <asp:RadioButton ID="RadioButton42" runat="server" Text="B" GroupName="q11" OnCheckedChanged="RadioButton42_CheckedChanged" AutoPostBack="True" />
                                <br />
                                <br />
                                <asp:RadioButton ID="RadioButton43" runat="server" Text="C" GroupName="q11" OnCheckedChanged="RadioButton43_CheckedChanged" AutoPostBack="True" />
                                <br />
                                <br />
                                <asp:RadioButton ID="RadioButton44" runat="server" Text="D" GroupName="q11" OnCheckedChanged="RadioButton44_CheckedChanged" AutoPostBack="True" />
                                <br />
                                <br />
                            </div>
                            <div style="text-align: right">
                                <asp:Button ID="Bq11" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq11_Click" Visible="false" CssClass="BTN" />
                            </div>
                        </div>
                </asp:Panel>

                <asp:Panel ID="Panelq12" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q12:<asp:Image CssClass="IMGSTYLE" ID="Imq12" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm12" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton45" runat="server" Text="A" GroupName="q12" OnCheckedChanged="RadioButton45_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton46" runat="server" Text="B" GroupName="q12" OnCheckedChanged="RadioButton46_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton47" runat="server" Text="C" GroupName="q12" OnCheckedChanged="RadioButton47_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton48" runat="server" Text="D" GroupName="q12" OnCheckedChanged="RadioButton48_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq12" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq12_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq13" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q13:<asp:Image CssClass="IMGSTYLE" ID="Imq13" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm13" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton49" runat="server" Text="A" GroupName="q13" OnCheckedChanged="RadioButton49_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton50" runat="server" Text="B" GroupName="q13" OnCheckedChanged="RadioButton50_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton51" runat="server" Text="C" GroupName="q13" OnCheckedChanged="RadioButton51_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton52" runat="server" Text="D" GroupName="q13" OnCheckedChanged="RadioButton52_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq13" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq13_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq14" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q14:<asp:Image CssClass="IMGSTYLE" ID="Imq14" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm14" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton53" runat="server" Text="A" GroupName="q14" OnCheckedChanged="RadioButton53_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton54" runat="server" Text="B" GroupName="q14" OnCheckedChanged="RadioButton54_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton55" runat="server" Text="C" GroupName="q14" OnCheckedChanged="RadioButton55_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton56" runat="server" Text="D" GroupName="q14" OnCheckedChanged="RadioButton56_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq14" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq14_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq15" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q15:<asp:Image CssClass="IMGSTYLE" ID="Imq15" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm15" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton57" runat="server" Text="A" GroupName="q15" OnCheckedChanged="RadioButton57_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton58" runat="server" Text="B" GroupName="q15" OnCheckedChanged="RadioButton58_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton59" runat="server" Text="C" GroupName="q15" OnCheckedChanged="RadioButton59_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton60" runat="server" Text="D" GroupName="q15" OnCheckedChanged="RadioButton60_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq15" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq15_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq16" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q16:<asp:Image CssClass="IMGSTYLE" ID="Imq16" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm16" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton61" runat="server" Text="A" GroupName="q16" OnCheckedChanged="RadioButton61_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton62" runat="server" Text="B" GroupName="q16" OnCheckedChanged="RadioButton62_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton63" runat="server" Text="C" GroupName="q16" OnCheckedChanged="RadioButton63_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton64" runat="server" Text="D" GroupName="q16" OnCheckedChanged="RadioButton64_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq16" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq16_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq17" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q17:<asp:Image CssClass="IMGSTYLE" ID="Imq17" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm17" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton65" runat="server" Text="A" GroupName="q17" OnCheckedChanged="RadioButton65_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton66" runat="server" Text="B" GroupName="q17" OnCheckedChanged="RadioButton66_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton67" runat="server" Text="C" GroupName="q17" OnCheckedChanged="RadioButton67_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton68" runat="server" Text="D" GroupName="q17" OnCheckedChanged="RadioButton68_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq17" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq17_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq18" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q18:<asp:Image CssClass="IMGSTYLE" ID="Imq18" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm18" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton69" runat="server" Text="A" GroupName="q18" OnCheckedChanged="RadioButton69_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton70" runat="server" Text="B" GroupName="q18" OnCheckedChanged="RadioButton70_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton71" runat="server" Text="C" GroupName="q18" OnCheckedChanged="RadioButton71_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton72" runat="server" Text="D" GroupName="q18" OnCheckedChanged="RadioButton72_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq18" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq18_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq19" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q19:<asp:Image CssClass="IMGSTYLE" ID="Imq19" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm19" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton73" runat="server" Text="A" GroupName="q19" OnCheckedChanged="RadioButton73_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton74" runat="server" Text="B" GroupName="q19" OnCheckedChanged="RadioButton74_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton75" runat="server" Text="C" GroupName="q19" OnCheckedChanged="RadioButton75_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton76" runat="server" Text="D" GroupName="q19" OnCheckedChanged="RadioButton76_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq19" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq19_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq20" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q20:<asp:Image CssClass="IMGSTYLE" ID="Imq20" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm20" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton77" runat="server" Text="A" GroupName="q20" OnCheckedChanged="RadioButton77_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton78" runat="server" Text="B" GroupName="q20" OnCheckedChanged="RadioButton78_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton79" runat="server" Text="C" GroupName="q20" OnCheckedChanged="RadioButton79_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton80" runat="server" Text="D" GroupName="q20" OnCheckedChanged="RadioButton80_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq20" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq20_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq21" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q21:<asp:Image CssClass="IMGSTYLE" ID="Imq21" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm21" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton81" runat="server" Text="A" GroupName="q21" OnCheckedChanged="RadioButton81_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton82" runat="server" Text="B" GroupName="q21" OnCheckedChanged="RadioButton82_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton83" runat="server" Text="C" GroupName="q21" OnCheckedChanged="RadioButton83_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton84" runat="server" Text="D" GroupName="q21" OnCheckedChanged="RadioButton84_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq21" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq21_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq22" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q22:<asp:Image CssClass="IMGSTYLE" ID="Imq22" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm22" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton85" runat="server" Text="A" GroupName="q22" OnCheckedChanged="RadioButton85_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton86" runat="server" Text="B" GroupName="q22" OnCheckedChanged="RadioButton86_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton87" runat="server" Text="C" GroupName="q22" OnCheckedChanged="RadioButton87_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton88" runat="server" Text="D" GroupName="q22" OnCheckedChanged="RadioButton88_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq22" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq22_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq23" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q23:<asp:Image CssClass="IMGSTYLE" ID="Imq23" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm23" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton89" runat="server" Text="A" GroupName="q23" OnCheckedChanged="RadioButton89_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton90" runat="server" Text="B" GroupName="q23" OnCheckedChanged="RadioButton90_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton91" runat="server" Text="C" GroupName="q23" OnCheckedChanged="RadioButton91_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton92" runat="server" Text="D" GroupName="q23" OnCheckedChanged="RadioButton92_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq23" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq23_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq24" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q24:<asp:Image CssClass="IMGSTYLE" ID="Imq24" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm24" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton93" runat="server" Text="A" GroupName="q24" OnCheckedChanged="RadioButton93_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton94" runat="server" Text="B" GroupName="q24" OnCheckedChanged="RadioButton94_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton95" runat="server" Text="C" GroupName="q24" OnCheckedChanged="RadioButton95_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton96" runat="server" Text="D" GroupName="q24" OnCheckedChanged="RadioButton96_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq24" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq24_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq25" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q25:<asp:Image CssClass="IMGSTYLE" ID="Imq25" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm25" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton97" runat="server" Text="A" GroupName="q25" OnCheckedChanged="RadioButton97_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton98" runat="server" Text="B" GroupName="q25" OnCheckedChanged="RadioButton98_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton99" runat="server" Text="C" GroupName="q25" OnCheckedChanged="RadioButton99_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton100" runat="server" Text="D" GroupName="q25" OnCheckedChanged="RadioButton100_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq25" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq25_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq26" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q26:<asp:Image CssClass="IMGSTYLE" ID="Imq26" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm26" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton101" runat="server" Text="A" GroupName="q26" OnCheckedChanged="RadioButton101_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton102" runat="server" Text="B" GroupName="q26" OnCheckedChanged="RadioButton102_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton103" runat="server" Text="C" GroupName="q26" OnCheckedChanged="RadioButton103_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton104" runat="server" Text="D" GroupName="q26" OnCheckedChanged="RadioButton104_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq26" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq26_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq27" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q27:<asp:Image CssClass="IMGSTYLE" ID="Imq27" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm27" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton105" runat="server" Text="A" GroupName="q27" OnCheckedChanged="RadioButton105_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton106" runat="server" Text="B" GroupName="q27" OnCheckedChanged="RadioButton106_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton107" runat="server" Text="C" GroupName="q27" OnCheckedChanged="RadioButton107_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton108" runat="server" Text="D" GroupName="q27" OnCheckedChanged="RadioButton108_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq27" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq27_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq28" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q28:<asp:Image CssClass="IMGSTYLE" ID="Imq28" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm28" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton109" runat="server" Text="A" GroupName="q28" OnCheckedChanged="RadioButton109_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton110" runat="server" Text="B" GroupName="q28" OnCheckedChanged="RadioButton110_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton111" runat="server" Text="C" GroupName="q28" OnCheckedChanged="RadioButton111_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton112" runat="server" Text="D" GroupName="q28" OnCheckedChanged="RadioButton112_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq28" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq28_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq29" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q29:<asp:Image CssClass="IMGSTYLE" ID="Imq29" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm29" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton113" runat="server" Text="A" GroupName="q29" OnCheckedChanged="RadioButton113_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton114" runat="server" Text="B" GroupName="q29" OnCheckedChanged="RadioButton114_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton115" runat="server" Text="C" GroupName="q29" OnCheckedChanged="RadioButton115_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton116" runat="server" Text="D" GroupName="q29" OnCheckedChanged="RadioButton116_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq29" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq29_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq30" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q30:<asp:Image CssClass="IMGSTYLE" ID="Imq30" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm30" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton117" runat="server" Text="A" GroupName="q30" OnCheckedChanged="RadioButton117_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton118" runat="server" Text="B" GroupName="q30" OnCheckedChanged="RadioButton118_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton119" runat="server" Text="C" GroupName="q30" OnCheckedChanged="RadioButton119_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton120" runat="server" Text="D" GroupName="q30" OnCheckedChanged="RadioButton120_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq30" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq30_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq31" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q31:<asp:Image CssClass="IMGSTYLE" ID="Imq31" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm31" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton121" runat="server" Text="A" GroupName="q31" OnCheckedChanged="RadioButton121_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton122" runat="server" Text="B" GroupName="q31" OnCheckedChanged="RadioButton122_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton123" runat="server" Text="C" GroupName="q31" OnCheckedChanged="RadioButton123_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton124" runat="server" Text="D" GroupName="q31" OnCheckedChanged="RadioButton124_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq31" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq31_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq32" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q32:<asp:Image CssClass="IMGSTYLE" ID="Imq32" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm32" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton125" runat="server" Text="A" GroupName="q32" OnCheckedChanged="RadioButton125_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton126" runat="server" Text="B" GroupName="q32" OnCheckedChanged="RadioButton126_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton127" runat="server" Text="C" GroupName="q32" OnCheckedChanged="RadioButton127_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton128" runat="server" Text="D" GroupName="q32" OnCheckedChanged="RadioButton128_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq32" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq32_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq33" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q33:<asp:Image CssClass="IMGSTYLE" ID="Imq33" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm33" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton129" runat="server" Text="A" GroupName="q33" OnCheckedChanged="RadioButton129_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton130" runat="server" Text="B" GroupName="q33" OnCheckedChanged="RadioButton130_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton131" runat="server" Text="C" GroupName="q33" OnCheckedChanged="RadioButton131_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton132" runat="server" Text="D" GroupName="q33" OnCheckedChanged="RadioButton132_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq33" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq33_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq34" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q34:<asp:Image CssClass="IMGSTYLE" ID="Imq34" runat="server" />

                    </div>
                    <br />
                    <br />
                    <div id="qm34" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton133" runat="server" Text="A" GroupName="q34" OnCheckedChanged="RadioButton133_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton134" runat="server" Text="B" GroupName="q34" OnCheckedChanged="RadioButton134_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton135" runat="server" Text="C" GroupName="q34" OnCheckedChanged="RadioButton135_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton136" runat="server" Text="D" GroupName="q34" OnCheckedChanged="RadioButton136_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq34" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq34_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq35" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q35:<asp:Image CssClass="IMGSTYLE" ID="Imq35" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm35" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton137" runat="server" Text="A" GroupName="q35" OnCheckedChanged="RadioButton137_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton138" runat="server" Text="B" GroupName="q35" OnCheckedChanged="RadioButton138_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton139" runat="server" Text="C" GroupName="q35" OnCheckedChanged="RadioButton139_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton140" runat="server" Text="D" GroupName="q35" OnCheckedChanged="RadioButton140_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq35" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq35_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq36" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q36:<asp:Image CssClass="IMGSTYLE" ID="Imq36" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm36" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton141" runat="server" Text="A" GroupName="q36" OnCheckedChanged="RadioButton141_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton142" runat="server" Text="B" GroupName="q36" OnCheckedChanged="RadioButton142_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton143" runat="server" Text="C" GroupName="q36" OnCheckedChanged="RadioButton143_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton144" runat="server" Text="D" GroupName="q36" OnCheckedChanged="RadioButton144_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq36" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq36_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq37" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q37:
                    </div>
                    <asp:Image CssClass="IMGSTYLE" ID="Imq37" runat="server" /><br />
                    <br />
                    <div id="qm37" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton145" runat="server" Text="A" GroupName="q37" OnCheckedChanged="RadioButton145_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton146" runat="server" Text="B" GroupName="q37" OnCheckedChanged="RadioButton146_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton147" runat="server" Text="C" GroupName="q37" OnCheckedChanged="RadioButton147_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton148" runat="server" Text="D" GroupName="q37" OnCheckedChanged="RadioButton148_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq37" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq37_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq38" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q38:<asp:Image CssClass="IMGSTYLE" ID="Imq38" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm38" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton149" runat="server" Text="A" GroupName="q38" OnCheckedChanged="RadioButton149_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton150" runat="server" Text="B" GroupName="q38" OnCheckedChanged="RadioButton150_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton151" runat="server" Text="C" GroupName="q38" OnCheckedChanged="RadioButton151_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton152" runat="server" Text="D" GroupName="q38" OnCheckedChanged="RadioButton152_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq38" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq38_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq39" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q39:<asp:Image CssClass="IMGSTYLE" ID="Imq39" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm39" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton153" runat="server" Text="A" GroupName="q39" OnCheckedChanged="RadioButton153_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton154" runat="server" Text="B" GroupName="q39" OnCheckedChanged="RadioButton154_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton155" runat="server" Text="C" GroupName="q39" OnCheckedChanged="RadioButton155_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton156" runat="server" Text="D" GroupName="q39" OnCheckedChanged="RadioButton156_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq39" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq39_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelq40" runat="server" Visible="false" Font-Size="X-Large">
                    <div>
                        Q40:<asp:Image CssClass="IMGSTYLE" ID="Imq40" runat="server" />
                    </div>
                    <br />
                    <br />
                    <div id="qm40" runat="server">
                        <div>
                            <asp:RadioButton ID="RadioButton157" runat="server" Text="A" GroupName="q40" OnCheckedChanged="RadioButton157_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton158" runat="server" Text="B" GroupName="q40" OnCheckedChanged="RadioButton158_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton159" runat="server" Text="C" GroupName="q40" OnCheckedChanged="RadioButton159_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                            <asp:RadioButton ID="RadioButton160" runat="server" Text="D" GroupName="q40" OnCheckedChanged="RadioButton160_CheckedChanged" AutoPostBack="True" />
                            <br />
                            <br />
                        </div>
                        <div style="text-align: right">
                            <asp:Button ID="Bq40" runat="server" Text="Next" Width="220px" Font-Size="Large" OnClick="Bq40_Click" Visible="false" CssClass="BTN" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panel5" runat="server" Visible="false">
                    <h1>You have been banned</h1>
                </asp:Panel>

                <asp:Panel ID="Panel6" runat="server" Visible="false">
                    <h1>The Exam hasnt start yet it will start at
                        <asp:Label ID="lbltime" runat="server"></asp:Label></h1>
                </asp:Panel>

                <asp:Panel ID="Panel4" runat="server" Visible="false">
                    <h1>You Have Finshed Your Exam PLZ. Close The WIFI And Leave</h1>
                    <br />
                    <div style="text-align: right">
                        <asp:Button ID="btndown" runat="server" Text="Download File" Width="220px" Font-Size="Large" CssClass="BTN" OnClick="btndown_Click" Visible="False" />
                    </div>
                    <asp:TextBox ID="txtresult" runat="server" Enabled="False" Visible="false" Height="1000px" TextMode="MultiLine" Width="100%" Font-Size="Large" Font-Bold="True"></asp:TextBox>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btndown" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
