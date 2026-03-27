<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WebForm1.aspx.cs" Inherits="usercontroler.WebForm1" %>
<%@ Register Src="~/WebUserControl1.ascx" TagPrefix="uc" TagName="MyControl" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <uc:MyControl ID="MyControl1" runat="server" />
        </div>
    </form>
</body>
</html>
