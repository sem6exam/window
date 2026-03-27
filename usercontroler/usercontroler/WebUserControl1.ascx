<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WebUserControl1.ascx.cs" Inherits="usercontroler.WebUserControl1" %>

<asp:Label ID="Label1" runat="server" Text="Name: "></asp:Label>
&nbsp;<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
<p>
    <asp:Label ID="Label2" runat="server" Text="City: "></asp:Label>
&nbsp;<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
</p>
<asp:Button ID="Button1" runat="server" Text="Submit" OnClick="Button1_Click"/>
<p>
    &nbsp;</p>
<asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>


