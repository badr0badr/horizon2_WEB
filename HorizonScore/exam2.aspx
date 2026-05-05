<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="exam2.aspx.cs" Inherits="HorizonScore.exam2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Horizon EXAM</title>
    <meta charset="utf-8" />
    <style>
        .BTN {
            background-color: #28AFDC;
            border: solid medium #000000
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
        <asp:Timer ID="Timer_update" runat="server" OnTick="Timer2_Tick" Interval="5000" Enabled="false"></asp:Timer>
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

        <asp:UpdatePanel ID="Uptlabl" runat="server" UpdateMode="Always" Visible="true">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Timerr" EventName="Tick" />
                <asp:AsyncPostBackTrigger ControlID="Timer_update" EventName="Tick" />
            </Triggers>
            <ContentTemplate>
                <div style="text-align: center;">
                    <h2>
                        <asp:Label ID="Ltime" runat="server" Text=""></asp:Label>
                    </h2>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:Panel ID="Panelcheack" runat="server">
            Enter Your ID :&nbsp;&nbsp;&nbsp; &nbsp;<asp:TextBox ID="txtcheckid" runat="server" BorderStyle="Inset" Font-Names="Times New Roman" MaxLength="5"></asp:TextBox>
            &nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;<asp:Button ID="btncheckid" runat="server" Text="Submit" OnClick="Btncheckid_Click" Style="height: 29px" BackColor="#28AFDC" BorderColor="#000000" />
            &nbsp;&nbsp;&nbsp; &nbsp;<asp:Label ID="Label6" runat="server"></asp:Label>
        </asp:Panel>

        <asp:UpdatePanel ID="UpQustions" runat="server" BackColor="#DADADA" Width="1500px" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="PanelQANS" runat="server" Font-Size="X-Large" Visible="false">
                    <asp:ListBox ID="lbxQ" runat="server" Width="42px" Height="42px" Visible="False"></asp:ListBox>
                    <asp:Label ID="lblsum" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblsttype" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblHQN" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lbltimeout" runat="server" Text="N" Visible="False"></asp:Label>
                    <asp:Label ID="lblprestart" runat="server" Text="0" Visible="False"></asp:Label>
                    <asp:Label ID="lblentercheak" runat="server" Text="N" Visible="False"></asp:Label>
                </asp:Panel>
                <asp:Panel ID="Panelq1" runat="server" Visible="false"  Font-Size="X-Large">
                    <div>
                        Q<asp:Label ID="lblstartQ" runat="server" Text="1"></asp:Label>
                        :<asp:Image ID="Imq1" runat="server" CssClass="IMGSTYLE" />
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
                        <asp:Button ID="btndown" runat="server" Text="Download File" Width="220px" Font-Size="Large" CssClass="BTN" OnClick="btndown_Click" />
                    </div>
                    <asp:TextBox ID="txtresult" runat="server" Enabled="False" Visible="false" Height="1000px" TextMode="MultiLine" Width="970px" Font-Size="Large" Font-Bold="True"></asp:TextBox>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btndown" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
