<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Temperature.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Enter the temperature
            <asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <br />
            <br />
            <asp:RadioButton ID="RadioButton1" runat="server" AutoPostBack="True" Text="celsius to Fahrenheit" OnCheckedChanged="RadioButton1_CheckedChanged" />
            <br />
            <br />
            <asp:RadioButton ID="RadioButton2" runat="server" AutoPostBack="True" OnCheckedChanged="RadioButton2_CheckedChanged" Text="Faherenheit To Celsius" />
            <br />
            <br />
            <asp:Label ID="Label1" runat="server" Text="Result:"></asp:Label>
        </div>
    </form>
</body>
</html>

