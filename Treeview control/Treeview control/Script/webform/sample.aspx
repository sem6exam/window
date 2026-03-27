<%@ Page Language="C#" AutoEventWireup="true" CodeFile="sample.aspx.cs" Inherits="Treeview_control.Script.webform.WebForm3" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sample TreeView</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TreeView ID="TreeView1" runat="server" OnSelectedNodeChanged="TreeView1_SelectedNodeChanged">
                <Nodes>
                    <asp:TreeNode Text="PROGRAMMING NODE" Value="PROGRAMMING">
                        <asp:TreeNode Text="JAVA" Value="java.aspx" NavigateUrl="java.aspx"></asp:TreeNode>
                        <asp:TreeNode Text="PYTHON" Value="python.aspx" NavigateUrl="python.aspx"></asp:TreeNode>
                    </asp:TreeNode>
                    <asp:TreeNode Text="STUDENT DETAILS" Value="STUDENT">
                        <asp:TreeNode Text="STUDENT DATA" Value="STUDENTDATA"></asp:TreeNode>
                    </asp:TreeNode>
                </Nodes>
            </asp:TreeView>

            <asp:DataList ID="DataList1" runat="server">
                <ItemTemplate>
                    <table border="1" cellpadding="5">
                        <tr>
                            <td>
                                ROLL NO: <%# Eval("sid") %> <br />
                                NAME: <%# Eval("sname") %> <br />
                                CLASS: <%# Eval("class") %> <br />
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>
        </div>
    </form>
</body>
</html>