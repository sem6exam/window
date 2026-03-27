<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Currency.WebForm1" %>

<!DOCTYPE html> 
<html xmlns="http://www.w3.org/1999/xhtml"> 
<head runat="server"> 
<title></title> 
</head> 
<body> 
<form id="form1" runat="server"> 
<div> 
<asp:Label ID="Label1" runat="server" Text="Enter Amount : "></asp:Label> <asp:TextBox ID="TextBox1" runat="server" 
OnTextChanged="TextBox1_TextChanged"></asp:TextBox> 
<br /> 
<br /> 
<asp:RadioButton ID="RadioButton1" runat="server" AutoPostBack="True" OnCheckedChanged="RadioButton1_CheckedChanged" Text="Dollar To Rupees" /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
<asp:RadioButton ID="RadioButton2" runat="server" AutoPostBack="True" OnCheckedChanged="RadioButton2_CheckedChanged" Text="Rupees To Dollar" /> <br /> 
<br /> 
<asp:RadioButton ID="RadioButton3" runat="server" AutoPostBack="True" OnCheckedChanged="RadioButton3_CheckedChanged" Text="Euro To Dollar" /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
<asp:RadioButton ID="RadioButton4" runat="server" AutoPostBack="True" OnCheckedChanged="RadioButton4_CheckedChanged" Text="Dollar To Euro" /> <br /> 
<br /> 
<asp:Label ID="Label2" runat="server" Text="Label"></asp:Label> 
</div> 
</form> 
</body> 
