<%@ Page Title="Cust_orderdetails" Language="C#" AutoEventWireup="true" CodeBehind="Cust_orderdetails.aspx.cs" Inherits="CODashboard.Cust_orderdetails" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Customer Orderdetails</title>
    <style type="text/css">
        .auto-style1 {
            width: 49%;
        }

        .auto-style2 {
            width: 92px;
        }

        .auto-style3 {
            width: 106px;
        }

        .auto-style4 {
            width: 153px;
        }
    </style>
</head>
<body marginheight="0" topmargin="0" marginwidth="0" leftmargin="0">
    <table cellspacing="0" border="0" cellpadding="0"
        width="100%">
        <tr>
            <td>
                <table cellspacing="0" width="100%" cellpadding="0">
                    <tr>
                        <td valign="top">
                            <table cellspacing="0" width="100%" cellpadding="0">
                                <tr>
                                    <td valign="top">
                                        <table cellspacing="0" align="center" width="800" cellpadding="0" style="border-bottom: 2px  solid #000;">
                                            <tr>
                                                <td width="125" align="center" class="header-text" style="color: #000; font-family: Verdana; font-size: 15px; text-transform: uppercase; padding: 10px 10px; font-weight: bold;">
                                                    <img src="https://www.countryoven.com/images/COFinalLogo-02.jpg" width="100" height="50" />
                                                </td>
                                                <td width="673" class="header-text" style="color: #000; font-family: Verdana; font-size: 15px; text-transform: uppercase; padding: 10px 10px 0px 100px; font-weight: bold;">
                                                    <asp:Label ID="lblAssociate" runat="server"></asp:Label>
                                                    &nbsp; Order Details
                                                </td>

                                                <td id="CODTEXT" runat="server" visible="false">
                                                    <img src="/dashboard/images/casondelivery.jpg" alt="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" width="100%" cellpadding="0">
                    <tr>
                        <td valign="top">
                            <table cellspacing="0" align="center" width="800" cellpadding="0" style="margin-bottom: 20px;">
                                <tr>
                                    <td class="main-title" style="padding: 10px 10px; font-size: 15px; font-family: Georgia;">
                                        <table border="0" cellspacing="0" style="width: 404px">
                                            <tr>
                                                <td class="auto-style3">Order History :
                                                </td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style3">Invoice No :
                                                </td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblSerialno" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style3">Order No:
                                                </td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderId" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style3">Transaction No :
                                                </td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblTransaction" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style3">Payment Mode :
                                                </td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblGateway" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="main-title" align="right" style="font-size: 15px; font-family: Georgia; text-align: right;">
                                        <table width="350" border="0" align="right" cellspacing="0">
                                            <tr>
                                                <td align="right" class="auto-style4">Delivery Date :
                                                </td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblDeliveryDate" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" class="auto-style4">Delivery Timing :
                                                </td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblDeliveryTime" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" class="auto-style4">Recevied Date :
                                                </td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderDate" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" class="auto-style4">Delivery Status :
                                                </td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderSatus" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="0" border="0" align="center" cellpadding="0" width="800">
                    <tr>
                        <td>
                            <!-- content -->
                            <table cellspacing="0" border="0" cellpadding="0" width="800">
                                <tr>
                                    <td valign="top" width="40%">
                                        <table width="100%" border="0" cellspacing="0" style="padding: 10px 10px; font-size: 15px; font-family: Georgia; text-align: left;">
                                            <tr>
                                                <td colspan="2" align="center">SENDER INFORMATION
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">Name :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCustomerName" runat="server"></asp:Label>&nbsp;<asp:Label ID="lblstar"
                                                        Visible="false" Text="*" Style="color: Red; font-weight: bold;" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">City :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCustCity" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">State :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCustSate" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">Country :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCustCountry" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">E-Mail :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">IP Address :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblIPAddress" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">PhoneNo :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblPhone" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">Mobile No :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" width="75%">
                                        <table width="100%" border="0" cellspacing="0" style="padding: 10px 10px; font-size: 15px; font-family: Georgia; text-align: left;">
                                            <tr>
                                                <td colspan="2" align="center">RECIPIENT INFORMATION
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="41%" align="right" style="padding-right: 20px;">Recipient Name :
                                                </td>
                                                <td width="59%">
                                                    <asp:Label ID="lblRecipientName" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Address :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblAddress1" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Landmark :
                                                </td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblLandMark" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">City :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label
                                                    ID="lblCity" runat="server"></asp:Label></span>
                                                </td>
                                                <td>State :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label
                                                    ID="lblState" runat="server"></asp:Label></span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Country :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblRecipientCountry" runat="server"></asp:Label></span>
                                                </td>
                                                <td>Zip Code :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblrecipientzipcode" runat="server"></asp:Label></span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right">Phone No :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px; padding-right: 15px;"><asp:Label ID="lblPhoneNo" runat="server"></asp:Label></span>
                                                </td>
                                                <td>Mobile No :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;">
                                                    <asp:Label ID="lblRecipientMobileNo" runat="server"></asp:Label></span>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <!--  / content -->
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="center">
                <table cellspacing="0" width="100%" cellpadding="0">
                    <tr>
                        <td valign="center">
                            <!-- footer -->
                            <asp:Literal ID="litProductDescription" runat="server"></asp:Literal>
                            <!-- / end footer -->
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="75%" align="center" valign="top">
                <table bordercolor="#000000" border="1" width='800' style="color: #000; font-family: Verdana; font-size: 12px; margin-top: 5px; font-weight: bold; border: 1px solid #000; text-align: left;">
                    <tr>
                        <td colspan="2" class="auto-style1">
                        <b>Free Gifting Card Message:</b><asp:Label ID="lblGiftingMsg" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>
                        <td align="right" style="padding-right: 20px;">Discount Amount (-) :
                            <asp:Label ID="lblDisc" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1">&nbsp;
                        </td>
                        <td align="right" style="padding-right: 20px;">Shipping Charges (+) :<asp:Label ID="lblShippingrate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>
                        <td align="right" style="padding-right: 20px;">DeliveryTiming Charges (+) :
                            <asp:Label ID="lbltimmingCharges" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>
                        <td align="right" style="padding-right: 20px;">From Wallet Cash (-) :<asp:Label ID="lblUsedWallet" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>
                        <td align="right" style="padding-right: 20px;">Paid Amount :<asp:Label ID="lblTotalAmmount" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1">
                            <span style="padding-bottom: 8px;">Updated By :<asp:Label ID="lblUpdatedby" runat="server"></asp:Label></span><span
                                style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span>
                        </td>
                        <td>
                            <span style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1">Last Updated On :<asp:Label ID="lbllastUpdated" runat="server"></asp:Label>
                        </td>
                        <td>&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table>
                    <tr>
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                </table>


            </td>
            <td></td>
        </tr>
    </table>
</body>
</html>
