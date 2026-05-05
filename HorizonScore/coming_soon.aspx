<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="coming_soon.aspx.cs" Inherits="HorizonScore.coming_soon" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Horizon</title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            background: #050505;
        }

        .cube {
            position: relative;
            width: 200px;
            height: 200px;
            transform-style: preserve-3d;
            animation: animate 4s linear infinite;
        }

        @keyframes animate {
            0% {
                transform: rotateX(-30deg) rotateY(0deg);
            }

            100% {
                transform: rotateX(-30deg) rotateY(360deg);
            }
        }

        .cube div {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            transform-style: preserve-3d;
        }

            .cube div span {
                position: absolute;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: linear-gradient(#151515,#0094ff);
                transform: rotateY(calc(90deg * var(--i))) translateZ(100px);
            }

        .top {
            position: absolute;
            top: 0;
            left: 0;
            width: 200px;
            height: 200px;
            background: #222;
            transform: rotateX(90deg) translateZ(100px);
        }

            .top::before {
                content: '';
                position: absolute;
                top: 0;
                left: 0;
                width: 200px;
                height: 200px;
                background: #0094ff;
                transform: translateZ(-280px);
                filter: blur(20px);
                box-shadow: 0 0 120px rgba(60,90,255,0.2), 0 0 200px rgba(60,90,255,0.4), 0 0 300px rgba(60,90,255,0.6), 0 0 400px rgba(60,90,255,0.8), 0 0 500px rgba(60,90,255,1)
            }
    </style>
</head>
<body style="width:100%">
    <form id="form1" runat="server">
        <div style="width:100%;height:500px;">
        <div class="cube">
            <div class="top"></div>
            <div>
                <span style="--i: 0"></span>
                <span style="--i: 1"></span>
                <span style="--i: 2"></span>
                <span style="--i: 3"></span>
            </div>
        </div>
            </div>
    </form>
</body>
</html>
