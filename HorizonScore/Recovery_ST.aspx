<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Recovery_ST.aspx.cs" Inherits="HorizonScore.Recovery_ST" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" type="text/css" />
    <link rel="stylesheet" href="style.css" />
    <title>Horizon Acadmy</title>
    <style type="text/css">
        .btnmrg {
            margin: 5px;
            width: 70px;
        }

        .auto-style2 {
            border-style: solid;
            border-color: inherit;
            border-width: 2px;
            font-size: large;
            font-family: 'Times New Roman';
            font-weight: 800;
            background-color: #28afdc;
        }

        .auto-style4 {
            height: 34px;
        }

        .sliderss {
            width: 100%;
            height: 600px;
            overflow: hidden;
            overflow-y: scroll;
        }

        .auto-style5 {
            height: 50px;
        }

        .auto-style6 {
            direction: ltr;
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
    <form id="form1" runat="server" style="width: 100%; text-align:center;vertical-align:central; background-color: #D5FFFF;">
        <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 90%; height: 90%; margin: 30px auto;" />
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <asp:Panel ID="Panelhaed" runat="server" Font-Size="X-Large">
            <table style="width: 100%;">
                <tr>
                    <td style="text-align: left" class="auto-style5">ID : 
                        <asp:Label ID="lblid" runat="server"></asp:Label>
                    </td>
                    <td style="text-align: right" class="auto-style5"><span style="font-family: Andalus;">
                        <asp:Label ID="lblname" runat="server"></asp:Label></span>
                        <span style="font-family: 'Times New Roman'; font: 700">اهلا و سهلا  </span>
                        &nbsp;</td>
                  
                </tr>
                <tr>
                    <td style="text-align: center" colspan="2">
                        <asp:Label ID="lblclassnum" runat="server"></asp:Label>
                        <asp:Label ID="lblentclass" runat="server" Visible="false"></asp:Label>
                    </td>
                      <td>
                        <asp:Button ID="Button1" runat="server" Text="Puple sheet" CssClass="asptoolbutton" OnClick="Button1_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="Panel1" runat="server" Visible="false">
            <%--labels--%>
            <asp:Label ID="lblfid" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblsttype" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwans" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblsthw" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblexamnumber" runat="server" Text="0"></asp:Label>
            <asp:Label ID="lbloldhwnum" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwmonth" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwtype" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwunit" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblHQN" runat="server" Text="0"></asp:Label>
            <%--lists--%>
            <asp:ListBox ID="lsclassQ" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lsclasscorrect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lsclasswrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lshwcorrect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lshwwrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lQpath" runat="server" Height="24px"></asp:ListBox>
        </asp:Panel>
        <hr />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                 <table style="width:100%; font-size: x-large; margin-left: 0px;" id ="tblfollow" runat="server" visible="true" class="asptoolbutton">
                                                                     <tr>
                                    <td colspan="5" style="text-align: center; width: 100%; font-size: xx-large;">
                                        <h2 class="asptoolbutton" style="font-size: xx-large; font-weight: bolder">متابعه المستوى</h2>
                                    </td>
                                </tr>
                                <tr style="height: 80px; text-align: center; background-color: #CEE7FF;" class="asptoollbl">
                                    <td style="width: 20%; font-size: xx-large;">
                                        <asp:Label ID="lblsubje1" runat="server" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                    <td style="width: 20%; font-size: xx-large;">
                                        <asp:Label ID="lblsubje2" runat="server" Font-Size="X-Large" ForeColor="#CA2800"></asp:Label></td>
                                    <td style="width: 20%; font-size: xx-large;">
                                        <asp:Label ID="lblsubje3" runat="server" Font-Size="X-Large"></asp:Label></td>
                                    <td style="width: 20%; font-size: xx-large;">
                                        <asp:Label ID="lblsubje4" runat="server" Font-Size="X-Large"></asp:Label></td>
                                    <td style="width: 20%; font-size: xx-large;">
                                        <asp:Label ID="lblsubje5" runat="server" Font-Size="X-Large" ForeColor="#DF2D00"></asp:Label></td>
                                </tr>
                                <tr style="height: 80px; text-align: center; background-color: #CAE4FF;" class="asptooltext">
                                    <td style="font-weight: bolder; font-size: xx-large;">
                                        <asp:Label ID="lblsubjeper1" runat="server" ForeColor="Black" Font-Bold="True" Font-Size="X-Large"></asp:Label></td>
                                    <td style="font-weight: bolder; font-size: xx-large;">
                                        <asp:Label ID="lblsubjeper2" runat="server" ForeColor="#C12600" Font-Size="X-Large"></asp:Label></td>
                                    <td style="font-weight: bolder; font-size: xx-large;">
                                        <asp:Label ID="lblsubjeper3" runat="server" ForeColor="#C12600" Font-Size="X-Large"></asp:Label></td>
                                    <td style="font-weight: bolder; font-size: xx-large;">
                                        <asp:Label ID="lblsubjeper4" runat="server" ForeColor="Black" Font-Size="X-Large"></asp:Label></td>
                                    <td style="font-weight: bolder; font-size: xx-large;">
                                        <asp:Label ID="lblsubjeper5" runat="server" ForeColor="#C12600" Font-Size="X-Large"></asp:Label></td>
                                </tr>
                </table>
                <table style="width: 100%" id="tbloldhw" runat="server" visible="true">              
                    <tr runat="server" visible="false" id="tduploadhw">
                        <td colspan="2">
                         
                        </td>
                    </tr>
                     <tr>
                        <td colspan="2" style="text-align: center">
                            <h2>مراجعة الواجب</h2>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 73%; border: solid 4px #000000; vertical-align: top;">
                            <span style="font-size: x-large">Q</span><asp:Label ID="lblQnum" runat="server" Font-Size="Larger"></asp:Label>
                            <br />
                            <br />
                            <asp:Image ID="Image1" runat="server" Width="100%" />
                            <br />
                            <br />
                            <br />
                            <table style="width: 100%;">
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
                            </table>
                            <br />
                            <table style="width: 100%;">
                                <tr>
                                    <td class="auto-style3">
                                        <div style="text-align: left">
                                            <asp:Button ID="Button2" runat="server" CssClass="asptoolbutton" Text="تخطي" OnClick="Button2_Click" />
                                        </div>
                                    </td>
                                    <td>
                                        <div style="text-align: right">
                                            <asp:Button ID="Button3" runat="server" CssClass="asptoolbutton" Text="تم الحل" OnClick="Button3_Click" />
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
                        </td>
                        <td style="text-align: center; border: solid 4px #000000; vertical-align: top;">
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
            </ContentTemplate>
        </asp:UpdatePanel>
        <table style="width: 100%;" runat="server" id="tblclassexam">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="width: 100%;">
                                <tr>
                                    <td style="border: solid 4px #000000; vertical-align: top; width: 73%">
                                        <asp:Panel ID="Panelq1" runat="server" Visible="true" Font-Size="X-Large">
                                            <div>
                                                Q<asp:Label ID="lblstartQ" runat="server" Text="1"></asp:Label>:<br />
                                                <asp:Image ID="Imq1" runat="server" Width="100%" />
                                            </div>
                                            <div id="divchose" runat="server" style="text-align:left">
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
                                                    <asp:Button ID="Bq1" runat="server" CssClass="asptoolbutton" Font-Size="Large" OnClick="Bq1_Click" Text="Next" Visible="true" />
                                                </div>
                                            </div>
                                            <div runat="server" id="divclassres">
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td class="auto-style3">
                                                            <div style="text-align: left">
                                                                <asp:Label ID="Label1" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: left">
                                                                <asp:Label ID="Label2" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style3">
                                                            <div style="text-align: left">
                                                                <asp:Label ID="LQnumb" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: left">
                                                                <asp:Label ID="Lresult" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style3">
                                                            <div style="text-align: left">
                                                                <asp:Label ID="LallQnum" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: left">
                                                                <asp:Label ID="Lallresult" runat="server" Font-Size="Larger"></asp:Label>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </asp:Panel>
                                    </td>
                                    <td style="text-align: center; border: solid 4px #000000; vertical-align: top;" runat="server" visible="false" id="tdclassbtn" class="auto-style6">
                                        <asp:Button ID="btnQC1" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC1_Click" Text="Q 1" />
                                        <asp:Button ID="btnQC2" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC2_Click" Text="Q 2" />
                                        <asp:Button ID="btnQC3" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC3_Click" Text="Q 3" />
                                        <asp:Button ID="btnQC4" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC4_Click" Text="Q 4" />
                                        <asp:Button ID="btnQC5" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC5_Click" Text="Q 5" />
                                        <asp:Button ID="btnQC6" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC6_Click" Text="Q 6" />
                                        <asp:Button ID="btnQC7" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC7_Click" Text="Q 7" />
                                        <asp:Button ID="btnQC8" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC8_Click" Text="Q 8" />
                                        <asp:Button ID="btnQC9" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC9_Click" Text="Q 9" />
                                        <asp:Button ID="btnQC10" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC10_Click" Text="Q 10" />
                                        <asp:Button ID="btnQC11" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC11_Click" Text="Q 11" />
                                        <asp:Button ID="btnQC12" runat="server" BackColor="#ff3300" CssClass="btnmrg" Visible="false" OnClick="btnQC12_Click" Text="Q 12" />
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
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <asp:Timer ID="Timersammary" runat="server" Enabled="False" Interval="5000" OnTick="Timersammary_Tick"></asp:Timer>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table style="width: 100%;" id="tbsammary" runat="server">
                    <tr>
                        <td colspan="2" style="width: 50%; border: solid 4px #000000; text-align: center;">
                            <div style="text-align: center; padding: 10px">
                                <asp:Label ID="lbllessonnames" runat="server" Font-Size="Larger"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 50%; border: solid 4px #000000; vertical-align: top;">

                            <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Image ID="imgexm" AlternateText="Class will start soon" runat="server" Width="100%" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="Timersammary" EventName="Tick" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div style="text-align: right">
                                        <asp:Button ID="Button5" runat="server" CssClass="asptoolbutton" Text="تم الاستيعاب" />
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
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
            </ContentTemplate>
        </asp:UpdatePanel>
        <table style="width: 100%;" id="tbldownload" runat="server" visible="true">
            <tr>
                <td style="text-align: center">
                    <h2>تنزيل الواجب
                    </h2>
                </td>
            </tr>
            <tr>
                <td style="text-align: center">
                    <asp:Button ID="btndownloadHW" runat="server" CssClass="auto-style2" Text="Download Home work" Width="230px" OnClick="btndownloadHW_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btndownloadSM" runat="server" CssClass="auto-style2" Text="Download Summary" Width="230px" OnClick="btndownloadSM_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btndownloadEX" runat="server" CssClass="auto-style2" Text="Download Examples" Width="230px" OnClick="btndownloadEX_Click" />
                    <br />
                </td>
            </tr>
        </table>
        <asp:Panel ID="Panel2" runat="server" BackColor="#706B69" ForeColor="White">
            <footer style="font-family: 'Times New Roman'; font-size: large;">
                <div style="font-size: 15px;">
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <h3>
                                    <img alt="" src="datay/home.png" />&nbsp;&nbsp;<span style="vertical-align: 60%;">Ezat secondary school ST.Sirs ellyan ,Menoufia</span></h3>
                            </td>
                            <td>
                                <h3>
                                    <img alt="" src="datay/tele.png" />&nbsp;&nbsp;<span style="vertical-align: 60%;">01206066110 - 01113984978</span></h3>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <h3>
                                    <img alt="" src="datay/whats.png" />&nbsp;&nbsp;<span style="vertical-align: 60%;">01206066110 - 01113984978</span></h3>
                            </td>
                            <td>
                                <h3>
                                    <img alt="" src="datay/email.png" />&nbsp;&nbsp;<span style="vertical-align: 60%;">HorizonSirsEllyan@gmail.com</span></h3>
                            </td>
                        </tr>
                    </table>
                </div>
                <div style="text-align: center">
                    <a rel="nofollow" target="_blank" href="https://web.facebook.com/HORIZON.Math">
                        <img src="datay/face.png" alt="Horizon Acadmy" title="Horizon Acadmy" /></a>
                    <a rel="nofollow" target="_blank" href="https://www.youtube.com/c/HORIZONGROUP1">
                        <img src="datay/youtube.png" alt="Horizon Acadmy" title="Horizon Acadmy" /></a>
                </div>
                <div style="text-align: center">
                    <h4>Copyright preserved to Horizon Acadmy © 2022</h4>
                    <h5>Disigned and development by Horizon</h5>
                </div>
            </footer>
        </asp:Panel>
    </form>
</body>
</html>
