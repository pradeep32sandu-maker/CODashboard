<%@ Page Title="OrdersView" Language="C#" AutoEventWireup="true" CodeBehind="OrdersView.aspx.cs" Inherits="CODashboard.OrdersView" %>
<html xmlns="http://www.w3.org/1999/xhtml">
   <head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 56%;
        }

        .auto-style2 {
            width: 68px;
        }
    </style>
</head>
<body marginheight="0" topmargin="0" marginwidth="0" leftmargin="0">
    <table cellspacing="0" border="0" cellpadding="0" width="100%">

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
                                                    CountryOven - Acknowledgement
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
                                                <td width="154">Order No:</td>
                                                <td width="192" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderId" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Delivery Date :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; font-weight: bold;">
                                                    <asp:Label ID="lblDeliveryDate" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Timing Delivery :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; font-weight: bold;">
                                                    <asp:Label ID="lblDeliveryTime" runat="server"></asp:Label></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td class="main-title" align="right" style="font-size: 15px; font-family: Georgia; text-align: right;">
                                        <table width="350" border="0" align="right" cellspacing="0">
                                            <tr>
                                                <td width="204" align="right">Invoice No :</td>
                                                <td width="142" align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblSerialno" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="right">Recevied Date :</td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderDate" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="right">Delivery Status :</td>
                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblOrderSatus" runat="server"></asp:Label></td>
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
                                                <td colspan="2" align="center">SENDER INFORMATION</td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">Name :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblSenderName" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">City :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCity" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">State :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblState" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style2">Country :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 13px;">
                                                    <asp:Label ID="lblCountry" runat="server"></asp:Label></td>
                                            </tr>
                                        </table>

                                    </td>
                                    <td valign="top" width="75%">
                                        <table width="100%" border="0" cellspacing="0" style="padding: 10px 10px; font-size: 15px; font-family: Georgia; text-align: left;">
                                            <tr>
                                                <td colspan="2" align="center">RECIPIENT INFORMATION</td>
                                            </tr>
                                            <tr>
                                                <td width="41%" align="right" style="padding-right: 20px;">Recipient Name :</td>
                                                <td width="59%">
                                                    <asp:Label ID="lblRecipientName" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Address :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblAddress1" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Landmark :</td>
                                                <td style="font-family: Arial, Helvetica, sans-serif; font-size: 14px;">
                                                    <asp:Label ID="lblLandMark" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">City :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblRecipientCity" runat="server"></asp:Label></span></td>
                                                <td>State :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblRecipientState" runat="server"></asp:Label></span></td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="padding-right: 20px;">Country :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblRecipientCountry" runat="server"></asp:Label></span></td>
                                                <td>Zip Code :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;"><asp:Label ID="lblZipcode" runat="server"></asp:Label></span></td>
                                            </tr>
                                            <tr>
                                                <td align="right">Phone No :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px; padding-right: 15px;"><asp:Label ID="lblRecipientPhoneNo" runat="server"></asp:Label></span></td>
                                                <td>Mobile No :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 14px; padding-left: 15px;">
                                                    <asp:Label ID="lblMobileNo" runat="server"></asp:Label></span></td>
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
            <td valign="top">
                <table cellspacing="0" width="100%" cellpadding="0">
                    <tr>
                        <td valign="top">
                            <!-- footer -->
                            <asp:Literal ID="litOrderProduct" runat="server"></asp:Literal>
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
                   
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="0" border="0" align="center" style="background: #fff;" cellpadding="0" width="800">


                    <tr>
                        <td>
                            <!-- content -->
                            <table cellspacing="0" border="0" cellpadding="0" width="800">
                                <tr>
                                    <td width="600" colspan="2" align="center" valign="top" class="article-title" style="padding: 20px 10px; font-family: Georgia; font-size: 20px; font-weight: bold;">DECLARATION
                                    </td>
                                </tr>
                                <tr>
                                    <td class="content-copy" valign="top" style="padding: 0 20px 20px; color: #000; font-size: 14px; font-family: Georgia; line-height: 20px;" colspan="2">I have received above mentioned product(s) as a Gift Item(s) through Country Oven. I checked the products and found in good/working condition. If any problem with this order / If it was found false order at a later date, I undertake to repay unconditionally, the total value of the order to Country Oven
                                    </td>
                                </tr>






                            </table>
                            <!--  / content -->
                        </td>
                    </tr>

                    <tr>
                    </tr>
                </table>

            </td>
        </tr>
        <tr>
            <td width="75%" align="center" valign="top">
                <table width="800" border="0" cellspacing="0" style="padding: 10px 10px; font-size: 15px; font-family: Georgia; text-align: left;">
                    <tr>
                        <td class="auto-style1">My Message To Sender :</td>
                        <td width="57%"></td>
                    </tr>
                    <tr>
                        <td class="auto-style1">&nbsp;</td>
                        <td style="font-family: Arial, Helvetica, sans-serif; font-size: 12px;">&nbsp;</td>
                    </tr>
                    <tr>
                        <td class="auto-style1">&nbsp;</td>
                        <td style="font-family: Arial, Helvetica, sans-serif; font-size: 12px;">&nbsp;</td>
                    </tr>
                    <tr>
                        <td class="auto-style1">My Suggestions and Comments to Country Oven :</td>
                        <td style="font-family: Arial, Helvetica, sans-serif; font-size: 12px;"></td>
                    </tr>
                    <tr>
                        <td colspan="2">&nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">&nbsp;</td>
                    </tr>
                    <tr>
                        <td class="auto-style1">SIGNATURE :</td>
                        <td style="font-family: Arial, Helvetica, sans-serif; font-size: 12px;"></td>
                    </tr>

                    <tr>
                        <td colspan="2">&nbsp;</td>
                    </tr>
                    <tr>
                        <td class="auto-style1"><span style="padding-bottom: 8px;">NAME :</span><span style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span></td>
                        <td>Delivered By :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span></td>
                    </tr>
                    <tr>
                        <td class="auto-style1">&nbsp;</td>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td class="auto-style1">Phone No :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span></td>
                        <td>Date/Time :<span style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;"></span></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>
