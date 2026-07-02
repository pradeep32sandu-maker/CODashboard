<%@ Page Title="VendorOrderView" Language="C#"  AutoEventWireup="true" CodeBehind="VendorOrderView.aspx.cs" Inherits="CODashboard.VendorOrderView" %>
<html xmlns="http://www.w3.org/1999/xhtml">
    <head id="Head1" runat="server">
        <title></title>
    </head>
    <body>
        <form id="form1" runat="server">
            <div align="center" style="border: solid 1px black; width: 70%; margin-left:120px;">
                <table width="100%" cellpadding="0" cellspacing="0" id="carttable">
                    <tr>
                        <td width="20%">
                            &nbsp;
                        </td>
                        <td width="30%">
                            &nbsp;</td>
                        <td width="20%">
                        </td>
                        <td width="30%">
                        </td>
                    </tr>
                    <tr>
                        <th colspan="4" align="center">
                            <h5>Country Oven - Acknowledgement of Gift</h5>
                        </th>
                    </tr>
                    <tr>
                        <td colspan="4" align="right">
                            S.No :
                            <asp:Label ID="lblSerialno" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            Order No:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblOrderId" runat="server"></asp:Label>
                        </td>
                        <td align="right" colspan="2">
                            Recevied Date :
                            <asp:Label ID="lblOrderDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="2">
                            <div style="border: solid 1px black;">
                                <table width="100%">
                                    <tr style="font-weight: bold;">
                                        <td align="left">Delivery Date :</td>
                                        <td align="left">
                                            <asp:Label ID="lblDeliveryDate" runat="server"></asp:Label>
                                        </td>
                            
                                    </tr>
                                    <tr style="font-weight: bold;">
                                        <td align="left">Delivery Time :</td>
                                        <td align="left">
                                            <asp:Label ID="lblDeliveryTime" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="font-weight: bold;" id="digitalphotorow" runat="server" visible="false">
                                        <td align="left">Digital Photo :</td>
                                        <td align="left"><asp:Label ID="lblDigitalphoto" runat="server"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                        <td align="right" colspan="2" valign="top">
                            Delivery Status :<asp:Label ID="lblOrderSatus" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="font-weight: bold;">
                    
                        </td>
                        <td align="left" colspan="3" style="font-weight: bold;">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center" style="font-weight: bold;">
                            SENDER INFORMATION
                        </td>
                        <td colspan="2" align="center" style="font-weight: bold;">
                            RECIPIENT INFORMATION
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                             First Name :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblSenderName" runat="server"></asp:Label>
                        </td>
                        
                        <td align="right">
                            Recipient Name :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblRecipientName" runat="server"></asp:Label>
                        </td>
                        
                    </tr>
                    <tr> <td align="right">
                             Last Name :
                        </td>
                        <td align="left">
                            <asp:Label ID="lbllastname" runat="server"></asp:Label>
                        </td>
                       </tr>




                     <tr> <td align="right">
                             Email :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblcustomeremail" runat="server"></asp:Label>
                        </td>
                       </tr>



                    <tr>
                        <td align="right">
                            Country :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCountry" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            Address1 :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblAddress1" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                    
                        </td>
                        <td align="left">
                    
                        </td>
                        <td align="right">
                            Address2 :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblAddress2" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                    
                        </td>
                        <td align="left">
                    
                        </td>
                        <td align="right">
                            Landmark :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLandMark" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            City :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblRecipientCity" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            State :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblRecipientState" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            Country :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblRecipientCountry" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            Phone No :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblRecipientPhoneNo" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            Mobile No :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td align="left">
                        </td>
                        <td align="right">
                            Zip Code :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblZipcode" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            Sender Comments :
                            <asp:Label ID="lblSenderComments" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Literal ID="litOrderProduct" runat="server"></asp:Literal>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="font-size: 12px; font-weight: bold;">
                            DECLARATION
                    
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <p>
                                I have received above mentioned product(s) as a Gift Item(s) through Country Oven. I checked the products and found in good/working condition. If
                                any problem with this order / If it was found false order at a later date, I undertake
                                to repay unconditionally, the total value of the order to Country Oven / Country Oven
                            </p>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            My (recipient) Message To
                            <asp:Label ID="lblCustomerName" runat="server"></asp:Label>
                            :
                            <br />
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            My (recipient) suggestions and Comments to Country Oven :
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="left">
                            SIGNATURE :<br /><br />
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">
                            NAME :
                        </td>
                        <td align="left" colspan="1">
                            Delivered by :
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4"><br /></td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">
                            Phone :
                        </td>
                        <td align="left" colspan="1">
                            Date/Time :
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4"><br /><br /></td>
                    </tr>
                </table>
            </div>
        </form>
    </body>
</html>
