<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="studprofile.aspx.cs" Inherits="HorizonScore.studprofile" %>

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
    </style>
</head>
<body>
   <%-- <script type="text/javascript">
        window.addEventListener('beforeunload', () => {
            event.preventDefault();
        event.returnValue = "";
        })
    </script>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>--%>
    <form id="form1" runat="server" style="width: 100%; text-align:center; v; background-color: #E1F0FF;">
        <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 90%; height: 90%; margin: 30px auto;" />
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <asp:Panel ID="Panelhaed" runat="server" Font-Size="X-Large">
            <table style="width: 100%;">
                <tr>
                    <td style="text-align: left" class="auto-style5">ID : 
                        <asp:Label ID="Label4" runat="server"></asp:Label>
                    </td>
                    <td style="text-align: right" class="auto-style5"><span style="font-family: Andalus;">
                        <asp:Label ID="Label3" runat="server"></asp:Label></span>
                        <span style="font-family: 'Times New Roman'; font: 700">اهلا و سهلا</span>

                    </td>
                </tr>
                <tr>
                     <td>
                        <asp:Button ID="Button7" runat="server" Text="Main-Page" CssClass="asptoolbutton" OnClick="Button7_Click" />
                    </td>
                    <td style="text-align: center">
                        <asp:Label ID="lblclassnum" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Button ID="Button4" runat="server" Text="Puple sheet" CssClass="asptoolbutton" OnClick="Button4_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="Panel1" runat="server" Visible="false">
            <%--labels--%>
            <asp:Label ID="lblentclass" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwmonth" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwnum" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwtype" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwans" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwunit" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwrevnum" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lbloldhwrevmonth" runat="server" Text="N"></asp:Label>
            <asp:Label ID="lblsum" runat="server" Text="0" Visible="False"></asp:Label>
            <asp:Label ID="lblsttype" runat="server" Text="N" Visible="False"></asp:Label>
            <asp:Label ID="lblHQN" runat="server" Text="0" Visible="False"></asp:Label>
            <asp:Label ID="lblspicialclass" runat="server" Text="N" Visible="False"></asp:Label>
            <asp:Label ID="lblfid" runat="server" Text="N" Visible="False"></asp:Label>
            <asp:Label ID="lblohwnr" runat="server" Text="N" Visible="False"></asp:Label>
            <asp:Label ID="lblohwmn" runat="server" Text="N" Visible="False"></asp:Label>
            <%--lists--%>
            <asp:ListBox ID="lcrorect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lclasscorrect" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lclasswrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lwrong" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lpath" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lclasspath" runat="server" Height="24px"></asp:ListBox>
            <asp:ListBox ID="lbxQ" runat="server" Height="24px" Visible="False"></asp:ListBox>
            <asp:ListBox ID="listclassunits" runat="server" Height="24px" Visible="False"></asp:ListBox>
            <asp:ListBox ID="listunitspercent" runat="server" Height="24px" Visible="False"></asp:ListBox>
        </asp:Panel>
        <hr />
        <table style="width: 100%;" id="tblnewhw" runat="server" visible="true">
            <tr>
                <td style="text-align: center" class="auto-style4">
                    <h2>الواجب</h2>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:FileUpload ID="FileUpload1" runat="server" Visible="false" CssClass="auto-style2" Width="450px" Height="40px" />
                    &nbsp;&nbsp;&nbsp;
                            
                            &nbsp;<asp:Label ID="lblerrornewhw" runat="server" BackColor="White" Font-Size="Large" ForeColor="Red" Text="برجاء اعادة رفع الواجب الصحيح" Visible="False"></asp:Label>
                    <asp:Label ID="lblerrornewhw0" runat="server" BackColor="White" Font-Size="Large" ForeColor="Red" Text="ملف خطأ" Visible="false"></asp:Label>
                            <div class="radiobody" runat="server" id="radiobody">
                                <div class="containor">
                                    <div class="radiorow">
                                        <label>Q1 : </label>
                                        <asp:RadioButton ID="hwa1" runat="server" Text="A" GroupName="hwq1" />
                                        <asp:RadioButton ID="hwb1" runat="server" Text="B" GroupName="hwq1" />
                                        <asp:RadioButton ID="hwc1" runat="server" Text="C" GroupName="hwq1" />
                                        <asp:RadioButton ID="hwd1" runat="server" Text="D" GroupName="hwq1" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q2 : </label>
                                        <asp:RadioButton ID="hwa2" runat="server" Text="A" GroupName="hwq2" />
                                        <asp:RadioButton ID="hwb2" runat="server" Text="B" GroupName="hwq2" />
                                        <asp:RadioButton ID="hwc2" runat="server" Text="C" GroupName="hwq2" />
                                        <asp:RadioButton ID="hwd2" runat="server" Text="D" GroupName="hwq2" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q3 : </label>
                                        <asp:RadioButton ID="hwa3" runat="server" Text="A" GroupName="hwq3" />
                                        <asp:RadioButton ID="hwb3" runat="server" Text="B" GroupName="hwq3" />
                                        <asp:RadioButton ID="hwc3" runat="server" Text="C" GroupName="hwq3" />
                                        <asp:RadioButton ID="hwd3" runat="server" Text="D" GroupName="hwq3" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q4 : </label>
                                        <asp:RadioButton ID="hwa4" runat="server" Text="A" GroupName="hwq4" />
                                        <asp:RadioButton ID="hwb4" runat="server" Text="B" GroupName="hwq4" />
                                        <asp:RadioButton ID="hwc4" runat="server" Text="C" GroupName="hwq4" />
                                        <asp:RadioButton ID="hwd4" runat="server" Text="D" GroupName="hwq4" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q5 : </label>
                                        <asp:RadioButton ID="hwa5" runat="server" Text="A" GroupName="hwq5" />
                                        <asp:RadioButton ID="hwb5" runat="server" Text="B" GroupName="hwq5" />
                                        <asp:RadioButton ID="hwc5" runat="server" Text="C" GroupName="hwq5" />
                                        <asp:RadioButton ID="hwd5" runat="server" Text="D" GroupName="hwq5" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q6 : </label>
                                        <asp:RadioButton ID="hwa6" runat="server" Text="A" GroupName="hwq6" />
                                        <asp:RadioButton ID="hwb6" runat="server" Text="B" GroupName="hwq6" />
                                        <asp:RadioButton ID="hwc6" runat="server" Text="C" GroupName="hwq6" />
                                        <asp:RadioButton ID="hwd6" runat="server" Text="D" GroupName="hwq6" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q7 : </label>
                                        <asp:RadioButton ID="hwa7" runat="server" Text="A" GroupName="hwq7" />
                                        <asp:RadioButton ID="hwb7" runat="server" Text="B" GroupName="hwq7" />
                                        <asp:RadioButton ID="hwc7" runat="server" Text="C" GroupName="hwq7" />
                                        <asp:RadioButton ID="hwd7" runat="server" Text="D" GroupName="hwq7" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q8 : </label>
                                        <asp:RadioButton ID="hwa8" runat="server" Text="A" GroupName="hwq8" />
                                        <asp:RadioButton ID="hwb8" runat="server" Text="B" GroupName="hwq8" />
                                        <asp:RadioButton ID="hwc8" runat="server" Text="C" GroupName="hwq8" />
                                        <asp:RadioButton ID="hwd8" runat="server" Text="D" GroupName="hwq8" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q9 : </label>
                                        <asp:RadioButton ID="hwa9" runat="server" Text="A" GroupName="hwq9" />
                                        <asp:RadioButton ID="hwb9" runat="server" Text="B" GroupName="hwq9" />
                                        <asp:RadioButton ID="hwc9" runat="server" Text="C" GroupName="hwq9" />
                                        <asp:RadioButton ID="hwd9" runat="server" Text="D" GroupName="hwq9" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q10 : </label>
                                        <asp:RadioButton ID="hwa10" runat="server" Text="A" GroupName="hwq10" />
                                        <asp:RadioButton ID="hwb10" runat="server" Text="B" GroupName="hwq10" />
                                        <asp:RadioButton ID="hwc10" runat="server" Text="C" GroupName="hwq10" />
                                        <asp:RadioButton ID="hwd10" runat="server" Text="D" GroupName="hwq10" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q11 : </label>
                                        <asp:RadioButton ID="hwa11" runat="server" Text="A" GroupName="hwq11" />
                                        <asp:RadioButton ID="hwb11" runat="server" Text="B" GroupName="hwq11" />
                                        <asp:RadioButton ID="hwc11" runat="server" Text="C" GroupName="hwq11" />
                                        <asp:RadioButton ID="hwd11" runat="server" Text="D" GroupName="hwq11" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q12 : </label>
                                        <asp:RadioButton ID="hwa12" runat="server" Text="A" GroupName="hwq12" />
                                        <asp:RadioButton ID="hwb12" runat="server" Text="B" GroupName="hwq12" />
                                        <asp:RadioButton ID="hwc12" runat="server" Text="C" GroupName="hwq12" />
                                        <asp:RadioButton ID="hwd12" runat="server" Text="D" GroupName="hwq12" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q13 : </label>
                                        <asp:RadioButton ID="hwa13" runat="server" Text="A" GroupName="hwq13" />
                                        <asp:RadioButton ID="hwb13" runat="server" Text="B" GroupName="hwq13" />
                                        <asp:RadioButton ID="hwc13" runat="server" Text="C" GroupName="hwq13" />
                                        <asp:RadioButton ID="hwd13" runat="server" Text="D" GroupName="hwq13" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q14 : </label>
                                        <asp:RadioButton ID="hwa14" runat="server" Text="A" GroupName="hwq14" />
                                        <asp:RadioButton ID="hwb14" runat="server" Text="B" GroupName="hwq14" />
                                        <asp:RadioButton ID="hwc14" runat="server" Text="C" GroupName="hwq14" />
                                        <asp:RadioButton ID="hwd14" runat="server" Text="D" GroupName="hwq14" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q15 : </label>
                                        <asp:RadioButton ID="hwa15" runat="server" Text="A" GroupName="hwq15" />
                                        <asp:RadioButton ID="hwb15" runat="server" Text="B" GroupName="hwq15" />
                                        <asp:RadioButton ID="hwc15" runat="server" Text="C" GroupName="hwq15" />
                                        <asp:RadioButton ID="hwd15" runat="server" Text="D" GroupName="hwq15" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q16 : </label>
                                        <asp:RadioButton ID="hwa16" runat="server" Text="A" GroupName="hwq16" />
                                        <asp:RadioButton ID="hwb16" runat="server" Text="B" GroupName="hwq16" />
                                        <asp:RadioButton ID="hwc16" runat="server" Text="C" GroupName="hwq16" />
                                        <asp:RadioButton ID="hwd16" runat="server" Text="D" GroupName="hwq16" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q17 : </label>
                                        <asp:RadioButton ID="hwa17" runat="server" Text="A" GroupName="hwq17" />
                                        <asp:RadioButton ID="hwb17" runat="server" Text="B" GroupName="hwq17" />
                                        <asp:RadioButton ID="hwc17" runat="server" Text="C" GroupName="hwq17" />
                                        <asp:RadioButton ID="hwd17" runat="server" Text="D" GroupName="hwq17" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q18 : </label>
                                        <asp:RadioButton ID="hwa18" runat="server" Text="A" GroupName="hwq18" />
                                        <asp:RadioButton ID="hwb18" runat="server" Text="B" GroupName="hwq18" />
                                        <asp:RadioButton ID="hwc18" runat="server" Text="C" GroupName="hwq18" />
                                        <asp:RadioButton ID="hwd18" runat="server" Text="D" GroupName="hwq18" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q19 : </label>
                                        <asp:RadioButton ID="hwa19" runat="server" Text="A" GroupName="hwq19" />
                                        <asp:RadioButton ID="hwb19" runat="server" Text="B" GroupName="hwq19" />
                                        <asp:RadioButton ID="hwc19" runat="server" Text="C" GroupName="hwq19" />
                                        <asp:RadioButton ID="hwd19" runat="server" Text="D" GroupName="hwq19" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q20 : </label>
                                        <asp:RadioButton ID="hwa20" runat="server" Text="A" GroupName="hwq20" />
                                        <asp:RadioButton ID="hwb20" runat="server" Text="B" GroupName="hwq20" />
                                        <asp:RadioButton ID="hwc20" runat="server" Text="C" GroupName="hwq20" />
                                        <asp:RadioButton ID="hwd20" runat="server" Text="D" GroupName="hwq20" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q21 : </label>
                                        <asp:RadioButton ID="hwa21" runat="server" Text="A" GroupName="hwq21" />
                                        <asp:RadioButton ID="hwb21" runat="server" Text="B" GroupName="hwq21" />
                                        <asp:RadioButton ID="hwc21" runat="server" Text="C" GroupName="hwq21" />
                                        <asp:RadioButton ID="hwd21" runat="server" Text="D" GroupName="hwq21" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q22 : </label>
                                        <asp:RadioButton ID="hwa22" runat="server" Text="A" GroupName="hwq22" />
                                        <asp:RadioButton ID="hwb22" runat="server" Text="B" GroupName="hwq22" />
                                        <asp:RadioButton ID="hwc22" runat="server" Text="C" GroupName="hwq22" />
                                        <asp:RadioButton ID="hwd22" runat="server" Text="D" GroupName="hwq22" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q23 : </label>
                                        <asp:RadioButton ID="hwa23" runat="server" Text="A" GroupName="hwq23" />
                                        <asp:RadioButton ID="hwb23" runat="server" Text="B" GroupName="hwq23" />
                                        <asp:RadioButton ID="hwc23" runat="server" Text="C" GroupName="hwq23" />
                                        <asp:RadioButton ID="hwd23" runat="server" Text="D" GroupName="hwq23" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q24 : </label>
                                        <asp:RadioButton ID="hwa24" runat="server" Text="A" GroupName="hwq24" />
                                        <asp:RadioButton ID="hwb24" runat="server" Text="B" GroupName="hwq24" />
                                        <asp:RadioButton ID="hwc24" runat="server" Text="C" GroupName="hwq24" />
                                        <asp:RadioButton ID="hwd24" runat="server" Text="D" GroupName="hwq24" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q25 : </label>
                                        <asp:RadioButton ID="hwa25" runat="server" Text="A" GroupName="hwq25" />
                                        <asp:RadioButton ID="hwb25" runat="server" Text="B" GroupName="hwq25" />
                                        <asp:RadioButton ID="hwc25" runat="server" Text="C" GroupName="hwq25" />
                                        <asp:RadioButton ID="hwd25" runat="server" Text="D" GroupName="hwq25" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q26 : </label>
                                        <asp:RadioButton ID="hwa26" runat="server" Text="A" GroupName="hwq26" />
                                        <asp:RadioButton ID="hwb26" runat="server" Text="B" GroupName="hwq26" />
                                        <asp:RadioButton ID="hwc26" runat="server" Text="C" GroupName="hwq26" />
                                        <asp:RadioButton ID="hwd26" runat="server" Text="D" GroupName="hwq26" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q27 : </label>
                                        <asp:RadioButton ID="hwa27" runat="server" Text="A" GroupName="hwq27" />
                                        <asp:RadioButton ID="hwb27" runat="server" Text="B" GroupName="hwq27" />
                                        <asp:RadioButton ID="hwc27" runat="server" Text="C" GroupName="hwq27" />
                                        <asp:RadioButton ID="hwd27" runat="server" Text="D" GroupName="hwq27" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q28 : </label>
                                        <asp:RadioButton ID="hwa28" runat="server" Text="A" GroupName="hwq28" />
                                        <asp:RadioButton ID="hwb28" runat="server" Text="B" GroupName="hwq28" />
                                        <asp:RadioButton ID="hwc28" runat="server" Text="C" GroupName="hwq28" />
                                        <asp:RadioButton ID="hwd28" runat="server" Text="D" GroupName="hwq28" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q29 : </label>
                                        <asp:RadioButton ID="hwa29" runat="server" Text="A" GroupName="hwq29" />
                                        <asp:RadioButton ID="hwb29" runat="server" Text="B" GroupName="hwq29" />
                                        <asp:RadioButton ID="hwc29" runat="server" Text="C" GroupName="hwq29" />
                                        <asp:RadioButton ID="hwd29" runat="server" Text="D" GroupName="hwq29" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q30 : </label>
                                        <asp:RadioButton ID="hwa30" runat="server" Text="A" GroupName="hwq30" />
                                        <asp:RadioButton ID="hwb30" runat="server" Text="B" GroupName="hwq30" />
                                        <asp:RadioButton ID="hwc30" runat="server" Text="C" GroupName="hwq30" />
                                        <asp:RadioButton ID="hwd30" runat="server" Text="D" GroupName="hwq30" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q31 : </label>
                                        <asp:RadioButton ID="hwa31" runat="server" Text="A" GroupName="hwq31" />
                                        <asp:RadioButton ID="hwb31" runat="server" Text="B" GroupName="hwq31" />
                                        <asp:RadioButton ID="hwc31" runat="server" Text="C" GroupName="hwq31" />
                                        <asp:RadioButton ID="hwd31" runat="server" Text="D" GroupName="hwq31" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q32 : </label>
                                        <asp:RadioButton ID="hwa32" runat="server" Text="A" GroupName="hwq32" />
                                        <asp:RadioButton ID="hwb32" runat="server" Text="B" GroupName="hwq32" />
                                        <asp:RadioButton ID="hwc32" runat="server" Text="C" GroupName="hwq32" />
                                        <asp:RadioButton ID="hwd32" runat="server" Text="D" GroupName="hwq32" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q33 : </label>
                                        <asp:RadioButton ID="hwa33" runat="server" Text="A" GroupName="hwq33" />
                                        <asp:RadioButton ID="hwb33" runat="server" Text="B" GroupName="hwq33" />
                                        <asp:RadioButton ID="hwc33" runat="server" Text="C" GroupName="hwq33" />
                                        <asp:RadioButton ID="hwd33" runat="server" Text="D" GroupName="hwq33" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q34 : </label>
                                        <asp:RadioButton ID="hwa34" runat="server" Text="A" GroupName="hwq34" />
                                        <asp:RadioButton ID="hwb34" runat="server" Text="B" GroupName="hwq34" />
                                        <asp:RadioButton ID="hwc34" runat="server" Text="C" GroupName="hwq34" />
                                        <asp:RadioButton ID="hwd34" runat="server" Text="D" GroupName="hwq34" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q35 : </label>
                                        <asp:RadioButton ID="hwa35" runat="server" Text="A" GroupName="hwq35" />
                                        <asp:RadioButton ID="hwb35" runat="server" Text="B" GroupName="hwq35" />
                                        <asp:RadioButton ID="hwc35" runat="server" Text="C" GroupName="hwq35" />
                                        <asp:RadioButton ID="hwd35" runat="server" Text="D" GroupName="hwq35" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q36 : </label>
                                        <asp:RadioButton ID="hwa36" runat="server" Text="A" GroupName="hwq36" />
                                        <asp:RadioButton ID="hwb36" runat="server" Text="B" GroupName="hwq36" />
                                        <asp:RadioButton ID="hwc36" runat="server" Text="C" GroupName="hwq36" />
                                        <asp:RadioButton ID="hwd36" runat="server" Text="D" GroupName="hwq36" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q37 : </label>
                                        <asp:RadioButton ID="hwa37" runat="server" Text="A" GroupName="hwq37" />
                                        <asp:RadioButton ID="hwb37" runat="server" Text="B" GroupName="hwq37" />
                                        <asp:RadioButton ID="hwc37" runat="server" Text="C" GroupName="hwq37" />
                                        <asp:RadioButton ID="hwd37" runat="server" Text="D" GroupName="hwq37" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q38 : </label>
                                        <asp:RadioButton ID="hwa38" runat="server" Text="A" GroupName="hwq38" />
                                        <asp:RadioButton ID="hwb38" runat="server" Text="B" GroupName="hwq38" />
                                        <asp:RadioButton ID="hwc38" runat="server" Text="C" GroupName="hwq38" />
                                        <asp:RadioButton ID="hwd38" runat="server" Text="D" GroupName="hwq38" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q39 : </label>
                                        <asp:RadioButton ID="hwa39" runat="server" Text="A" GroupName="hwq39" />
                                        <asp:RadioButton ID="hwb39" runat="server" Text="B" GroupName="hwq39" />
                                        <asp:RadioButton ID="hwc39" runat="server" Text="C" GroupName="hwq39" />
                                        <asp:RadioButton ID="hwd39" runat="server" Text="D" GroupName="hwq39" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q40 : </label>
                                        <asp:RadioButton ID="hwa40" runat="server" Text="A" GroupName="hwq40" />
                                        <asp:RadioButton ID="hwb40" runat="server" Text="B" GroupName="hwq40" />
                                        <asp:RadioButton ID="hwc40" runat="server" Text="C" GroupName="hwq40" />
                                        <asp:RadioButton ID="hwd40" runat="server" Text="D" GroupName="hwq40" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q41 : </label>
                                        <asp:RadioButton ID="hwa41" runat="server" Text="A" GroupName="hwq41" />
                                        <asp:RadioButton ID="hwb41" runat="server" Text="B" GroupName="hwq41" />
                                        <asp:RadioButton ID="hwc41" runat="server" Text="C" GroupName="hwq41" />
                                        <asp:RadioButton ID="hwd41" runat="server" Text="D" GroupName="hwq41" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q42 : </label>
                                        <asp:RadioButton ID="hwa42" runat="server" Text="A" GroupName="hwq42" />
                                        <asp:RadioButton ID="hwb42" runat="server" Text="B" GroupName="hwq42" />
                                        <asp:RadioButton ID="hwc42" runat="server" Text="C" GroupName="hwq42" />
                                        <asp:RadioButton ID="hwd42" runat="server" Text="D" GroupName="hwq42" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q43 : </label>
                                        <asp:RadioButton ID="hwa43" runat="server" Text="A" GroupName="hwq43" />
                                        <asp:RadioButton ID="hwb43" runat="server" Text="B" GroupName="hwq43" />
                                        <asp:RadioButton ID="hwc43" runat="server" Text="C" GroupName="hwq43" />
                                        <asp:RadioButton ID="hwd43" runat="server" Text="D" GroupName="hwq43" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q44 : </label>
                                        <asp:RadioButton ID="hwa44" runat="server" Text="A" GroupName="hwq44" />
                                        <asp:RadioButton ID="hwb44" runat="server" Text="B" GroupName="hwq44" />
                                        <asp:RadioButton ID="hwc44" runat="server" Text="C" GroupName="hwq44" />
                                        <asp:RadioButton ID="hwd44" runat="server" Text="D" GroupName="hwq44" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q45 : </label>
                                        <asp:RadioButton ID="hwa45" runat="server" Text="A" GroupName="hwq45" />
                                        <asp:RadioButton ID="hwb45" runat="server" Text="B" GroupName="hwq45" />
                                        <asp:RadioButton ID="hwc45" runat="server" Text="C" GroupName="hwq45" />
                                        <asp:RadioButton ID="hwd45" runat="server" Text="D" GroupName="hwq45" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q46 : </label>
                                        <asp:RadioButton ID="hwa46" runat="server" Text="A" GroupName="hwq46" />
                                        <asp:RadioButton ID="hwb46" runat="server" Text="B" GroupName="hwq46" />
                                        <asp:RadioButton ID="hwc46" runat="server" Text="C" GroupName="hwq46" />
                                        <asp:RadioButton ID="hwd46" runat="server" Text="D" GroupName="hwq46" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q47 : </label>
                                        <asp:RadioButton ID="hwa47" runat="server" Text="A" GroupName="hwq47" />
                                        <asp:RadioButton ID="hwb47" runat="server" Text="B" GroupName="hwq47" />
                                        <asp:RadioButton ID="hwc47" runat="server" Text="C" GroupName="hwq47" />
                                        <asp:RadioButton ID="hwd47" runat="server" Text="D" GroupName="hwq47" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q48 : </label>
                                        <asp:RadioButton ID="hwa48" runat="server" Text="A" GroupName="hwq48" />
                                        <asp:RadioButton ID="hwb48" runat="server" Text="B" GroupName="hwq48" />
                                        <asp:RadioButton ID="hwc48" runat="server" Text="C" GroupName="hwq48" />
                                        <asp:RadioButton ID="hwd48" runat="server" Text="D" GroupName="hwq48" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q49 : </label>
                                        <asp:RadioButton ID="hwa49" runat="server" Text="A" GroupName="hwq49" />
                                        <asp:RadioButton ID="hwb49" runat="server" Text="B" GroupName="hwq49" />
                                        <asp:RadioButton ID="hwc49" runat="server" Text="C" GroupName="hwq49" />
                                        <asp:RadioButton ID="hwd49" runat="server" Text="D" GroupName="hwq49" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q50 : </label>
                                        <asp:RadioButton ID="hwa50" runat="server" Text="A" GroupName="hwq50" />
                                        <asp:RadioButton ID="hwb50" runat="server" Text="B" GroupName="hwq50" />
                                        <asp:RadioButton ID="hwc50" runat="server" Text="C" GroupName="hwq50" />
                                        <asp:RadioButton ID="hwd50" runat="server" Text="D" GroupName="hwq50" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q51 : </label>
                                        <asp:RadioButton ID="hwa51" runat="server" Text="A" GroupName="hwq51" />
                                        <asp:RadioButton ID="hwb51" runat="server" Text="B" GroupName="hwq51" />
                                        <asp:RadioButton ID="hwc51" runat="server" Text="C" GroupName="hwq51" />
                                        <asp:RadioButton ID="hwd51" runat="server" Text="D" GroupName="hwq51" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q52 : </label>
                                        <asp:RadioButton ID="hwa52" runat="server" Text="A" GroupName="hwq52" />
                                        <asp:RadioButton ID="hwb52" runat="server" Text="B" GroupName="hwq52" />
                                        <asp:RadioButton ID="hwc52" runat="server" Text="C" GroupName="hwq52" />
                                        <asp:RadioButton ID="hwd52" runat="server" Text="D" GroupName="hwq52" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q53 : </label>
                                        <asp:RadioButton ID="hwa53" runat="server" Text="A" GroupName="hwq53" />
                                        <asp:RadioButton ID="hwb53" runat="server" Text="B" GroupName="hwq53" />
                                        <asp:RadioButton ID="hwc53" runat="server" Text="C" GroupName="hwq53" />
                                        <asp:RadioButton ID="hwd53" runat="server" Text="D" GroupName="hwq53" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q54 : </label>
                                        <asp:RadioButton ID="hwa54" runat="server" Text="A" GroupName="hwq54" />
                                        <asp:RadioButton ID="hwb54" runat="server" Text="B" GroupName="hwq54" />
                                        <asp:RadioButton ID="hwc54" runat="server" Text="C" GroupName="hwq54" />
                                        <asp:RadioButton ID="hwd54" runat="server" Text="D" GroupName="hwq54" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q55 : </label>
                                        <asp:RadioButton ID="hwa55" runat="server" Text="A" GroupName="hwq55" />
                                        <asp:RadioButton ID="hwb55" runat="server" Text="B" GroupName="hwq55" />
                                        <asp:RadioButton ID="hwc55" runat="server" Text="C" GroupName="hwq55" />
                                        <asp:RadioButton ID="hwd55" runat="server" Text="D" GroupName="hwq55" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q56 : </label>
                                        <asp:RadioButton ID="hwa56" runat="server" Text="A" GroupName="hwq56" />
                                        <asp:RadioButton ID="hwb56" runat="server" Text="B" GroupName="hwq56" />
                                        <asp:RadioButton ID="hwc56" runat="server" Text="C" GroupName="hwq56" />
                                        <asp:RadioButton ID="hwd56" runat="server" Text="D" GroupName="hwq56" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q57 : </label>
                                        <asp:RadioButton ID="hwa57" runat="server" Text="A" GroupName="hwq57" />
                                        <asp:RadioButton ID="hwb57" runat="server" Text="B" GroupName="hwq57" />
                                        <asp:RadioButton ID="hwc57" runat="server" Text="C" GroupName="hwq57" />
                                        <asp:RadioButton ID="hwd57" runat="server" Text="D" GroupName="hwq57" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q58 : </label>
                                        <asp:RadioButton ID="hwa58" runat="server" Text="A" GroupName="hwq58" />
                                        <asp:RadioButton ID="hwb58" runat="server" Text="B" GroupName="hwq58" />
                                        <asp:RadioButton ID="hwc58" runat="server" Text="C" GroupName="hwq58" />
                                        <asp:RadioButton ID="hwd58" runat="server" Text="D" GroupName="hwq58" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q59 : </label>
                                        <asp:RadioButton ID="hwa59" runat="server" Text="A" GroupName="hwq59" />
                                        <asp:RadioButton ID="hwb59" runat="server" Text="B" GroupName="hwq59" />
                                        <asp:RadioButton ID="hwc59" runat="server" Text="C" GroupName="hwq59" />
                                        <asp:RadioButton ID="hwd59" runat="server" Text="D" GroupName="hwq59" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q60 : </label>
                                        <asp:RadioButton ID="hwa60" runat="server" Text="A" GroupName="hwq60" />
                                        <asp:RadioButton ID="hwb60" runat="server" Text="B" GroupName="hwq60" />
                                        <asp:RadioButton ID="hwc60" runat="server" Text="C" GroupName="hwq60" />
                                        <asp:RadioButton ID="hwd60" runat="server" Text="D" GroupName="hwq60" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q61 : </label>
                                        <asp:RadioButton ID="hwa61" runat="server" Text="A" GroupName="hwq61" />
                                        <asp:RadioButton ID="hwb61" runat="server" Text="B" GroupName="hwq61" />
                                        <asp:RadioButton ID="hwc61" runat="server" Text="C" GroupName="hwq61" />
                                        <asp:RadioButton ID="hwd61" runat="server" Text="D" GroupName="hwq61" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q62 : </label>
                                        <asp:RadioButton ID="hwa62" runat="server" Text="A" GroupName="hwq62" />
                                        <asp:RadioButton ID="hwb62" runat="server" Text="B" GroupName="hwq62" />
                                        <asp:RadioButton ID="hwc62" runat="server" Text="C" GroupName="hwq62" />
                                        <asp:RadioButton ID="hwd62" runat="server" Text="D" GroupName="hwq62" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q63 : </label>
                                        <asp:RadioButton ID="hwa63" runat="server" Text="A" GroupName="hwq63" />
                                        <asp:RadioButton ID="hwb63" runat="server" Text="B" GroupName="hwq63" />
                                        <asp:RadioButton ID="hwc63" runat="server" Text="C" GroupName="hwq63" />
                                        <asp:RadioButton ID="hwd63" runat="server" Text="D" GroupName="hwq63" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q64 : </label>
                                        <asp:RadioButton ID="hwa64" runat="server" Text="A" GroupName="hwq64" />
                                        <asp:RadioButton ID="hwb64" runat="server" Text="B" GroupName="hwq64" />
                                        <asp:RadioButton ID="hwc64" runat="server" Text="C" GroupName="hwq64" />
                                        <asp:RadioButton ID="hwd64" runat="server" Text="D" GroupName="hwq64" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q65 : </label>
                                        <asp:RadioButton ID="hwa65" runat="server" Text="A" GroupName="hwq65" />
                                        <asp:RadioButton ID="hwb65" runat="server" Text="B" GroupName="hwq65" />
                                        <asp:RadioButton ID="hwc65" runat="server" Text="C" GroupName="hwq65" />
                                        <asp:RadioButton ID="hwd65" runat="server" Text="D" GroupName="hwq65" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q66 : </label>
                                        <asp:RadioButton ID="hwa66" runat="server" Text="A" GroupName="hwq66" />
                                        <asp:RadioButton ID="hwb66" runat="server" Text="B" GroupName="hwq66" />
                                        <asp:RadioButton ID="hwc66" runat="server" Text="C" GroupName="hwq66" />
                                        <asp:RadioButton ID="hwd66" runat="server" Text="D" GroupName="hwq66" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q67 : </label>
                                        <asp:RadioButton ID="hwa67" runat="server" Text="A" GroupName="hwq67" />
                                        <asp:RadioButton ID="hwb67" runat="server" Text="B" GroupName="hwq67" />
                                        <asp:RadioButton ID="hwc67" runat="server" Text="C" GroupName="hwq67" />
                                        <asp:RadioButton ID="hwd67" runat="server" Text="D" GroupName="hwq67" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q68 : </label>
                                        <asp:RadioButton ID="hwa68" runat="server" Text="A" GroupName="hwq68" />
                                        <asp:RadioButton ID="hwb68" runat="server" Text="B" GroupName="hwq68" />
                                        <asp:RadioButton ID="hwc68" runat="server" Text="C" GroupName="hwq68" />
                                        <asp:RadioButton ID="hwd68" runat="server" Text="D" GroupName="hwq68" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q69 : </label>
                                        <asp:RadioButton ID="hwa69" runat="server" Text="A" GroupName="hwq69" />
                                        <asp:RadioButton ID="hwb69" runat="server" Text="B" GroupName="hwq69" />
                                        <asp:RadioButton ID="hwc69" runat="server" Text="C" GroupName="hwq69" />
                                        <asp:RadioButton ID="hwd69" runat="server" Text="D" GroupName="hwq69" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q70 : </label>
                                        <asp:RadioButton ID="hwa70" runat="server" Text="A" GroupName="hwq70" />
                                        <asp:RadioButton ID="hwb70" runat="server" Text="B" GroupName="hwq70" />
                                        <asp:RadioButton ID="hwc70" runat="server" Text="C" GroupName="hwq70" />
                                        <asp:RadioButton ID="hwd70" runat="server" Text="D" GroupName="hwq70" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q71 : </label>
                                        <asp:RadioButton ID="hwa71" runat="server" Text="A" GroupName="hwq71" />
                                        <asp:RadioButton ID="hwb71" runat="server" Text="B" GroupName="hwq71" />
                                        <asp:RadioButton ID="hwc71" runat="server" Text="C" GroupName="hwq71" />
                                        <asp:RadioButton ID="hwd71" runat="server" Text="D" GroupName="hwq71" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q72 : </label>
                                        <asp:RadioButton ID="hwa72" runat="server" Text="A" GroupName="hwq72" />
                                        <asp:RadioButton ID="hwb72" runat="server" Text="B" GroupName="hwq72" />
                                        <asp:RadioButton ID="hwc72" runat="server" Text="C" GroupName="hwq72" />
                                        <asp:RadioButton ID="hwd72" runat="server" Text="D" GroupName="hwq72" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q73 : </label>
                                        <asp:RadioButton ID="hwa73" runat="server" Text="A" GroupName="hwq73" />
                                        <asp:RadioButton ID="hwb73" runat="server" Text="B" GroupName="hwq73" />
                                        <asp:RadioButton ID="hwc73" runat="server" Text="C" GroupName="hwq73" />
                                        <asp:RadioButton ID="hwd73" runat="server" Text="D" GroupName="hwq73" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q74 : </label>
                                        <asp:RadioButton ID="hwa74" runat="server" Text="A" GroupName="hwq74" />
                                        <asp:RadioButton ID="hwb74" runat="server" Text="B" GroupName="hwq74" />
                                        <asp:RadioButton ID="hwc74" runat="server" Text="C" GroupName="hwq74" />
                                        <asp:RadioButton ID="hwd74" runat="server" Text="D" GroupName="hwq74" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q75 : </label>
                                        <asp:RadioButton ID="hwa75" runat="server" Text="A" GroupName="hwq75" />
                                        <asp:RadioButton ID="hwb75" runat="server" Text="B" GroupName="hwq75" />
                                        <asp:RadioButton ID="hwc75" runat="server" Text="C" GroupName="hwq75" />
                                        <asp:RadioButton ID="hwd75" runat="server" Text="D" GroupName="hwq75" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q76 : </label>
                                        <asp:RadioButton ID="hwa76" runat="server" Text="A" GroupName="hwq76" />
                                        <asp:RadioButton ID="hwb76" runat="server" Text="B" GroupName="hwq76" />
                                        <asp:RadioButton ID="hwc76" runat="server" Text="C" GroupName="hwq76" />
                                        <asp:RadioButton ID="hwd76" runat="server" Text="D" GroupName="hwq76" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q77 : </label>
                                        <asp:RadioButton ID="hwa77" runat="server" Text="A" GroupName="hwq77" />
                                        <asp:RadioButton ID="hwb77" runat="server" Text="B" GroupName="hwq77" />
                                        <asp:RadioButton ID="hwc77" runat="server" Text="C" GroupName="hwq77" />
                                        <asp:RadioButton ID="hwd77" runat="server" Text="D" GroupName="hwq77" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q78 : </label>
                                        <asp:RadioButton ID="hwa78" runat="server" Text="A" GroupName="hwq78" />
                                        <asp:RadioButton ID="hwb78" runat="server" Text="B" GroupName="hwq78" />
                                        <asp:RadioButton ID="hwc78" runat="server" Text="C" GroupName="hwq78" />
                                        <asp:RadioButton ID="hwd78" runat="server" Text="D" GroupName="hwq78" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q79 : </label>
                                        <asp:RadioButton ID="hwa79" runat="server" Text="A" GroupName="hwq79" />
                                        <asp:RadioButton ID="hwb79" runat="server" Text="B" GroupName="hwq79" />
                                        <asp:RadioButton ID="hwc79" runat="server" Text="C" GroupName="hwq79" />
                                        <asp:RadioButton ID="hwd79" runat="server" Text="D" GroupName="hwq79" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q80 : </label>
                                        <asp:RadioButton ID="hwa80" runat="server" Text="A" GroupName="hwq80" />
                                        <asp:RadioButton ID="hwb80" runat="server" Text="B" GroupName="hwq80" />
                                        <asp:RadioButton ID="hwc80" runat="server" Text="C" GroupName="hwq80" />
                                        <asp:RadioButton ID="hwd80" runat="server" Text="D" GroupName="hwq80" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q81 : </label>
                                        <asp:RadioButton ID="hwa81" runat="server" Text="A" GroupName="hwq81" />
                                        <asp:RadioButton ID="hwb81" runat="server" Text="B" GroupName="hwq81" />
                                        <asp:RadioButton ID="hwc81" runat="server" Text="C" GroupName="hwq81" />
                                        <asp:RadioButton ID="hwd81" runat="server" Text="D" GroupName="hwq81" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q82 : </label>
                                        <asp:RadioButton ID="hwa82" runat="server" Text="A" GroupName="hwq82" />
                                        <asp:RadioButton ID="hwb82" runat="server" Text="B" GroupName="hwq82" />
                                        <asp:RadioButton ID="hwc82" runat="server" Text="C" GroupName="hwq82" />
                                        <asp:RadioButton ID="hwd82" runat="server" Text="D" GroupName="hwq82" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q83 : </label>
                                        <asp:RadioButton ID="hwa83" runat="server" Text="A" GroupName="hwq83" />
                                        <asp:RadioButton ID="hwb83" runat="server" Text="B" GroupName="hwq83" />
                                        <asp:RadioButton ID="hwc83" runat="server" Text="C" GroupName="hwq83" />
                                        <asp:RadioButton ID="hwd83" runat="server" Text="D" GroupName="hwq83" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q84 : </label>
                                        <asp:RadioButton ID="hwa84" runat="server" Text="A" GroupName="hwq84" />
                                        <asp:RadioButton ID="hwb84" runat="server" Text="B" GroupName="hwq84" />
                                        <asp:RadioButton ID="hwc84" runat="server" Text="C" GroupName="hwq84" />
                                        <asp:RadioButton ID="hwd84" runat="server" Text="D" GroupName="hwq84" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q85 : </label>
                                        <asp:RadioButton ID="hwa85" runat="server" Text="A" GroupName="hwq85" />
                                        <asp:RadioButton ID="hwb85" runat="server" Text="B" GroupName="hwq85" />
                                        <asp:RadioButton ID="hwc85" runat="server" Text="C" GroupName="hwq85" />
                                        <asp:RadioButton ID="hwd85" runat="server" Text="D" GroupName="hwq85" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q86 : </label>
                                        <asp:RadioButton ID="hwa86" runat="server" Text="A" GroupName="hwq86" />
                                        <asp:RadioButton ID="hwb86" runat="server" Text="B" GroupName="hwq86" />
                                        <asp:RadioButton ID="hwc86" runat="server" Text="C" GroupName="hwq86" />
                                        <asp:RadioButton ID="hwd86" runat="server" Text="D" GroupName="hwq86" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q88 : </label>
                                        <asp:RadioButton ID="hwa87" runat="server" Text="A" GroupName="hwq87" />
                                        <asp:RadioButton ID="hwb87" runat="server" Text="B" GroupName="hwq87" />
                                        <asp:RadioButton ID="hwc87" runat="server" Text="C" GroupName="hwq87" />
                                        <asp:RadioButton ID="hwd87" runat="server" Text="D" GroupName="hwq87" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q88 : </label>
                                        <asp:RadioButton ID="hwa88" runat="server" Text="A" GroupName="hwq88" />
                                        <asp:RadioButton ID="hwb88" runat="server" Text="B" GroupName="hwq88" />
                                        <asp:RadioButton ID="hwc88" runat="server" Text="C" GroupName="hwq88" />
                                        <asp:RadioButton ID="hwd88" runat="server" Text="D" GroupName="hwq88" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q89 : </label>
                                        <asp:RadioButton ID="hwa89" runat="server" Text="A" GroupName="hwq89" />
                                        <asp:RadioButton ID="hwb89" runat="server" Text="B" GroupName="hwq89" />
                                        <asp:RadioButton ID="hwc89" runat="server" Text="C" GroupName="hwq89" />
                                        <asp:RadioButton ID="hwd89" runat="server" Text="D" GroupName="hwq89" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q90 : </label>
                                        <asp:RadioButton ID="hwa90" runat="server" Text="A" GroupName="hwq90" />
                                        <asp:RadioButton ID="hwb90" runat="server" Text="B" GroupName="hwq90" />
                                        <asp:RadioButton ID="hwc90" runat="server" Text="C" GroupName="hwq90" />
                                        <asp:RadioButton ID="hwd90" runat="server" Text="D" GroupName="hwq90" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q91 : </label>
                                        <asp:RadioButton ID="hwa91" runat="server" Text="A" GroupName="hwq91" />
                                        <asp:RadioButton ID="hwb91" runat="server" Text="B" GroupName="hwq91" />
                                        <asp:RadioButton ID="hwc91" runat="server" Text="C" GroupName="hwq91" />
                                        <asp:RadioButton ID="hwd91" runat="server" Text="D" GroupName="hwq91" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q92 : </label>
                                        <asp:RadioButton ID="hwa92" runat="server" Text="A" GroupName="hwq92" />
                                        <asp:RadioButton ID="hwb92" runat="server" Text="B" GroupName="hwq92" />
                                        <asp:RadioButton ID="hwc92" runat="server" Text="C" GroupName="hwq92" />
                                        <asp:RadioButton ID="hwd92" runat="server" Text="D" GroupName="hwq92" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q93 : </label>
                                        <asp:RadioButton ID="hwa93" runat="server" Text="A" GroupName="hwq93" />
                                        <asp:RadioButton ID="hwb93" runat="server" Text="B" GroupName="hwq93" />
                                        <asp:RadioButton ID="hwc93" runat="server" Text="C" GroupName="hwq93" />
                                        <asp:RadioButton ID="hwd93" runat="server" Text="D" GroupName="hwq93" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q94 : </label>
                                        <asp:RadioButton ID="hwa94" runat="server" Text="A" GroupName="hwq94" />
                                        <asp:RadioButton ID="hwb94" runat="server" Text="B" GroupName="hwq94" />
                                        <asp:RadioButton ID="hwc94" runat="server" Text="C" GroupName="hwq94" />
                                        <asp:RadioButton ID="hwd94" runat="server" Text="D" GroupName="hwq94" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q95 : </label>
                                        <asp:RadioButton ID="hwa95" runat="server" Text="A" GroupName="hwq95" />
                                        <asp:RadioButton ID="hwb95" runat="server" Text="B" GroupName="hwq95" />
                                        <asp:RadioButton ID="hwc95" runat="server" Text="C" GroupName="hwq95" />
                                        <asp:RadioButton ID="hwd95" runat="server" Text="D" GroupName="hwq95" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q96 : </label>
                                        <asp:RadioButton ID="hwa96" runat="server" Text="A" GroupName="hwq96" />
                                        <asp:RadioButton ID="hwb96" runat="server" Text="B" GroupName="hwq96" />
                                        <asp:RadioButton ID="hwc96" runat="server" Text="C" GroupName="hwq96" />
                                        <asp:RadioButton ID="hwd96" runat="server" Text="D" GroupName="hwq96" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q97 : </label>
                                        <asp:RadioButton ID="hwa97" runat="server" Text="A" GroupName="hwq97" />
                                        <asp:RadioButton ID="hwb97" runat="server" Text="B" GroupName="hwq97" />
                                        <asp:RadioButton ID="hwc97" runat="server" Text="C" GroupName="hwq97" />
                                        <asp:RadioButton ID="hwd97" runat="server" Text="D" GroupName="hwq97" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q98 : </label>
                                        <asp:RadioButton ID="hwa98" runat="server" Text="A" GroupName="hwq98" />
                                        <asp:RadioButton ID="hwb98" runat="server" Text="B" GroupName="hwq98" />
                                        <asp:RadioButton ID="hwc98" runat="server" Text="C" GroupName="hwq98" />
                                        <asp:RadioButton ID="hwd98" runat="server" Text="D" GroupName="hwq98" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q99 : </label>
                                        <asp:RadioButton ID="hwa99" runat="server" Text="A" GroupName="hwq99" />
                                        <asp:RadioButton ID="hwb99" runat="server" Text="B" GroupName="hwq99" />
                                        <asp:RadioButton ID="hwc99" runat="server" Text="C" GroupName="hwq99" />
                                        <asp:RadioButton ID="hwd99" runat="server" Text="D" GroupName="hwq99" />
                                    </div>
                                    <div class="radiorow">
                                        <label>Q100 : </label>
                                        <asp:RadioButton ID="hwa100" runat="server" Text="A" GroupName="hwq100" />
                                        <asp:RadioButton ID="hwb100" runat="server" Text="B" GroupName="hwq100" />
                                        <asp:RadioButton ID="hwc100" runat="server" Text="C" GroupName="hwq100" />
                                        <asp:RadioButton ID="hwd100" runat="server" Text="D" GroupName="hwq100" />
                                    </div>
                                    <div class="btnrow">
                                        <asp:Button ID="Button1" runat="server" Text="Confirm" CssClass="buttoon" OnClick="Button1_Click" />
                                        <asp:Label ID="lblerrornewhw1" runat="server" BackColor="White" Font-Size="Large" ForeColor="green" Text="تم الرفع" Visible="False"></asp:Label>
                                    </div>
                                </div>
                            </div>

                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <table style="width:99%; font-size: x-large; margin-left: 0px;" id ="tblfollow" runat="server" visible="true" class="asptoolbutton">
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
                            <div style="text-align: right;">
                                <asp:Button ID="Button6" runat="server" Text="انهاء المراجعه" CssClass="asptoolbutton" OnClick="Button6_Click" Visible="False" />
                            </div>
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
                    <asp:UpdatePanel ID="Uptlabl" runat="server" UpdateMode="Always" Visible="true">
                        <ContentTemplate>
                            <div style="text-align: center;">
                                <h2>
                                    <asp:Label ID="Ltime" runat="server"></asp:Label>
                                    <asp:Label ID="Lresult" runat="server" Enabled="False" Text="Label" Visible="False"></asp:Label>
                                </h2>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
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
                                            <div id="divchose" runat="server">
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
                                                    <asp:Button ID="Bq2" runat="server" CssClass="asptoolbutton" Font-Size="Large" OnClick="Bq1_Click" Text="إنهاء" Visible="False" />
                                                    <asp:Button ID="Bq1" runat="server" CssClass="asptoolbutton" Font-Size="Large" OnClick="Bq1_Click" Text="Next" Visible="true" />
                                                </div>
                                            </div>
                                            <div runat="server" id="divclassres" visible="true">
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
                                                </table>
                                            </div>
                                        </asp:Panel>
                                    </td>
                                    <td style="text-align: center; border: solid 4px #000000; vertical-align: top;" runat="server" visible="false" id="tdclassbtn">
                                        <asp:Button ID="btnQC1" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC1_Click" Text="Q 1" ToolTip="0" Visible="False" />
                                        <asp:Button ID="btnQC2" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC2_Click" Text="Q 2" ToolTip="1" Visible="False" />
                                        <asp:Button ID="btnQC3" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC3_Click" Text="Q 3" ToolTip="2" Visible="False" />
                                        <asp:Button ID="btnQC4" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC4_Click" Text="Q 4" ToolTip="3" Visible="False" />
                                        <asp:Button ID="btnQC5" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC5_Click" Text="Q 5" ToolTip="4" Visible="False" />
                                        <asp:Button ID="btnQC6" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC6_Click" Text="Q 6" ToolTip="5" Visible="False" />
                                        <asp:Button ID="btnQC7" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC7_Click" Text="Q 7" ToolTip="6" Visible="False" />
                                        <asp:Button ID="btnQC8" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC8_Click" Text="Q 8" ToolTip="7" Visible="False" />
                                        <asp:Button ID="btnQC9" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC9_Click" Text="Q 9" ToolTip="8" Visible="False" />
                                        <asp:Button ID="btnQC10" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC10_Click" Text="Q 10" ToolTip="9" Visible="False" />
                                        <asp:Button ID="btnQC11" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC11_Click" Text="Q 11" ToolTip="10" Visible="False" />
                                        <asp:Button ID="btnQC12" runat="server" BackColor="#ff3300" CssClass="btnmrg" OnClick="btnQC12_Click" Text="Q 12" ToolTip="11" Visible="False" />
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
                                        <asp:Button ID="Button5" runat="server" CssClass="asptoolbutton" Text="تم الاستيعاب" OnClick="Button5_Click" />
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
                       </td>
            </tr>
            <tr>
                <td style="text-align: center">
                    <asp:Button ID="btndownload" runat="server" CssClass="auto-style2" Text="Download Home work" OnClick="btndownload_Click" Width="250px" />
                 </td>
                <td>
                    <asp:Button ID="btndownload0" runat="server" CssClass="auto-style2" Text="Download Summary " OnClick="btndownload0_Click" Width="250px" />          
                </td>
            <td>
                    <asp:Button ID="btndownload00" runat="server" CssClass="auto-style2" Text="Download Examples" OnClick="btndownload00_Click" Width="250px" />          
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
