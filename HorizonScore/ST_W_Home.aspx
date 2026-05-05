<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ST_W_Home.aspx.cs" Inherits="HorizonScore.ST_W_Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <link rel="stylesheet" href="styleprogram.css" type="text/css" />
    <title>Horizon Acadmy</title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            margin: 20px;
            background: linear-gradient(#0c97fc,#FFF);
            font-family: 'Times New Roman';
            min-height:100vh;
        }

        .divrole {
            margin-top: 20px;
            margin-bottom: 20px;
            text-align: right;
            vertical-align: top;
        }

        .spantext {
            font-size: 25px;
            position: relative;
            top: 0;
            right: 20px;
        }

        .txt {
            border-radius: 10px;
            width: 300px;
            height: 40px;
            font-size: 20px;
            margin-top: 10px;
            margin-bottom: 20px;
            margin-right: 30px;
            text-align: right;
            border: solid 3px;
        }

        .drp {
            border-radius: 10px;
            width: 200px;
            height: 40px;
            font-family: 'Times New Roman';
            font-size: 20px;
            margin-top: 10px;
            margin-bottom: 20px;
            margin-right: 30px;
            text-align: right;
            border: solid 3px;
        }

        .btnv {
            border-radius: 10px;
            width: 80px;
            height: 50px;
            margin-top: 10px;
            margin-bottom: 20px;
            margin-right: 30px;
            font-size: 30px;
            font-family: 'Microsoft Uighur';
            font-weight: 700;
            color: #fff;
            background: linear-gradient(#FFF,#050505);
        }

        .tdstyle {
            text-align: center;
        }
        #btndown{
            color:black;
            background-color:#0c97fc;
            border:solid 3px #000;
            border-radius:10px;
            width:300px;
            height:50px;
        }
        #btndown2{
            color:black;
            background-color:#0c97fc;
            border:solid 3px #000;
            border-radius:10px;
            width:300px;
            height:50px;
            margin-right:30px;
        }
    </style>
