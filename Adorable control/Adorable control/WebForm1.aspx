<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Adorable_control.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <h1> Adrotater Practical</h1>
            </center>
        </div>
        <asp:AdRotator ID="AdRotator1" runat="server" AdvertisementFile="~/Scripts/XMLFile1.xml"  />
        
    </form>
</body>
</html>
