<%@ Page Title="CUstomerCare_Main.aspx" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="CUstomerCare_Main.aspx.cs" Inherits="CODashboard.CUstomerCare_Main" %>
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
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 10px;">
        <fieldset style="width: 550px;">
            <legend style="color: #21568c;"><b>SEARCH CRITERIA</b></legend>
            <table align="center">
              <%--  <tr>
                    <td colspan="4" align="center">
                        <b>Select your criteria for orders</b>
                        <br />
                        <br />
                    </td>
                </tr>--%>
                <tr>
                    <td colspan="4" style="font-family: Verdana; padding-bottom: 15px; font-size:11px; text-align:center;">
                        <span>
                            <asp:Label ID="lblMand" runat="server" Text="*" ForeColor="Red"></asp:Label></span>
                        End Date should be Greater than the Start Date.
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>StartDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" /> &nbsp; {MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regexpName" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>EndDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" /> &nbsp; {MM/DD/YYYY}
                        <cc1:CalendarExtender  ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                                TargetControlID="txtEndDate">
                            </cc1:CalendarExtender>
                        <%--<asp:CompareValidator ID="cmpDate" runat="server" 
                            ControlToValidate="txtEndDate" ControlToCompare="txtStartDate" 
                            Operator="GreaterThanEqual" Display="Dynamic" 
                            ErrorMessage="End Date should be greater than equal to Start Date" Type="Date"></asp:CompareValidator>--%>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEndDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="End Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtEndDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c; padding-left:20px;" align="right">
                        <b>Search Based on</b>
                    </td>
                    <td style="color: Red">
                        <asp:RadioButton ID="rdoDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" />
                        <asp:RadioButton ID="rdoRecivedDate" runat="server" Text="Receive Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>Keyword :</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtKeyWord" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>Associate :</b>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAssociate" runat="server" Height="30px" Width="220px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnSearchOrders" runat="server" Text="Search Orders" class="style1" OnClick="btnSearchOrders_Click" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div>
    </div>
</asp:Content>
