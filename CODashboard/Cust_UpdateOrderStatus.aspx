<%@ Page Title="Cust_UpdateOrderStatus" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Cust_UpdateOrderStatus.aspx.cs" Inherits="CODashboard.Cust_UpdateOrderStatus" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 107px;
            margin-bottom: 8px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager runat="Server" ID="ScriptManager1" />
    <div id="header-div">
        <div id="logo-div">
        </div>
        <div class="cleardiv">
        </div>
        <div style="font-family: Verdana; width: 100%; padding-top: 10px;" align="center">

            <fieldset style="width: 70%;">
                <legend style="margin-bottom: 0px; color: #004a80; font-size: 16px; font-weight: 100;">Update Order Status</legend>
                <table cellpadding="0" cellspacing="0" width="80%">

                    <tr>
                        <td colspan="4" align="center">
                            <span class="mandatory" style="color: red;">*</span>This information has to be submitted after Delivery of the gift product
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="100%" style="border-color: #ffffff; font-family: Verdana; margin-top: 10px;" border="1">
                                <tr>
                                    <td>
                                        <div>
                                            <table width="100%">
                                                <tr>
                                                    <td width="25%"></td>
                                                    <td width="25%"></td>
                                                    <td width="25%"></td>
                                                    <td width="25%"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-size: 14px; color: #f00">DELIVERY DETAILS
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4">
                                                        <br />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">Order No :
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lblOrderId" runat="server"></asp:Label>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">OrderStatus :
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lblOrderstatus" runat="server"></asp:Label>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">Delivery Status :
                                                    </td>
                                                    <td align="left">
                                                        <asp:DropDownList ID="ddlOrderStatus" runat="server" AutoPostBack="True" Height="30px" Width="220px" OnSelectedIndexChanged="ddlOrderStatus_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                                <tr id="trRefund" runat="server" visible="false">
                                                    <td></td>
                                                    <td align="right" style="font-weight: bold; color: Red;">Refund Reason Type :
                                                    </td>
                                                    <td align="left" style="font-weight: bold" class="auto-style3">
                                                        <asp:DropDownList ID="ddlRefundReasonType" runat="server" Visible="false" Height="30px" Width="220px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblrefundType" runat="server" ForeColor="Red"></asp:Label></td>
                                                </tr>
                                                <tr id="trCOwalletRefund" runat="server" visible="false">
                                                    <td></td>
                                                    <td align="right" style="font-weight: bold; color: Red;">Refund Amount :
                                                    </td>
                                                    <td align="left" style="font-weight: bold" class="auto-style3">
                                                        <asp:TextBox ID="txtWalletAmount" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="reqDepositedAmount" runat="server" Display="Dynamic" ErrorMessage="Please Enter Amount" ControlToValidate="txtWalletAmount" CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator runat="server" ID="rexNumber" Display="Dynamic" ControlToValidate="txtWalletAmount" ValidationExpression="^[1-9]\d*(\.\d+)?$" ErrorMessage="Please Enter Numerical Number" CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblWalletRefund" runat="server" ForeColor="Red"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">Delivery Date (if any) :
                                                    </td>
                                                    <td align="left" colspan="2">
                                                        <asp:TextBox ID="txtDeliveryDate" runat="server" CssClass="txtfield"></asp:TextBox>
                                                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                                                            AlternateText="Click here to display Calender" />
                                                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                                                            TargetControlID="txtDeliveryDate">
                                                        </cc1:CalendarExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">Recipient's  Name :
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="txtfield"></asp:TextBox>
                                                    </td>
                                                    <td></td>
                                                </tr>

                                                <tr>
                                                    <td colspan="2" align="right" style="color: #21568c;" valign="top">Comment/Reason :
                                                    </td>
                                                    <td colspan="2" align="left">
                                                        <asp:TextBox ID="txtRecipientmsg" runat="server" TextMode="MultiLine" CssClass="txtfield"
                                                            Width="300px" Height="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr style="display: none;">
                                                    <td></td>
                                                    <td align="right" style="color: #21568c;">Remarks :
                                                    </td>
                                                    <td align="left">
                                                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" MaxLength="100"
                                                            CssClass="txtfield" Width="200" Height="50px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="LoginUserValidationGroup" Text="Submit" class="style1" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" class="style1" OnClick="btnClear_Click" />
                        </td>
                    </tr>
                    <tr align="center">
                        <td colspan="4">
                            <asp:Label ID="lblMsg" ForeColor="Red" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>

            </fieldset>
        </div>
    </div>
</asp:Content>
