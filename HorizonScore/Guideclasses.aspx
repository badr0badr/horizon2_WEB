<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Guideclasses.aspx.cs" Inherits="HorizonScore.Guideclasses" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="styleprogram.css" type="text/css" />
    <title>Horizon Acadmy</title>
    <style type="text/css">
        .btnmrg {
            margin: 5px;
            width: 70px;
            font-family: 'Times New Roman';
            border: 2px solid;
            background-color: #28afdc;
        }

        .sliderss {
            width: 100%;
            height: 600px;
            overflow: hidden;
            overflow-y: scroll;
        }

        .auto-style2 {
            direction: ltr;
        }

        .exsty {
            width: 100%;
        }

        .auto-style3 {
            margin-top: 4px;
        }

        .style3 {
            text-align: center;
        }

        .auto-style4 {
            height: 30px;
        }

        .auto-style5 {
            height: 48px;
        }
    </style>
</head>
<body>

    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server" class="asptoollbl" style="background-color: #D9FFFF">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <table style="width: 100%; text-align: center; vertical-align: central">
            <tr>
                <td>
                    <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 90%; height: 90%; text-align: center; vertical-align: central; margin: 30px auto;" />
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="Panelhaed" runat="server" Font-Size="X-Large">
                    <div style="text-align: center;">
                        <span style="font-family: Andalus;">
                            <asp:Label ID="Label3" runat="server"></asp:Label></span>
                        <span style="font-family: 'Times New Roman'; font: 700">اهلا و سهلا</span>
                    </div>
                </asp:Panel>
                <asp:Panel ID="Panel1" runat="server" Visible="false">
                    <asp:Label ID="lblid" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblfid" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblsttype" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblentclass" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblexamplenum" runat="server" Text="0" Visible="false"></asp:Label>
                    <asp:Label ID="lblimgpath" runat="server" Text="0" Visible="false"></asp:Label>
                    <asp:Label ID="lblload" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblcorv" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblclassnumber" runat="server" Text="0" Visible="false"></asp:Label>
                    <asp:Label ID="preexindx" runat="server" Text="0" Visible="false"></asp:Label>
                    <asp:Label ID="lblhwvnum" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblhwvmonth" runat="server" Text="N" Visible="false"></asp:Label>
                    <asp:Label ID="lblavg" runat="server" Text="0" Visible="false"></asp:Label>
                    <%--lists--%>
                    <asp:ListBox ID="lexamples" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lsammary" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lhwpath" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <%--lists--%>
                    <asp:ListBox ID="lvunit" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lvlnum" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lvlindx" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lvltotnum" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lvextotnum" runat="server" Visible="false" Height="24px"></asp:ListBox>
                    <asp:ListBox ID="lvexout" runat="server" Visible="false" Height="24px"></asp:ListBox>

                </asp:Panel>
                <hr />
                <table style="width: 100%">
                    <tr>
                        <td class="auto-style5">
                            <asp:Button ID="Button5" runat="server" Text="Classes" CssClass="asptoolbutton" OnClick="Button5_Click" />
                            &nbsp;</td>
                        <td class="auto-style5">
                            <span style="font-size: x-large">Groups : </span>&nbsp;
                        <asp:DropDownList ID="drlist" runat="server" CssClass="asptooldropdown" AutoPostBack="True" OnSelectedIndexChanged="drlist_SelectedIndexChanged">
                        </asp:DropDownList>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button6" runat="server" Text="Preview" CssClass="asptoolbutton" OnClick="Button6_Click" />
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="Panelscopeedite" runat="server">
                    <div>
                        <h2>Scope :<asp:Label ID="lblscope" runat="server"></asp:Label>
                        </h2>
                        <h3>Department :
                            <asp:Label ID="lbldep" runat="server"></asp:Label></h3>
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Font-Size="Large" Width="100%" CssClass="auto-style3">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField HeaderText="Unit" ReadOnly="True" DataField="u" />
                                <asp:BoundField HeaderText="Lesson" ReadOnly="True" DataField="l" />
                                <asp:BoundField HeaderText="HW_Questions" DataField="hwq" />
                                <asp:BoundField HeaderText="percent" ReadOnly="True" DataField="prc" />
                                <asp:TemplateField HeaderText="examples">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtres" runat="server" CssClass="style3" Height="30px" Text='<%# Bind("ex") %>' Width="100px"></asp:TextBox>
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
                            <RowStyle HorizontalAlign="Center" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                    </div>
                    <div>
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: left">
                                    <asp:Button ID="Button3" runat="server" Text="view data" CssClass="asptoolbutton" OnClick="Button3_Click" />
                                </td>
                                <td style="text-align: right">
                                    <asp:Label ID="lbldone" runat="server"></asp:Label>
                                    <asp:Button ID="Button4" runat="server" Text="confirm scope" CssClass="asptoolbutton" OnClick="Button4_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
                <asp:Panel ID="Panelpreview" runat="server">
                    <table style="width: 100%;" id="Table2" runat="server">
                        <tr>
                            <td style="width: 50%; border: solid 4px #000000; vertical-align: top; overflow: hidden">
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
                            <td style="text-align: center; width: 50%; border: solid 4px #000000; vertical-align: top; overflow: hidden">
                                <div style="height: 600px" class="sliderss">
                                    <asp:Image ID="imgsam1" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam2" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam3" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam4" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam5" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam6" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam7" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam8" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam9" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam10" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam11" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam12" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam13" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam14" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam15" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam16" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam17" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam18" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam19" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam20" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam21" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam22" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam23" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam24" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam25" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam26" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam27" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam28" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam29" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam30" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam31" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam32" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam33" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam34" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam35" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam36" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam37" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam38" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam39" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam40" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam41" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam42" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam43" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam44" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam45" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam46" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam47" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam48" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam49" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam50" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam51" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam52" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam53" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam54" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam55" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam56" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam57" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam58" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam59" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam60" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam61" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam62" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam63" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam64" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam65" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam66" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam67" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam68" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam69" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam70" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam71" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam72" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam73" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam74" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam75" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam76" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam77" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam78" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam79" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam80" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam81" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam82" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam83" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam84" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam85" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam86" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam87" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam88" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam89" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam90" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam91" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam92" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam93" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam94" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam95" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam96" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam97" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam98" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam99" runat="server" Width="100%" Visible="false" />
                                    <asp:Image ID="imgsam100" runat="server" Width="100%" Visible="false" />
                                </div>
                            </td>
                        </tr>
                    </table>
                    <table style="width: 100%">
                        <tr>
                            <td colspan="2" style="text-align: center" class="auto-style4">
                                <h2>مراجعة الواجب</h2>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 73%; border: solid 4px #000000; vertical-align: top; overflow: hidden">
                                <span style="font-size: x-large">Q</span><asp:Label ID="Label1" runat="server" Font-Size="Larger"></asp:Label>
                                <br />
                                <br />
                                <div style="text-align: left">
                                    <asp:Label ID="Label2" runat="server" Font-Size="Larger"></asp:Label>
                                </div>
                                <br />
                                <asp:Image ID="Image2" runat="server" Width="100%" />
                            </td>
                            <td style="text-align: center; border: solid 4px #000000; vertical-align: top; overflow: hidden">
                                <asp:Button ID="btnvhw1" runat="server" Text="Q 1" Visible="false" CssClass="btnmrg" OnClick="btnQ1_Click" />
                                <asp:Button ID="btnvhw2" runat="server" Text="Q 2" Visible="false" CssClass="btnmrg" OnClick="btnQ2_Click" />
                                <asp:Button ID="btnvhw3" runat="server" Text="Q 3" Visible="false" CssClass="btnmrg" OnClick="btnQ3_Click" />
                                <asp:Button ID="btnvhw4" runat="server" Text="Q 4" Visible="false" CssClass="btnmrg" OnClick="btnQ4_Click" />
                                <asp:Button ID="btnvhw5" runat="server" Text="Q 5" Visible="false" CssClass="btnmrg" OnClick="btnQ5_Click" />
                                <asp:Button ID="btnvhw6" runat="server" Text="Q 6" Visible="false" CssClass="btnmrg" OnClick="btnQ6_Click" />
                                <asp:Button ID="btnvhw7" runat="server" Text="Q 7" Visible="false" CssClass="btnmrg" OnClick="btnQ7_Click" />
                                <asp:Button ID="btnvhw8" runat="server" Text="Q 8" Visible="false" CssClass="btnmrg" OnClick="btnQ8_Click" />
                                <asp:Button ID="btnvhw9" runat="server" Text="Q 9" Visible="false" CssClass="btnmrg" OnClick="btnQ9_Click" />
                                <asp:Button ID="btnvhw10" runat="server" Text="Q 10" Visible="false" CssClass="btnmrg" OnClick="btnQ10_Click" />
                                <asp:Button ID="btnvhw11" runat="server" Text="Q 11" Visible="false" CssClass="btnmrg" OnClick="btnQ11_Click" />
                                <asp:Button ID="btnvhw12" runat="server" Text="Q 12" Visible="false" CssClass="btnmrg" OnClick="btnQ12_Click" />
                                <asp:Button ID="btnvhw13" runat="server" Text="Q 13" Visible="false" CssClass="btnmrg" OnClick="btnQ13_Click" />
                                <asp:Button ID="btnvhw14" runat="server" Text="Q 14" Visible="false" CssClass="btnmrg" OnClick="btnQ14_Click" />
                                <asp:Button ID="btnvhw15" runat="server" Text="Q 15" Visible="false" CssClass="btnmrg" OnClick="btnQ15_Click" />
                                <asp:Button ID="btnvhw16" runat="server" Text="Q 16" Visible="false" CssClass="btnmrg" OnClick="btnQ16_Click" />
                                <asp:Button ID="btnvhw17" runat="server" Text="Q 17" Visible="false" CssClass="btnmrg" OnClick="btnQ17_Click" />
                                <asp:Button ID="btnvhw18" runat="server" Text="Q 18" Visible="false" CssClass="btnmrg" OnClick="btnQ18_Click" />
                                <asp:Button ID="btnvhw19" runat="server" Text="Q 19" Visible="false" CssClass="btnmrg" OnClick="btnQ19_Click" />
                                <asp:Button ID="btnvhw20" runat="server" Text="Q 20" Visible="false" CssClass="btnmrg" OnClick="btnQ20_Click" />
                                <asp:Button ID="btnvhw21" runat="server" Text="Q 21" Visible="false" CssClass="btnmrg" OnClick="btnQ21_Click" />
                                <asp:Button ID="btnvhw22" runat="server" Text="Q 22" Visible="false" CssClass="btnmrg" OnClick="btnQ22_Click" />
                                <asp:Button ID="btnvhw23" runat="server" Text="Q 23" Visible="false" CssClass="btnmrg" OnClick="btnQ23_Click" />
                                <asp:Button ID="btnvhw24" runat="server" Text="Q 24" Visible="false" CssClass="btnmrg" OnClick="btnQ24_Click" />
                                <asp:Button ID="btnvhw25" runat="server" Text="Q 25" Visible="false" CssClass="btnmrg" OnClick="btnQ25_Click" />
                                <asp:Button ID="btnvhw26" runat="server" Text="Q 26" Visible="false" CssClass="btnmrg" OnClick="btnQ26_Click" />
                                <asp:Button ID="btnvhw27" runat="server" Text="Q 27" Visible="false" CssClass="btnmrg" OnClick="btnQ27_Click" />
                                <asp:Button ID="btnvhw28" runat="server" Text="Q 28" Visible="false" CssClass="btnmrg" OnClick="btnQ28_Click" />
                                <asp:Button ID="btnvhw29" runat="server" Text="Q 29" Visible="false" CssClass="btnmrg" OnClick="btnQ29_Click" />
                                <asp:Button ID="btnvhw30" runat="server" Text="Q 30" Visible="false" CssClass="btnmrg" OnClick="btnQ30_Click" />
                                <asp:Button ID="btnvhw31" runat="server" Text="Q 31" Visible="false" CssClass="btnmrg" OnClick="btnQ31_Click" />
                                <asp:Button ID="btnvhw32" runat="server" Text="Q 32" Visible="false" CssClass="btnmrg" OnClick="btnQ32_Click" />
                                <asp:Button ID="btnvhw33" runat="server" Text="Q 33" Visible="false" CssClass="btnmrg" OnClick="btnQ33_Click" />
                                <asp:Button ID="btnvhw34" runat="server" Text="Q 34" Visible="false" CssClass="btnmrg" OnClick="btnQ34_Click" />
                                <asp:Button ID="btnvhw35" runat="server" Text="Q 35" Visible="false" CssClass="btnmrg" OnClick="btnQ35_Click" />
                                <asp:Button ID="btnvhw36" runat="server" Text="Q 36" Visible="false" CssClass="btnmrg" OnClick="btnQ36_Click" />
                                <asp:Button ID="btnvhw37" runat="server" Text="Q 37" Visible="false" CssClass="btnmrg" OnClick="btnQ37_Click" />
                                <asp:Button ID="btnvhw38" runat="server" Text="Q 38" Visible="false" CssClass="btnmrg" OnClick="btnQ38_Click" />
                                <asp:Button ID="btnvhw39" runat="server" Text="Q 39" Visible="false" CssClass="btnmrg" OnClick="btnQ39_Click" />
                                <asp:Button ID="btnvhw40" runat="server" Text="Q 40" Visible="false" CssClass="btnmrg" OnClick="btnQ40_Click" />
                                <asp:Button ID="btnvhw41" runat="server" Text="Q 41" Visible="false" CssClass="btnmrg" OnClick="btnQ41_Click" />
                                <asp:Button ID="btnvhw42" runat="server" Text="Q 42" Visible="false" CssClass="btnmrg" OnClick="btnQ42_Click" />
                                <asp:Button ID="btnvhw43" runat="server" Text="Q 43" Visible="false" CssClass="btnmrg" OnClick="btnQ43_Click" />
                                <asp:Button ID="btnvhw44" runat="server" Text="Q 44" Visible="false" CssClass="btnmrg" OnClick="btnQ44_Click" />
                                <asp:Button ID="btnvhw45" runat="server" Text="Q 45" Visible="false" CssClass="btnmrg" OnClick="btnQ45_Click" />
                                <asp:Button ID="btnvhw46" runat="server" Text="Q 46" Visible="false" CssClass="btnmrg" OnClick="btnQ46_Click" />
                                <asp:Button ID="btnvhw47" runat="server" Text="Q 47" Visible="false" CssClass="btnmrg" OnClick="btnQ47_Click" />
                                <asp:Button ID="btnvhw48" runat="server" Text="Q 48" Visible="false" CssClass="btnmrg" OnClick="btnQ48_Click" />
                                <asp:Button ID="btnvhw49" runat="server" Text="Q 49" Visible="false" CssClass="btnmrg" OnClick="btnQ49_Click" />
                                <asp:Button ID="btnvhw50" runat="server" Text="Q 50" Visible="false" CssClass="btnmrg" OnClick="btnQ50_Click" />
                                <asp:Button ID="btnvhw51" runat="server" Text="Q 51" Visible="false" CssClass="btnmrg" OnClick="btnQ51_Click" />
                                <asp:Button ID="btnvhw52" runat="server" Text="Q 52" Visible="false" CssClass="btnmrg" OnClick="btnQ52_Click" />
                                <asp:Button ID="btnvhw53" runat="server" Text="Q 53" Visible="false" CssClass="btnmrg" OnClick="btnQ53_Click" />
                                <asp:Button ID="btnvhw54" runat="server" Text="Q 54" Visible="false" CssClass="btnmrg" OnClick="btnQ54_Click" />
                                <asp:Button ID="btnvhw55" runat="server" Text="Q 55" Visible="false" CssClass="btnmrg" OnClick="btnQ55_Click" />
                                <asp:Button ID="btnvhw56" runat="server" Text="Q 56" Visible="false" CssClass="btnmrg" OnClick="btnQ56_Click" />
                                <asp:Button ID="btnvhw57" runat="server" Text="Q 57" Visible="false" CssClass="btnmrg" OnClick="btnQ57_Click" />
                                <asp:Button ID="btnvhw58" runat="server" Text="Q 58" Visible="false" CssClass="btnmrg" OnClick="btnQ58_Click" />
                                <asp:Button ID="btnvhw59" runat="server" Text="Q 59" Visible="false" CssClass="btnmrg" OnClick="btnQ59_Click" />
                                <asp:Button ID="btnvhw60" runat="server" Text="Q 60" Visible="false" CssClass="btnmrg" OnClick="btnQ60_Click" />
                                <asp:Button ID="btnvhw61" runat="server" Text="Q 61" Visible="false" CssClass="btnmrg" OnClick="btnQ61_Click" />
                                <asp:Button ID="btnvhw62" runat="server" Text="Q 62" Visible="false" CssClass="btnmrg" OnClick="btnQ62_Click" />
                                <asp:Button ID="btnvhw63" runat="server" Text="Q 63" Visible="false" CssClass="btnmrg" OnClick="btnQ63_Click" />
                                <asp:Button ID="btnvhw64" runat="server" Text="Q 64" Visible="false" CssClass="btnmrg" OnClick="btnQ64_Click" />
                                <asp:Button ID="btnvhw65" runat="server" Text="Q 65" Visible="false" CssClass="btnmrg" OnClick="btnQ65_Click" />
                                <asp:Button ID="btnvhw66" runat="server" Text="Q 66" Visible="false" CssClass="btnmrg" OnClick="btnQ66_Click" />
                                <asp:Button ID="btnvhw67" runat="server" Text="Q 67" Visible="false" CssClass="btnmrg" OnClick="btnQ67_Click" />
                                <asp:Button ID="btnvhw68" runat="server" Text="Q 68" Visible="false" CssClass="btnmrg" OnClick="btnQ68_Click" />
                                <asp:Button ID="btnvhw69" runat="server" Text="Q 69" Visible="false" CssClass="btnmrg" OnClick="btnQ69_Click" />
                                <asp:Button ID="btnvhw70" runat="server" Text="Q 70" Visible="false" CssClass="btnmrg" OnClick="btnQ70_Click" />
                                <asp:Button ID="btnvhw71" runat="server" Text="Q 71" Visible="false" CssClass="btnmrg" OnClick="btnQ71_Click" />
                                <asp:Button ID="btnvhw72" runat="server" Text="Q 72" Visible="false" CssClass="btnmrg" OnClick="btnQ72_Click" />
                                <asp:Button ID="btnvhw73" runat="server" Text="Q 73" Visible="false" CssClass="btnmrg" OnClick="btnQ73_Click" />
                                <asp:Button ID="btnvhw74" runat="server" Text="Q 74" Visible="false" CssClass="btnmrg" OnClick="btnQ74_Click" />
                                <asp:Button ID="btnvhw75" runat="server" Text="Q 75" Visible="false" CssClass="btnmrg" OnClick="btnQ75_Click" />
                                <asp:Button ID="btnvhw76" runat="server" Text="Q 76" Visible="false" CssClass="btnmrg" OnClick="btnQ76_Click" />
                                <asp:Button ID="btnvhw77" runat="server" Text="Q 77" Visible="false" CssClass="btnmrg" OnClick="btnQ77_Click" />
                                <asp:Button ID="btnvhw78" runat="server" Text="Q 78" Visible="false" CssClass="btnmrg" OnClick="btnQ78_Click" />
                                <asp:Button ID="btnvhw79" runat="server" Text="Q 79" Visible="false" CssClass="btnmrg" OnClick="btnQ79_Click" />
                                <asp:Button ID="btnvhw80" runat="server" Text="Q 80" Visible="false" CssClass="btnmrg" OnClick="btnQ80_Click" />
                                <asp:Button ID="btnvhw81" runat="server" Text="Q 81" Visible="false" CssClass="btnmrg" OnClick="btnQ81_Click" />
                                <asp:Button ID="btnvhw82" runat="server" Text="Q 82" Visible="false" CssClass="btnmrg" OnClick="btnQ82_Click" />
                                <asp:Button ID="btnvhw83" runat="server" Text="Q 83" Visible="false" CssClass="btnmrg" OnClick="btnQ83_Click" />
                                <asp:Button ID="btnvhw84" runat="server" Text="Q 84" Visible="false" CssClass="btnmrg" OnClick="btnQ84_Click" />
                                <asp:Button ID="btnvhw85" runat="server" Text="Q 85" Visible="false" CssClass="btnmrg" OnClick="btnQ85_Click" />
                                <asp:Button ID="btnvhw86" runat="server" Text="Q 86" Visible="false" CssClass="btnmrg" OnClick="btnQ86_Click" />
                                <asp:Button ID="btnvhw87" runat="server" Text="Q 87" Visible="false" CssClass="btnmrg" OnClick="btnQ87_Click" />
                                <asp:Button ID="btnvhw88" runat="server" Text="Q 88" Visible="false" CssClass="btnmrg" OnClick="btnQ88_Click" />
                                <asp:Button ID="btnvhw89" runat="server" Text="Q 89" Visible="false" CssClass="btnmrg" OnClick="btnQ89_Click" />
                                <asp:Button ID="btnvhw90" runat="server" Text="Q 90" Visible="false" CssClass="btnmrg" OnClick="btnQ90_Click" />
                                <asp:Button ID="btnvhw91" runat="server" Text="Q 91" Visible="false" CssClass="btnmrg" OnClick="btnQ91_Click" />
                                <asp:Button ID="btnvhw92" runat="server" Text="Q 92" Visible="false" CssClass="btnmrg" OnClick="btnQ92_Click" />
                                <asp:Button ID="btnvhw93" runat="server" Text="Q 93" Visible="false" CssClass="btnmrg" OnClick="btnQ93_Click" />
                                <asp:Button ID="btnvhw94" runat="server" Text="Q 94" Visible="false" CssClass="btnmrg" OnClick="btnQ94_Click" />
                                <asp:Button ID="btnvhw95" runat="server" Text="Q 95" Visible="false" CssClass="btnmrg" OnClick="btnQ95_Click" />
                                <asp:Button ID="btnvhw96" runat="server" Text="Q 96" Visible="false" CssClass="btnmrg" OnClick="btnQ96_Click" />
                                <asp:Button ID="btnvhw97" runat="server" Text="Q 97" Visible="false" CssClass="btnmrg" OnClick="btnQ97_Click" />
                                <asp:Button ID="btnvhw98" runat="server" Text="Q 98" Visible="false" CssClass="btnmrg" OnClick="btnQ98_Click" />
                                <asp:Button ID="btnvhw99" runat="server" Text="Q 99" Visible="false" CssClass="btnmrg" OnClick="btnQ99_Click" />
                                <asp:Button ID="btnvhw100" runat="server" Text="Q 100" Visible="false" CssClass="btnmrg" OnClick="btnQ100_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <asp:Timer ID="Timer1" runat="server" Interval="1000" OnTick="Timer1_Tick" Enabled="False"></asp:Timer>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="Upclassrun" runat="server" Visible="false" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="Panelstart" runat="server">
                    <div class="auto-style2">
                        <asp:Button ID="Button1" runat="server" CssClass="asptoolbutton" Enabled="False" OnClick="Button1_Click" Text="Start Class" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button2" runat="server" Text="View HW" CssClass="asptoolbutton" Enabled="False" OnClick="Button2_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label4" runat="server"></asp:Label>
                    </div>
                </asp:Panel>
                <asp:Panel ID="Panelclass" runat="server" Visible="false">
                    <table style="width: 100%;" id="tbsammary" runat="server">
                        <tr>
                            <td style="width: 50%; border: solid 4px #000000; vertical-align: top;">
                                <div style="text-align: center; padding: 10px">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="text-align: left; width: 33%;">
                                                <asp:Label ID="lblclassnum" runat="server"></asp:Label>
                                                &nbsp;</td>
                                            <td style="text-align: center; width: 34%;">
                                                <asp:Label ID="lbllessonnames" runat="server" Font-Size="Larger"></asp:Label></td>
                                            <td style="text-align: right; width: 33%;"></td>
                                        </tr>
                                    </table>
                                </div>
                                <h3>Recent Question</h3>
                                <asp:Image ID="imgexm" runat="server" Width="100%" />
                                <div>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:Button ID="btnup" runat="server" CssClass="asptoolbutton" Text="Up" OnClick="btnup_Click" Enabled="False" />
                                                    <asp:Button ID="btndown" runat="server" CssClass="asptoolbutton" Text="Down" OnClick="btndown_Click" />
                                                </div>
                                            </td>
                                            <td>
                                                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Button ID="btnveiw" runat="server" CssClass="asptoolbutton" Text="Veiw" OnClick="btnveiw_Click" />
                                                        &nbsp;&nbsp;&nbsp;
                                                        <asp:Label ID="lblstnum" runat="server" Font-Size="X-Large"></asp:Label>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <h2>Next Question</h2>
                                <asp:Image ID="imgexm2" runat="server" Width="100%" />
                                <div>
                                    <asp:Button ID="btnend" runat="server" CssClass="asptoolbutton" Text="End Class" OnClick="btnend_Click" />
                                </div>
                            </td>
                            <td style="text-align: center; width: 50%; border: solid 4px #000000; vertical-align: top; overflow: hidden">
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
                </asp:Panel>
                <table style="width: 100%;" class="asptoollbl">
                    <tr>
                        <td>
                            <asp:Panel ID="Panel2" runat="server" BorderStyle="Solid" Height="346px">
                                <div style="text-align: center">
                                    <h2>نقل المجموعات الي المرحله</h2>
                                </div>
                                <div style="text-align: right; font-size: x-large">
                                    <asp:TextBox ID="TextBox1" runat="server" CssClass="asptooltext"></asp:TextBox>
                                    : المجموعه
                        <br />
                                    <asp:Button ID="Button7" runat="server" Text="نقل" CssClass="btnmrg" Font-Size="Large" OnClick="Button7_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="asptooldropdown" Font-Size="Large" Width="50px">
                                        <asp:ListItem>0</asp:ListItem>
                                        <asp:ListItem>1</asp:ListItem>
                                        <asp:ListItem>2</asp:ListItem>
                                        <asp:ListItem>3</asp:ListItem>
                                        <asp:ListItem>4</asp:ListItem>
                                    </asp:DropDownList>
                                    : المرحلة
                        
                                </div>
                                <br />
                                <div style="text-align: center">
                                    <h2>نقل طالب الي المرحله</h2>
                                </div>
                                <div style="text-align: right; font-size: x-large">
                                    <asp:TextBox ID="TextBox2" runat="server" CssClass="asptooltext"></asp:TextBox>
                                    : الطالب
                        <br />
                                    <asp:Button ID="Button8" runat="server" Text="نقل" CssClass="btnmrg" Font-Size="Large" OnClick="Button8_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="asptooldropdown" Font-Size="Large" Width="50px">
                                        <asp:ListItem>0</asp:ListItem>
                                        <asp:ListItem>1</asp:ListItem>
                                        <asp:ListItem>2</asp:ListItem>
                                        <asp:ListItem>3</asp:ListItem>
                                        <asp:ListItem>4</asp:ListItem>
                                    </asp:DropDownList>
                                    : المرحلة     
                                </div>
                            </asp:Panel>
                        </td>
                        <td>
                            <asp:Panel ID="Panel3" runat="server" BorderStyle="Solid">
                                <div style="text-align: center">
                                    <h2>نقل المجموعات الي الواجب</h2>
                                </div>
                                <div style="text-align: right; font-size: x-large">
                                    <asp:TextBox ID="TextBox3" runat="server" CssClass="asptooltext" Height="30px"></asp:TextBox>
                                    : المجموعه
                        <br />
                                    <asp:DropDownList ID="DropDownList3" runat="server" CssClass="asptooldropdown" Font-Size="Large" Width="50px">
                                        <asp:ListItem>AL</asp:ListItem>
                                        <asp:ListItem>GEO</asp:ListItem>
                                        <asp:ListItem>CL</asp:ListItem>
                                        <asp:ListItem>TRG</asp:ListItem>
                                        <asp:ListItem>APP</asp:ListItem>
                                        <asp:ListItem>SO</asp:ListItem>
                                        <asp:ListItem>ST</asp:ListItem>
                                        <asp:ListItem>DI</asp:ListItem>
                                    </asp:DropDownList>
                                    : المادة
                                </div>
                                <br />
                                <div style="text-align: center">
                                    <h2>نقل المجوعه الى الواجب </h2>
                                </div>
                                <div style="text-align: right; font-size: x-large">
                                    <asp:TextBox ID="TextBox4" runat="server" CssClass="asptooltext" TextMode="Number"></asp:TextBox>
                                    : inc 
                        <br />
                                    <asp:TextBox ID="TextBox5" runat="server" CssClass="asptooltext" TextMode="Number"></asp:TextBox>
                                    : old hw 
                        <br />
                                    <asp:TextBox ID="TextBox6" runat="server" CssClass="asptooltext" TextMode="Number"></asp:TextBox>
                                    : old month 
                        <br />
                                    <asp:Button ID="Button10" runat="server" Text="نقل" CssClass="btnmrg" Font-Size="Large" OnClick="Button10_Click" />
                                </div>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
                <table style="border: medium solid #000000; width: 100%; text-align: center; vertical-align: central; height: 46px;">
                    <tr>
                        <td>
                            <asp:Label ID="Label101" runat="server" Text="ID    :" Font-Size="Larger"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" MaxLength="5" CssClass="auto-style3" Font-Size="Larger"></asp:TextBox></td>
                        <td>
                            <asp:Label ID="Label102" runat="server" Text="Hw nr.  :" Font-Size="Larger"></asp:Label>
                            <asp:TextBox ID="TextBox8" runat="server" MaxLength="2" TextMode="Number" CssClass="auto-style3" Font-Size="Larger" Width="48px"></asp:TextBox></td>
                        <td>
                            <asp:Label ID="Label103" runat="server" Text="month    :" Font-Size="Larger"></asp:Label>
                            <asp:TextBox ID="TextBox9" runat="server" MaxLength="2" TextMode="Number" CssClass="auto-style3" Font-Size="Larger" Width="57px"></asp:TextBox></td>
                        <td style="text-align: left">
                            <asp:Button ID="Button9" runat="server" Text="حذف الواجب" CssClass="asptoolbutton" OnClick="Button9_Click" Font-Size="Larger" /></td>

                    </tr>

                </table>
                 <table style="border: medium solid #000000; width: 100%; text-align: center; vertical-align: central; height: 46px;">
                    <tr>
                        <td>
                            <asp:Label ID="Label104" runat="server"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:DropDownList ID="DropDownList4" runat="server" AutoPostBack="True" CssClass="asptooldropdown" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td style="text-align:center">
                            <asp:Button ID="Button11" runat="server" Text="عرض الواجب" CssClass="asptoolbutton" OnClick="Button11_Click" Font-Size="Larger" Width="487px" /></td>

                    </tr>

                </table>
                <asp:Panel ID="Panelhw" runat="server">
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
                                <div style="text-align: left">
                                    <asp:Label ID="lblresultcorect" runat="server" Font-Size="Larger"></asp:Label>
                                </div>
                                <br />
                                <asp:Image ID="Image1" runat="server" Width="100%" />
                            </td>
                            <td style="text-align: center; border: solid 4px #000000; vertical-align: top;">
                                <asp:Button ID="btnQ1" runat="server" Text="Q 1" Visible="false" CssClass="btnmrg" OnClick="btnQ1_Click" />
                                <asp:Button ID="btnQ2" runat="server" Text="Q 2" Visible="false" CssClass="btnmrg" OnClick="btnQ2_Click" />
                                <asp:Button ID="btnQ3" runat="server" Text="Q 3" Visible="false" CssClass="btnmrg" OnClick="btnQ3_Click" />
                                <asp:Button ID="btnQ4" runat="server" Text="Q 4" Visible="false" CssClass="btnmrg" OnClick="btnQ4_Click" />
                                <asp:Button ID="btnQ5" runat="server" Text="Q 5" Visible="false" CssClass="btnmrg" OnClick="btnQ5_Click" />
                                <asp:Button ID="btnQ6" runat="server" Text="Q 6" Visible="false" CssClass="btnmrg" OnClick="btnQ6_Click" />
                                <asp:Button ID="btnQ7" runat="server" Text="Q 7" Visible="false" CssClass="btnmrg" OnClick="btnQ7_Click" />
                                <asp:Button ID="btnQ8" runat="server" Text="Q 8" Visible="false" CssClass="btnmrg" OnClick="btnQ8_Click" />
                                <asp:Button ID="btnQ9" runat="server" Text="Q 9" Visible="false" CssClass="btnmrg" OnClick="btnQ9_Click" />
                                <asp:Button ID="btnQ10" runat="server" Text="Q 10" Visible="false" CssClass="btnmrg" OnClick="btnQ10_Click" />
                                <asp:Button ID="btnQ11" runat="server" Text="Q 11" Visible="false" CssClass="btnmrg" OnClick="btnQ11_Click" />
                                <asp:Button ID="btnQ12" runat="server" Text="Q 12" Visible="false" CssClass="btnmrg" OnClick="btnQ12_Click" />
                                <asp:Button ID="btnQ13" runat="server" Text="Q 13" Visible="false" CssClass="btnmrg" OnClick="btnQ13_Click" />
                                <asp:Button ID="btnQ14" runat="server" Text="Q 14" Visible="false" CssClass="btnmrg" OnClick="btnQ14_Click" />
                                <asp:Button ID="btnQ15" runat="server" Text="Q 15" Visible="false" CssClass="btnmrg" OnClick="btnQ15_Click" />
                                <asp:Button ID="btnQ16" runat="server" Text="Q 16" Visible="false" CssClass="btnmrg" OnClick="btnQ16_Click" />
                                <asp:Button ID="btnQ17" runat="server" Text="Q 17" Visible="false" CssClass="btnmrg" OnClick="btnQ17_Click" />
                                <asp:Button ID="btnQ18" runat="server" Text="Q 18" Visible="false" CssClass="btnmrg" OnClick="btnQ18_Click" />
                                <asp:Button ID="btnQ19" runat="server" Text="Q 19" Visible="false" CssClass="btnmrg" OnClick="btnQ19_Click" />
                                <asp:Button ID="btnQ20" runat="server" Text="Q 20" Visible="false" CssClass="btnmrg" OnClick="btnQ20_Click" />
                                <asp:Button ID="btnQ21" runat="server" Text="Q 21" Visible="false" CssClass="btnmrg" OnClick="btnQ21_Click" />
                                <asp:Button ID="btnQ22" runat="server" Text="Q 22" Visible="false" CssClass="btnmrg" OnClick="btnQ22_Click" />
                                <asp:Button ID="btnQ23" runat="server" Text="Q 23" Visible="false" CssClass="btnmrg" OnClick="btnQ23_Click" />
                                <asp:Button ID="btnQ24" runat="server" Text="Q 24" Visible="false" CssClass="btnmrg" OnClick="btnQ24_Click" />
                                <asp:Button ID="btnQ25" runat="server" Text="Q 25" Visible="false" CssClass="btnmrg" OnClick="btnQ25_Click" />
                                <asp:Button ID="btnQ26" runat="server" Text="Q 26" Visible="false" CssClass="btnmrg" OnClick="btnQ26_Click" />
                                <asp:Button ID="btnQ27" runat="server" Text="Q 27" Visible="false" CssClass="btnmrg" OnClick="btnQ27_Click" />
                                <asp:Button ID="btnQ28" runat="server" Text="Q 28" Visible="false" CssClass="btnmrg" OnClick="btnQ28_Click" />
                                <asp:Button ID="btnQ29" runat="server" Text="Q 29" Visible="false" CssClass="btnmrg" OnClick="btnQ29_Click" />
                                <asp:Button ID="btnQ30" runat="server" Text="Q 30" Visible="false" CssClass="btnmrg" OnClick="btnQ30_Click" />
                                <asp:Button ID="btnQ31" runat="server" Text="Q 31" Visible="false" CssClass="btnmrg" OnClick="btnQ31_Click" />
                                <asp:Button ID="btnQ32" runat="server" Text="Q 32" Visible="false" CssClass="btnmrg" OnClick="btnQ32_Click" />
                                <asp:Button ID="btnQ33" runat="server" Text="Q 33" Visible="false" CssClass="btnmrg" OnClick="btnQ33_Click" />
                                <asp:Button ID="btnQ34" runat="server" Text="Q 34" Visible="false" CssClass="btnmrg" OnClick="btnQ34_Click" />
                                <asp:Button ID="btnQ35" runat="server" Text="Q 35" Visible="false" CssClass="btnmrg" OnClick="btnQ35_Click" />
                                <asp:Button ID="btnQ36" runat="server" Text="Q 36" Visible="false" CssClass="btnmrg" OnClick="btnQ36_Click" />
                                <asp:Button ID="btnQ37" runat="server" Text="Q 37" Visible="false" CssClass="btnmrg" OnClick="btnQ37_Click" />
                                <asp:Button ID="btnQ38" runat="server" Text="Q 38" Visible="false" CssClass="btnmrg" OnClick="btnQ38_Click" />
                                <asp:Button ID="btnQ39" runat="server" Text="Q 39" Visible="false" CssClass="btnmrg" OnClick="btnQ39_Click" />
                                <asp:Button ID="btnQ40" runat="server" Text="Q 40" Visible="false" CssClass="btnmrg" OnClick="btnQ40_Click" />
                                <asp:Button ID="btnQ41" runat="server" Text="Q 41" Visible="false" CssClass="btnmrg" OnClick="btnQ41_Click" />
                                <asp:Button ID="btnQ42" runat="server" Text="Q 42" Visible="false" CssClass="btnmrg" OnClick="btnQ42_Click" />
                                <asp:Button ID="btnQ43" runat="server" Text="Q 43" Visible="false" CssClass="btnmrg" OnClick="btnQ43_Click" />
                                <asp:Button ID="btnQ44" runat="server" Text="Q 44" Visible="false" CssClass="btnmrg" OnClick="btnQ44_Click" />
                                <asp:Button ID="btnQ45" runat="server" Text="Q 45" Visible="false" CssClass="btnmrg" OnClick="btnQ45_Click" />
                                <asp:Button ID="btnQ46" runat="server" Text="Q 46" Visible="false" CssClass="btnmrg" OnClick="btnQ46_Click" />
                                <asp:Button ID="btnQ47" runat="server" Text="Q 47" Visible="false" CssClass="btnmrg" OnClick="btnQ47_Click" />
                                <asp:Button ID="btnQ48" runat="server" Text="Q 48" Visible="false" CssClass="btnmrg" OnClick="btnQ48_Click" />
                                <asp:Button ID="btnQ49" runat="server" Text="Q 49" Visible="false" CssClass="btnmrg" OnClick="btnQ49_Click" />
                                <asp:Button ID="btnQ50" runat="server" Text="Q 50" Visible="false" CssClass="btnmrg" OnClick="btnQ50_Click" />
                                <asp:Button ID="btnQ51" runat="server" Text="Q 51" Visible="false" CssClass="btnmrg" OnClick="btnQ51_Click" />
                                <asp:Button ID="btnQ52" runat="server" Text="Q 52" Visible="false" CssClass="btnmrg" OnClick="btnQ52_Click" />
                                <asp:Button ID="btnQ53" runat="server" Text="Q 53" Visible="false" CssClass="btnmrg" OnClick="btnQ53_Click" />
                                <asp:Button ID="btnQ54" runat="server" Text="Q 54" Visible="false" CssClass="btnmrg" OnClick="btnQ54_Click" />
                                <asp:Button ID="btnQ55" runat="server" Text="Q 55" Visible="false" CssClass="btnmrg" OnClick="btnQ55_Click" />
                                <asp:Button ID="btnQ56" runat="server" Text="Q 56" Visible="false" CssClass="btnmrg" OnClick="btnQ56_Click" />
                                <asp:Button ID="btnQ57" runat="server" Text="Q 57" Visible="false" CssClass="btnmrg" OnClick="btnQ57_Click" />
                                <asp:Button ID="btnQ58" runat="server" Text="Q 58" Visible="false" CssClass="btnmrg" OnClick="btnQ58_Click" />
                                <asp:Button ID="btnQ59" runat="server" Text="Q 59" Visible="false" CssClass="btnmrg" OnClick="btnQ59_Click" />
                                <asp:Button ID="btnQ60" runat="server" Text="Q 60" Visible="false" CssClass="btnmrg" OnClick="btnQ60_Click" />
                                <asp:Button ID="btnQ61" runat="server" Text="Q 61" Visible="false" CssClass="btnmrg" OnClick="btnQ61_Click" />
                                <asp:Button ID="btnQ62" runat="server" Text="Q 62" Visible="false" CssClass="btnmrg" OnClick="btnQ62_Click" />
                                <asp:Button ID="btnQ63" runat="server" Text="Q 63" Visible="false" CssClass="btnmrg" OnClick="btnQ63_Click" />
                                <asp:Button ID="btnQ64" runat="server" Text="Q 64" Visible="false" CssClass="btnmrg" OnClick="btnQ64_Click" />
                                <asp:Button ID="btnQ65" runat="server" Text="Q 65" Visible="false" CssClass="btnmrg" OnClick="btnQ65_Click" />
                                <asp:Button ID="btnQ66" runat="server" Text="Q 66" Visible="false" CssClass="btnmrg" OnClick="btnQ66_Click" />
                                <asp:Button ID="btnQ67" runat="server" Text="Q 67" Visible="false" CssClass="btnmrg" OnClick="btnQ67_Click" />
                                <asp:Button ID="btnQ68" runat="server" Text="Q 68" Visible="false" CssClass="btnmrg" OnClick="btnQ68_Click" />
                                <asp:Button ID="btnQ69" runat="server" Text="Q 69" Visible="false" CssClass="btnmrg" OnClick="btnQ69_Click" />
                                <asp:Button ID="btnQ70" runat="server" Text="Q 70" Visible="false" CssClass="btnmrg" OnClick="btnQ70_Click" />
                                <asp:Button ID="btnQ71" runat="server" Text="Q 71" Visible="false" CssClass="btnmrg" OnClick="btnQ71_Click" />
                                <asp:Button ID="btnQ72" runat="server" Text="Q 72" Visible="false" CssClass="btnmrg" OnClick="btnQ72_Click" />
                                <asp:Button ID="btnQ73" runat="server" Text="Q 73" Visible="false" CssClass="btnmrg" OnClick="btnQ73_Click" />
                                <asp:Button ID="btnQ74" runat="server" Text="Q 74" Visible="false" CssClass="btnmrg" OnClick="btnQ74_Click" />
                                <asp:Button ID="btnQ75" runat="server" Text="Q 75" Visible="false" CssClass="btnmrg" OnClick="btnQ75_Click" />
                                <asp:Button ID="btnQ76" runat="server" Text="Q 76" Visible="false" CssClass="btnmrg" OnClick="btnQ76_Click" />
                                <asp:Button ID="btnQ77" runat="server" Text="Q 77" Visible="false" CssClass="btnmrg" OnClick="btnQ77_Click" />
                                <asp:Button ID="btnQ78" runat="server" Text="Q 78" Visible="false" CssClass="btnmrg" OnClick="btnQ78_Click" />
                                <asp:Button ID="btnQ79" runat="server" Text="Q 79" Visible="false" CssClass="btnmrg" OnClick="btnQ79_Click" />
                                <asp:Button ID="btnQ80" runat="server" Text="Q 80" Visible="false" CssClass="btnmrg" OnClick="btnQ80_Click" />
                                <asp:Button ID="btnQ81" runat="server" Text="Q 81" Visible="false" CssClass="btnmrg" OnClick="btnQ81_Click" />
                                <asp:Button ID="btnQ82" runat="server" Text="Q 82" Visible="false" CssClass="btnmrg" OnClick="btnQ82_Click" />
                                <asp:Button ID="btnQ83" runat="server" Text="Q 83" Visible="false" CssClass="btnmrg" OnClick="btnQ83_Click" />
                                <asp:Button ID="btnQ84" runat="server" Text="Q 84" Visible="false" CssClass="btnmrg" OnClick="btnQ84_Click" />
                                <asp:Button ID="btnQ85" runat="server" Text="Q 85" Visible="false" CssClass="btnmrg" OnClick="btnQ85_Click" />
                                <asp:Button ID="btnQ86" runat="server" Text="Q 86" Visible="false" CssClass="btnmrg" OnClick="btnQ86_Click" />
                                <asp:Button ID="btnQ87" runat="server" Text="Q 87" Visible="false" CssClass="btnmrg" OnClick="btnQ87_Click" />
                                <asp:Button ID="btnQ88" runat="server" Text="Q 88" Visible="false" CssClass="btnmrg" OnClick="btnQ88_Click" />
                                <asp:Button ID="btnQ89" runat="server" Text="Q 89" Visible="false" CssClass="btnmrg" OnClick="btnQ89_Click" />
                                <asp:Button ID="btnQ90" runat="server" Text="Q 90" Visible="false" CssClass="btnmrg" OnClick="btnQ90_Click" />
                                <asp:Button ID="btnQ91" runat="server" Text="Q 91" Visible="false" CssClass="btnmrg" OnClick="btnQ91_Click" />
                                <asp:Button ID="btnQ92" runat="server" Text="Q 92" Visible="false" CssClass="btnmrg" OnClick="btnQ92_Click" />
                                <asp:Button ID="btnQ93" runat="server" Text="Q 93" Visible="false" CssClass="btnmrg" OnClick="btnQ93_Click" />
                                <asp:Button ID="btnQ94" runat="server" Text="Q 94" Visible="false" CssClass="btnmrg" OnClick="btnQ94_Click" />
                                <asp:Button ID="btnQ95" runat="server" Text="Q 95" Visible="false" CssClass="btnmrg" OnClick="btnQ95_Click" />
                                <asp:Button ID="btnQ96" runat="server" Text="Q 96" Visible="false" CssClass="btnmrg" OnClick="btnQ96_Click" />
                                <asp:Button ID="btnQ97" runat="server" Text="Q 97" Visible="false" CssClass="btnmrg" OnClick="btnQ97_Click" />
                                <asp:Button ID="btnQ98" runat="server" Text="Q 98" Visible="false" CssClass="btnmrg" OnClick="btnQ98_Click" />
                                <asp:Button ID="btnQ99" runat="server" Text="Q 99" Visible="false" CssClass="btnmrg" OnClick="btnQ99_Click" />
                                <asp:Button ID="btnQ100" runat="server" Text="Q 100" Visible="false" CssClass="btnmrg" OnClick="btnQ100_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Button5" />
                <asp:PostBackTrigger ControlID="Button1" />
                <asp:PostBackTrigger ControlID="Button2" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
