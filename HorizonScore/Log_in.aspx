<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Log_in.aspx.cs" Inherits="HorizonScore.Log_in" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Horizon Log in</title>
    <link rel="stylesheet" href="styleprogram.css" />
    <link rel="stylesheet" href="styles/log_in_style.css" />
</head>
<body>
    <script type="text/javascript">
        document.addEventListener('contextmenu', (e) => { e.preventDefault(); })
    </script>
    <form id="form1" runat="server">
        <div class="allform">
            <div>
                <img src="datay/ll.png" width="100%" alt="Horizon" />
            </div>
            <div class="form">
                <p class="form-title">Sign in to your account</p>
                <div class="input-container">
                     <br />
                     <br />
                    <div class="wave-group">
                        <input required="" type="text" class="input" id="txtid" runat="server" />
                        <span class="bar"></span>
                        <label class="label">
                            <span class="label-char" style="--index: 0">E</span>
                            <span class="label-char" style="--index: 1">n</span>
                            <span class="label-char" style="--index: 2">t</span>
                            <span class="label-char" style="--index: 3">e</span>
                            <span class="label-char" style="--index: 4">r</span>
                            <span class="label-char txttrwns" style="--index: 5">_</span>
                            <span class="label-char" style="--index: 6">y</span>
                            <span class="label-char" style="--index: 7">o</span>
                            <span class="label-char" style="--index: 8">u</span>
                            <span class="label-char" style="--index: 9">r</span>
                            <span class="label-char txttrwns" style="--index: 10">_</span>
                            <span class="label-char" style="--index: 11">I</span>
                            <span class="label-char" style="--index: 12">D</span>
                        </label>
                    </div>
                </div>
                <div class="input-container">
                    <br />
                     <br />
                    <div class="wave-group">
                        <input required="" type="password" class="input" id="txtpass" runat="server" />
                        <span class="bar"></span>
                        <label class="label">
                            <span class="label-char" style="--index: 0">E</span>
                            <span class="label-char" style="--index: 1">n</span>
                            <span class="label-char" style="--index: 2">t</span>
                            <span class="label-char" style="--index: 3">e</span>
                            <span class="label-char" style="--index: 4">r</span>
                            <span class="label-char txttrwns" style="--index: 5">_</span>
                            <span class="label-char" style="--index: 6">y</span>
                            <span class="label-char" style="--index: 7">o</span>
                            <span class="label-char" style="--index: 8">u</span>
                            <span class="label-char" style="--index: 9">r</span>
                            <span class="label-char txttrwns" style="--index: 10">_</span>
                            <span class="label-char" style="--index: 11">p</span>
                            <span class="label-char" style="--index: 12">a</span>
                            <span class="label-char" style="--index: 13">s</span>
                            <span class="label-char" style="--index: 14">s</span>
                            <span class="label-char" style="--index: 15">w</span>
                            <span class="label-char" style="--index: 16">o</span>
                            <span class="label-char" style="--index: 17">r</span>
                            <span class="label-char" style="--index: 18">d</span>
                        </label>
                    </div>
                    <asp:Label ID="lblerror" runat="server"></asp:Label>
                </div>
                <br />
                <asp:Button Text="Sign in" ID="btnlogin" CssClass="submit" runat="server" OnClick="btnlogin_Click" BackColor="#0080FF" Font-Bold="True" ForeColor="White" />
                <p class="signup-link">
                    <br />
                    No account?
                    <asp:Button Text="Sign up" ID="btnsignup" CssClass="submit btnup" runat="server" OnClick="btnsignup_Click" />
                </p>
            </div>


            <%-- <asp:Button Text="Exam" ID="btnexam" CssClass="btnlog" runat="server" OnClick="btnexam_Click"/>--%>
            <asp:Panel ID="Panel3" runat="server"></asp:Panel>
        </div>
    </form>
</body>
</html>