</head>
<body dir="rtl">
        <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server" style="width: 100%">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div style="text-align: center;">
            <img id="logoimg" src="datay/ll.png" alt="Horizon" style="width: 90%; height: 90%; margin: 30px auto; border-radius: 30px;" />
        </div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <h1 style="text-align: center; color: #FFF">Wellcome to Horizon Acadmy</h1>
                            <br />
                        </td>
                    </tr>
                    <tr id="tr1" runat="server">
                        <td class="tdstyle">
                            <div id="div1" runat="server">
                                <h2>تعليمات لتشغيل النظام</h2>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox1" runat="server" OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">اولا : في حالة دخول الطالب لاول مره علي البرنامج يجب قراءة جميع الشروط و الموافقه عليها  للانتقال الي المرحله التالية ولن يتم تفعيل زر الانتقال إلا عند الموافقه
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox2" runat="server" OnCheckedChanged="CheckBox2_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثانيا : يجب ضبط تاريخ الهاتف  حتي يمكنك الولوج للنظام </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox3" runat="server" OnCheckedChanged="CheckBox3_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثالثا : اذا حدث خطأ ما فلا يجب الارتجال بل اعرض المشكله علي المرشد (المسؤل) ولا يجب ان تعيد تحميل الصفحه منعا لفقدان البيانات من الصفحه و 
                                         اذا حدث ذلك سيتم تنبيهك من خلال الصفحه للتأكيد عليك بعدم اعادة تحميل الصفحه
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox4" runat="server" OnCheckedChanged="CheckBox4_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">رابعا : تسجيل الدخول سيكون من خلال رقم تعريف الطالب </span><span class="spantext">( ID )</span><span class="spantext">و كلمة السر</span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox5" runat="server" OnCheckedChanged="CheckBox5_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">خامسا : يجب تحميل برنامج لتشغيل ملفات من نوع</span><span class="spantext">( PDF )</span>
                                </div>
                            </div>
                            <br />
                            <div style="text-align: center">
                                <asp:Button ID="Button2" runat="server" CssClass="btnv" Text="التالي" OnClick="Button2_Click" Visible="False" />
                            </div>
                        </td>
                    </tr>
                    <tr id="tr2" runat="server" visible="false">
                        <td class="tdstyle">
                            <div id="div2" runat="server">
                                <h2>للاستفاده القصوى من برنامج هورايزون   </h2>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox7" runat="server" OnCheckedChanged="CheckBox7_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">اولا : الالتزام بالحضور فى المواعيد المحدده
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox8" runat="server" OnCheckedChanged="CheckBox8_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثانيا : الالتزام بالتعليمات التى يشار اليها </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox9" runat="server" OnCheckedChanged="CheckBox9_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثالثا : محاوله تنفيذ اكبر قدر من المهام المطلوبه 
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox10" runat="server" OnCheckedChanged="CheckBox10_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">رابعا : حل الواجب المنزلى فى نفس اليوم</span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox11" runat="server" OnCheckedChanged="CheckBox11_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">خامسا : عدم الاستعانه باى وسيله مساعده خارجيه فى حل الواجب او لتحسين المعلومه</span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox12" runat="server" OnCheckedChanged="CheckBox12_CheckedChanged" AutoPostBack="True" />
                                     <span class="spantext">سادسا : فى حاله حدوث مشكله ما او خلل او قصور فى الفهم او التحصيل اللجوء الى المرشد </span><span class="spantext">( Guide )</span><span class="spantext">المسؤل واذا لم تحل المشكله عليك اللجوء للاداره </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox6" runat="server" OnCheckedChanged="CheckBox6_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">نحن هنا فى خدمتك  فكن على يقين ان هدفنا نجاحك </span>
                                </div>
                                <div style="text-align: center">
                                    <asp:Button ID="Button3" runat="server" CssClass="btnv" Text="التالي" OnClick="Button3_Click" Visible="False" />
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr id="tr3" runat="server" visible="false">
                        <td class="tdstyle">
                            <div id="div3" runat="server">
                                <h2>طريقه العمل خلال الحصه</h2>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox13" runat="server" OnCheckedChanged="CheckBox13_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">اولا : تبدأ الحصه فى الموعد المحدد لها واول شىء يقوم الطالب به هو رفع ملف الواجب فى حاله عدم رفع الواجب لن يستطيع الطالب الانتقال الى المرحله التاليه
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox14" runat="server" OnCheckedChanged="CheckBox14_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثانيا : بعد رفع الواجب ننتقل الى تصحيح اخطاء الواجب السابق ويجب على الطالب التاكد من معرفه اخطائه</span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox15" runat="server" OnCheckedChanged="CheckBox15_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثالثا : بعد معرفه الاخطاء ينتقل الطالب الى حل امتحان دورى محدد بوقت </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox16" runat="server" OnCheckedChanged="CheckBox16_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">رابعا : شرح الدرس</span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox17" runat="server" OnCheckedChanged="CheckBox17_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">خامسا : تنزيل ملف الواجب وملخص الدرس</span>
                                </div>
                                <div style="text-align: center">
                                    <asp:Button ID="Button4" runat="server" CssClass="btnv" Text="التالي" OnClick="Button4_Click" Visible="False" />
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr id="tr4" runat="server" visible="false">
                        <td class="tdstyle">
                            <div id="div4" runat="server">
                                <h2>Puple Sheet </h2>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox19" runat="server" OnCheckedChanged="CheckBox19_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">اولا :عند تثبيت البرنامج يجب الموافقه على طلب الدخول الى الملفات والا لن يتم استكمال عمليه التثبيت 
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox20" runat="server" OnCheckedChanged="CheckBox20_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثانيا : يجب إدخال  ID ثم رقم الواجب الموجود على ملف الواجب
                                    </span></span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox21" runat="server" OnCheckedChanged="CheckBox21_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">ثالثا : ملف puple sheet يحتوى على 100 فقره عليك استخدام عدد الاسئله المحدد فى ملف الواجب ثم الضغط على زر انهاء ثم الموافقه
                                    </span>
                                </div>
                                <div class="divrole">
                                    <asp:CheckBox ID="CheckBox22" runat="server" OnCheckedChanged="CheckBox22_CheckedChanged" AutoPostBack="True" />
                                    <span class="spantext">رابعا :سيتم حفظ ملف الواجب فى ذاكره الهاتف فى ملف "DCIM/Horizon"</span>
                                    <br />
                                    <br />
                                    <div style="text-align:center;"><h2>وفقـنـا الله و ايـاكـم</h2></div>
                                </div>
                                <div class="divrole" style="text-align:center;width:100%;">
                                    <span class="spantext">
                                        &nbsp;<asp:Button ID="btndown" runat="server" Text="Download Horizon APK less than android 8.0" OnClick="btndown_Click"/>
                                        <asp:Button ID="btndown2" runat="server" Text="Download Horizon APK more than android 8.0" OnClick="btndown2_Click"/></span>
                                </div>
                                <div style="text-align: center">
                                    <asp:Button ID="Button5" runat="server" CssClass="btnv" Text="التالي" OnClick="Button5_Click" Visible="False" />
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr id="tr5" runat="server" visible="false">
                        <td style="text-align: right;">
                            <h2>إسم الطالب رباعي باللغة العربية</h2>
                            <asp:TextBox ID="TextBox1" CssClass="txt" placeholder="هذا الحقل مطلوب" runat="server"></asp:TextBox>
                            <br />
                            <h2>الرقم السري</h2>
                            <asp:TextBox ID="TextBox2" placeholder="هذا الحقل مطلوب" MaxLength="30" CssClass="txt" runat="server" TextMode="Password"></asp:TextBox>
                            <br />
                            <h2>اعد ادخال الرقم السري</h2>
                            <asp:TextBox ID="TextBox4" CssClass="txt" MaxLength="30" placeholder="هذا الحقل مطلوب" runat="server" TextMode="Password"></asp:TextBox>
                            <br />
                            <br />
                            <h2>رقم تلفون الطالب</h2>
                            <asp:TextBox ID="TextBox5" CssClass="txt" MaxLength="11" placeholder="هذا الحقل مطلوب" runat="server" TextMode="Phone"></asp:TextBox>
                            <br />
                            <br />
                            <h2>رقم تلفون ولي الامر</h2>
                            <asp:TextBox ID="TextBox3" CssClass="txt" MaxLength="11" placeholder="هذا الحقل مطلوب" runat="server" TextMode="Phone"></asp:TextBox>
                            <br />
                            <h2>الصف</h2>
                            <asp:DropDownList ID="DropDownList1" placeholder="اختر" CssClass="drp" runat="server">
                                <asp:ListItem Value="1h">الاول ثانوي</asp:ListItem>
                                <asp:ListItem Value="2h">الثاني الثانوي</asp:ListItem>
                                <asp:ListItem Value="3h">الثالث الثانوي</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <h2>لغة الدراسة</h2>
                            <asp:DropDownList ID="DropDownList2" CssClass="drp" placeholder="اختر" runat="server">
                                <asp:ListItem Value="a">العربيه</asp:ListItem>
                                <asp:ListItem Value="e">الانجليزيه</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <h2>مجموعة</h2>
                            <asp:DropDownList ID="DropDownList3" CssClass="drp" placeholder="اختر" runat="server">
                                <asp:ListItem Value="A">A</asp:ListItem>
                                <asp:ListItem Value="B">B</asp:ListItem>
                                <asp:ListItem Value="C">C</asp:ListItem>
                            </asp:DropDownList>
                            <div style="text-align: center;">
                                <asp:Button ID="Button1" runat="server" CssClass="btnv" Text="تأكيد" OnClick="Button1_Click" />
                                <br />
                                <asp:Label ID="Label1" ForeColor="#ff0000" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr id="tr6" runat="server" visible="false">
                        <td class="tdstyle">
                            <h1>لقد تم تسجيل البيانات بنجاح</h1>
                            <h1>ID</h1>
                            <h1><asp:Label ID="lblidnew" runat="server" Text="2he21"></asp:Label></h1>
                            <h3><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Log_in.aspx">Go to Log in</asp:HyperLink></h3>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btndown"/>
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
