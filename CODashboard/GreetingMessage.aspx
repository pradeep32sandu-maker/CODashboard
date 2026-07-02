<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="GreetingMessage.aspx.cs" Inherits="CODashboard.GreetingMessage" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <center>
        <div>
            <%--<asp:Button ID="btnPrint" OnClick="btnPrint_Click" runat="server" Text="Print" />--%>
            <table runat="server" width="100%" cellpadding="0" cellspacing="0" id="carttable">
                <tr>
                    <td> <br /></td>
                </tr>
                                <tr>
                    <td> <br /></td>
                </tr>
                <tr>
                    <td> <br /><br /><br /><br /><br /><br /><br /><br /><br /></td>
                </tr>
                <tr>
                    <td style="text-align:right;padding-left:600px;padding-top:5px; font-family:Calibri; font-size:24px;"><asp:Label ID="lblMessage" runat="server" ></asp:Label></td>
                </tr>

                </table>
    
    </div>
        </center>
    </form>
</body>
</html>
