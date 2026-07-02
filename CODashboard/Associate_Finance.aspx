<%@ Page Title="Associate finance" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Associate_Finance.aspx.cs" Inherits="CODashboard.Associate_Finance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
            margin-bottom: 8px;
            font-size: 12px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%--<asp:ScriptManager ID="scriptmngr" runat="server">
    </asp:ScriptManager>--%>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center">
        <fieldset style="color: #000099; width: 550px">
            <legend style="color: #21568c;"><b>SEARCH CRITERIA</b></legend>
            <table align="center">
                <tr>
                    <td align="right" style="color: #003399">
                        <b>StartDate :</b>
                    </td>
                    <td align="left">

                        <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                    <td align="left" style="font-size: x-small">
                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />
                        &nbsp; {MM/DD/YYYY}
                   
                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <br />

                    </td>

                </tr>
                <tr>
                    <td align="right" style="color: #003399">
                        <b>EndDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtEndDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtEndDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />

                    </td>
                    <td align="left" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;" />&nbsp; {MM/DD/YYYY}
                        <cc1:CalendarExtender
                            ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>

                    </td>
                </tr>
            </table>
            <table style="margin-top: 15px;">
                <tr>
                    <td align="Right" style="color: #003399; width: 35%">
                        <b>Search Based on</b>
                    </td>
                    <td align="left" style="color: Red">
                        <asp:RadioButton ID="rdbtnDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" Checked="True" />
                        <asp:RadioButton ID="rdbtnRecivedDate" runat="server" Text="Received Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="padding-left: 100px;">
                        <asp:Button ID="btnSummary" runat="server" Text="Summary" class="style1" OnClick="btnSummary_Click" ValidationGroup="associatefinanace" />
                        &nbsp;
                         <asp:Button ID="btnSearch" runat="server" Text="Search Orders" class="style1" OnClick="btnSearch_Click" ValidationGroup="associatefinanace" />
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="associateorders" runat="server">
        <table width="700px" align="center" style="color: #003399">
            <tr>
                <td width="250px">
                    <b>Search Based On : &nbsp;<asp:Label ID="lblSearchBased" runat="server" ForeColor="Red"></asp:Label></b>
                </td>
                <td width="250px" align="center">
                    <b>Number Of Order : &nbsp;<asp:Label ID="lblTotalOrders" runat="server" ForeColor="Red"></asp:Label></b>
                </td>
                <td width="200px" align="center">
                    <b>Total Amount : &nbsp;<asp:Label ID="lblTotalAmount" runat="server" ForeColor="Red"></asp:Label></b>
                </td>
            </tr>
        </table>
    </div>
    <div id="divSearchOrder" runat="server" visible="false" align="center" style="padding-top: 15px;">

        <asp:GridView ID="grdvSearchOrders" runat="server" Width="90%" CellPadding="4" Font-Size="12px" Font-Names="verdana"
            GridLines="None" AutoGenerateColumns="False" AllowPaging="false" OnRowDataBound="parent" PageSize="10"
            OnPageIndexChanging="grdvSearchOrders_PageIndexChanging1">
            <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="30px" BorderWidth="1px" BorderColor="#012C5F" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
            <Columns>
                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-HorizontalAlign="Left">
                    <ItemTemplate>
                        <%# DataBinder.Eval(Container, "DataItem.sno") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField HeaderText="City" DataField="RecipientCityName" HeaderStyle-HorizontalAlign="Left" />
                <asp:BoundField HeaderText="Received Date" DataField="OrderDate" HeaderStyle-HorizontalAlign="Left" />
                <asp:BoundField HeaderText="Delivery Date" DataField="DeliveryDate" HeaderStyle-HorizontalAlign="Left" />
                <asp:TemplateField HeaderStyle-HorizontalAlign="Left">
                    <HeaderTemplate>
                        <table>
                            <tr>
                                <td style="width: 100px;" align="left">
                                    <b><font size="2">SKU Code</font></b>
                                </td>
                                <td style="width: 80px;" align="left">
                                    <b><font size="2">Price</font></b>
                                </td>
                                <td style="width: 70px;" align="left">
                                    <b><font size="2">Qty</font></b>
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <table>
                            <tr>
                                <td>
                                    <asp:DataList ID="dl1" runat="server" RepeatDirection="vertical">
                                        <ItemTemplate>
                                            <table style="text-align: left">
                                                <tr style="text-align: left">
                                                    <td style="text-align: left; width: 95px;">

                                                        <%#DataBinder.Eval(Container.DataItem,"ProductId") %>
                                                    </td>
                                                    <td style="text-align: left; width: 70px;">₹&nbsp<%#DataBinder.Eval(Container.DataItem, "Price") %></td>
                                                    <td style="padding-left: 20px; text-align: left;">
                                                        <%#DataBinder.Eval(Container.DataItem, "Quantity") %>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delivery Charge" HeaderStyle-HorizontalAlign="Left">
                    <ItemStyle ForeColor="Red" HorizontalAlign="Left" Font-Size="11px" />
                    <ItemTemplate>
                        ₹&nbsp<%#DataBinder.Eval(Container.DataItem, "DeliveryTimingRate") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Status" DataField="OrderStatus" HeaderStyle-HorizontalAlign="Left" />
            </Columns>
        </asp:GridView>
    </div>
    <div id="divSummary" runat="server" visible="false" align="center">
        <asp:GridView ID="grdvSummary" runat="server" Width="90%" CellPadding="4" ForeColor="Black"
            GridLines="None" AutoGenerateColumns="False" AllowPaging="True" PageSize="10"
            ShowFooter="True">
            <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="30px" BorderWidth="1px" BorderColor="#012C5F" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
            <Columns>
                <asp:BoundField HeaderText="Associate Name" DataField="AssociateName" HeaderStyle-Font-Size="Small" HeaderStyle-HorizontalAlign="left" />
                <asp:BoundField HeaderText="Location" DataField="RecipientCityName" HeaderStyle-HorizontalAlign="left"
                    HeaderStyle-Font-Size="Small" />
                <asp:BoundField HeaderText="No Of Orders" DataField="Orders" HeaderStyle-HorizontalAlign="left"
                    HeaderStyle-Font-Size="Small" />
                <asp:BoundField HeaderText="Order Amount" DataField="Totalamount" HeaderStyle-Font-Size="Small"
                    HeaderStyle-HorizontalAlign="left" />
                <asp:BoundField HeaderText="Shipping Amount" DataField="ShippingCost" HeaderStyle-Font-Size="Small"
                    HeaderStyle-HorizontalAlign="left" />
                <asp:BoundField HeaderText="DeliveryTimingRate" DataField="DeliveryTimingRate" HeaderStyle-Font-Size="Small"
                    HeaderStyle-HorizontalAlign="left" />
            </Columns>
            <PagerStyle ForeColor="White" HorizontalAlign="Center" />
        </asp:GridView>
    </div>
    <div id="totals" runat="server" style="clear: both; margin-left: 170px;">
        <div style="float: left; margin-left: 43px; text-align: left; width: 165px;">
            <asp:Label ID="lbltotal" runat="server" Text="Total" ForeColor="Red" Font-Bold="true"
                Visible="false" Font-Size="12px"></asp:Label>
        </div>
        <div style="float: left; text-align: center; width: 80px;">
            <asp:Label ID="lblorders" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="12px"></asp:Label>
        </div>
        <div style="float: left; text-align: center; width: 123px;">
            <asp:Label ID="ttlamnt" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="12px"></asp:Label>
        </div>
        <div style="float: left; text-align: left; text-align: center; width: 113px;">
            <asp:Label ID="ttlshpngamnt" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="12px"></asp:Label>
        </div>
        <div style="float: left; text-align: left; text-align: center; width: 130px;">
            <asp:Label ID="lbldeltimingrate" runat="server" Font-Bold="true" ForeColor="Red"
                Font-Size="12px"></asp:Label>
        </div>
    </div>
</asp:Content>
