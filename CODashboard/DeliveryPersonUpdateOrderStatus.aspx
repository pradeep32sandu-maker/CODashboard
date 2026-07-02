<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="DeliveryPersonUpdateOrderStatus.aspx.cs" Inherits="CODashboard.DeliveryPersonUpdateOrderStatus" %>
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
                <legend style="margin-bottom:0px;color:#004a80; font-size:16px; font-weight:100;">Update Order Status</legend>
                <table cellpadding="0" cellspacing="0" width="80%">

                    <tr>
                        <td colspan="4" align="center">
                            <span class="mandatory" style="color:red;">*</span>This information has to be submitted after Delivery of the gift product
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="100%" style="border-color: #ffffff; font-family: Verdana; margin-top:10px;" border="1">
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
                                                    <td colspan="4" align="center">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-size:14px; color:#f00">DELIVERY DETAILS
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
                                                        <asp:DropDownList ID="ddlOrderStatus" runat="server" Height="30px" Width="220px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                               <%-- <tr>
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
                                                </tr>--%>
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
                                                    <td colspan="2" align="right" style="color: #21568c;" valign="top">Recipient Message (if any) :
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
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="style1" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Back" class="style1" OnClientClick="javascript:window.close();" />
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
