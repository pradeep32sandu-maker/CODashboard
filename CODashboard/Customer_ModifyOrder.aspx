<%@ Page Title="Customer_ModifyOrder" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Customer_ModifyOrder.aspx.cs" Inherits="CODashboard.Customer_ModifyOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 53%;
        }

        .auto-style2 {
            width: 49%;
        }

        .auto-style3 {
            width: 48%;
            color:#21568c;
        }

        .auto-style4 {
            width: 22px;
        }
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 100%; padding-top: 30px; font-family:Verdana;" align="center">
        <p align="center">
            <asp:Label ID="lblModifyOrder" Font-Size="20px" align="center" runat="server"
                Text="Modify Order"></asp:Label>
        </p>
        <table width="70%" style="color:#2e2e2e;">
            <tr>
                <td width="35%" align="center" valign="top">
                    <fieldset>
                        <legend style="margin-bottom:0px;color:#004a80; font-weight:600;">Customer Information</legend>
                        <table width="100%" align="left">
                            <tr>
                                <td colspan="2"></td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c;padding:10px;">Customer First Name
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustfirstName" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c;padding:10px;">Customer Last Name
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustlastName" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Email
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustEMail" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Phone
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustphone" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Mobile
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustMobileno" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Fax
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustFax" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right; color:#21568c;padding:10px;">Customer Address1
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustAddress1" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Address2
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustAddress2" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Country
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustCountry" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer State
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustState" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer City
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustCity" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Customer Zip
                                </td>
                                <td width="2%">:
                                </td>
                                <td width="43%">
                                    <asp:Label ID="lblCustZip" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="55%" style="text-align:right;color:#21568c; padding:10px;">Comments
                                </td>
                                <td width="2%">:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCustomerComments" runat="server" TextMode="MultiLine" Height="32px"></asp:TextBox>
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </td>
                <td width="35%" align="center">
                    <fieldset>
                        <legend style="margin-bottom:0px;color:#004a80;font-weight:600;">Recipient Information</legend>
                        <table width="100%">
                            <tr>
                                <td colspan="2"></td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient First Name
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left" style="padding-right:35px;">
                                    <asp:TextBox ID="txtRecipientFirstName" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Last Name
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientLastName" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Email
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientEmail" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Phone No
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientPhoneNo" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Mobile No
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientMobileNo" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Address1
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientAddress1" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Address2
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientAddress2" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient LandMark
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientLAndMark" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient City
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientCity" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient State
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientState" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Country
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientCountry" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Recipient Zip
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtRecipientZip" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="auto-style3">Delivery Date
                                </td>
                                <td class="auto-style4">:
                                </td>
                                <td width="43%" align="left">
                                    <asp:TextBox ID="txtDeliveryDate" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <br />
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Literal ID="litorderproduct" runat="server"></asp:Literal>
                </td>
                <td align="left">
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:Panel ID="panel1" runat="server">
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btnmodify" runat="server" Text="Update" class="style1" OnClick="btnmodify_Click" /> &nbsp;
                    <asp:Button ID="btnrcancel" runat="server" Text="Cancel" class="style1" OnClick="btnrcancel_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
