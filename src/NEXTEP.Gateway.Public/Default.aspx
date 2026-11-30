<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Public.Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="Style/receipt.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrapper">
            <div class="holder">
                <div class="normalButton" id="printing">Print</div>
                <br />
                <div class="receipt" style="" runat="server" id="receiptDiv">  
                </div>                
            </div>
        </div>

    </form>
    <script type="text/javascript">
        var printing = document.getElementById('printing');
        printing.style.cursor = 'pointer';
        printing.onclick = function () {
            window.print();
        };
    </script> 
</body>    
</html>
