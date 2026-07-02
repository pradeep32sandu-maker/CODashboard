<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="YellowPage.aspx.cs" Inherits="CODashboard.WebForm2" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body marginheight="0" topmargin="0" marginwidth="100px" leftmargin="0">
    <form id="form1" runat="server">
    <center>
        <div>
            <%--<asp:Button ID="btnPrint" OnClick="btnPrint_Click" runat="server" Text="Print" />--%>
            
             <table id="Table1" runat="server" style=""   cellspacing="0" align="center" width="800" cellpadding="0">
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                     <td colspan="2" width="125" align="center" class="header-text" style="color: #000; font-family: Verdana;
                                                    font-size: 15px; text-transform: uppercase; padding: 10px 10px; font-weight: bold;">
                                                    <img src="https://www.countryoven.com/images/COFinalLogo-02.jpg" width="200" height="100" />
                                                </td>
                </tr>
                 <tr>
                    <td><br /></td>
                </tr>
                  <tr>
                    <td><br /></td>
                </tr> <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td style="font-size:25px;">Hello!</td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td colspan="2" style="font-size:20px;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Greetings from Country Oven! This Gift is being delivered to you with the best Wishes and Greeting from</td>
                </tr>
                <tr>
                    <td><br /><br /></td>
                </tr>
                <tr>
                    <td  colspan="2" style="font-family:Arial;font-size:20px; padding-left:30px; text-align:left">
                       Mr/Ms..............<asp:Label ID="lblSenderName" runat="server"></asp:Label>..................................
                    </td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr><tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td colspan="2" style="font-size:20px;">This has been made possible through our website. We hope you are delighted to receive it.</td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td  colspan="2" style="font-size:20px;">If you are pleased with our services, please inform your friends and relatives in India and aboard. So that

we get another opportunity to spread happiness.</td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td  colspan="2" style="font-size:20px;">We welcome your valuable ideas and suggestions in order to improve our services further.</td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td  colspan="2" style="font-size:20px;"><b>We look forward to serving you again through Country Oven.</b></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr>
                    <td><br /></td>
                </tr>
                <tr><td style="padding-left:30px;text-align:left;font-size:20px;">
                       Order No:&nbsp;&nbsp; <asp:Label ID="lblOrderId" runat="server"></asp:Label>
                    </td>
                    <td style="text-align:right">With&nbsp;Best&nbsp;Wishes,</td>
                </tr>
                <tr><td style="padding-left:30px;text-align:left;font-size:20px;">
                   Delivery Date:&nbsp;&nbsp;<asp:Label ID="lblDeliveryDate" runat="server"></asp:Label>
                    </td>
                    <td style="text-align:right;font-size:20px;"><b>Country&nbsp;Oven</b></td>
                </tr> <tr><td>&nbsp;</td>
                    <td style="text-align:right;font-size:20px;">Have&nbsp;a&nbsp;nice&nbsp;day&nbsp;every&nbsp;day</td>
                </tr> <tr>
                    <td><br /></td>
                </tr> <tr>
                    <td><br /></td>
                </tr> <tr>
                    <td><br /></td>
                </tr> 
                <tr><td>&nbsp;</td>
                    <td style="text-align:right;font-size:20px;">Customer&nbsp;Relations&nbsp;Executive</td>
                </tr>
               
                <tr>
                    <td><br /><br /></td>
                </tr>
               
               
                <tr>
                    <td></td>
                </tr>
            </table>
        </div>
        </center>
    </form>
</body>
</html>
