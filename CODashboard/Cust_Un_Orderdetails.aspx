<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="Cust_Un_Orderdetails.aspx.cs" Inherits="CODashboard.Cust_Un_Orderdetails" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Customer Order Details</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-family: Verdana; font-size: 13px;">
       <%-- <table style="background-color: #e3dbfa;background-image: url(Images/dotbg.gif); border: solid;">--%>
        <table border="1" style="font-family: Verdana; font-size: 13px;background-color:#d5d5d5;background-image: url(Images/dotbg.gif);">
             <tr style="background-color:#004a80;">
                    <td colspan="4" style="font-family: Verdana; color: white; font-size: 13px; font-weight: bold; text-align: center">
                        <b> Customer  Order Details</b>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="left">SerialNo :
                    <asp:Label ID="lblSerialNo" runat="server"></asp:Label>
                    </td>
                </tr>
            <tr>
                <td colspan="2" valign="top" align="left">
                     order no :<asp:label id="lblorderid" runat="server"></asp:label>
                    <br />
                    <b>Trying Date :</b> <asp:Label ID="lblRecivedDate" runat="server"></asp:Label>
                    <br />
                    <b>Trying Time :</b><asp:Label ID="lblRecivedTime" runat="server"></asp:Label>
                   
                </td>
                <td colspan="2" valign="top" align="left">
                     Expected Delivery Date :<asp:Label ID="lblDeliveryDate" runat="server"></asp:Label>
                    <br />
                   Expected Delivery Time :<asp:Label ID="lblDeliveryTime" runat="server"></asp:Label>
                    
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center" style="font-weight: bold">
                    CUSTOMER INFORMATION
                </td>
                <td colspan="2" align="center" style="font-weight: bold">
                    RECIPIENT INFORMATION
                </td>
            </tr>
            <tr>
                <td colspan="2" valign="top" align="center">
                    <table style="font-family: Verdana; font-size: 13px;">
                        <tr>
                            <td align="right">
                                Sender Name :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCustomerName" runat="server"></asp:Label>&nbsp;<asp:Label ID="lblstar"
                                    Visible="false" Text="*" Style="color: Red; font-weight: bold;" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                City :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCustCity" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                State :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCustSate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Country :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCustCountry" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                E-Mail :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblEmail" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                IP Address :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblIPAddress" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                PhoneNo :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblPhone" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Mobile No :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td colspan="2" valign="top" align="center">
                    <table style="font-family: Verdana; font-size: 13px;">
                        <tr>
                            <td align="right">
                                RecipientName :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblRecipientName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Address1 :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblAddress1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Address2 :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblAddress2" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Landmark :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblLandMark" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                City :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCity" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                State :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblState" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Country :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCountry" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                PhoneNo :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblPhoneNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                MobileNo :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblRecipientMobileNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Zip Code :
                            </td>
                            <td align="left">
                                <asp:Label ID="lblrecipientzipcode" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center" style="font-weight: bold">
                    PRODUCT DESCRIPTION
                </td>
            </tr>
            <tr>
                <td colspan="4" valign="top">
                    <asp:Literal ID="litProductDescription" runat="server"></asp:Literal>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="right">
                    Shipping :<asp:Label ID="lblShippingrate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="right">
                    DeliveryTiming Charges :
                    <asp:Label ID="lbltimmingCharges" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="right">
                    Total amount :<asp:Label ID="lblTotalAmmount" runat="server"></asp:Label>
                </td>
            </tr>
            
        </table>
    </div>
    </form>
</body>
</html>
