<%@ Page Title="Vendor Invoice" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="VendorInvoice.aspx.cs" Inherits="CODashboard.VendorInvoice" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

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
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <br />
    <p align="center">
        <asp:Label ID="lblVendorInvoice" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
            Text="Vendor Invoice"></asp:Label>
    </p>
     <div align="center">
        <fieldset style="width: 550px;">
            <legend style="color: #21568c;"><b>SEARCH CRITERIA</b></legend>
            <table align="center">
                <tr>
                    <td colspan="4" style="font-family: Verdana; padding-bottom: 15px; font-size:11px; text-align:center;">
                        <span>
                            <asp:Label ID="lblMand" runat="server" Text="*" ForeColor="Red"></asp:Label></span>End
                        Date should be Greater than the Start Date.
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
                            AlternateText="Click here to display Calender" />{MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <br />
                        <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regexpName" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>EndDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    </td>
                    <td valign="top" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />{MM/DD/YYYY}<cc1:CalendarExtender
                                ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                                TargetControlID="txtEndDate">
                            </cc1:CalendarExtender>
                        <br />
                        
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
                    <td style="color: #21568c; text-align: right; width: 144px;">
                        <b>Vendor / Brand :</b>
                    </td>
                    <td style="color: #003399; text-align: left;">
                        <asp:DropDownList ID="ddlBrands" runat="server" Width="220px" Height="33px">
                        </asp:DropDownList>
                        <asp:Label runat="server" ID="lblassociate" Text="" Visible="false" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnInvoice" runat="server" Text="Get Invoice" class="style1" OnClick="btnInvoice_Click" />
                    </td>
                </tr>
            </table>
        </fieldset>

        <br />
        <asp:Button ID="btnExport" runat="server" Text="Export to Excel" Height="33px" OnClick="btnExport_Click" class="style1" />
        <p style="padding-top: 20px; margin: 0px;">
            <asp:Label ID="Label4" runat="server" Font-Bold="true" ForeColor="Red" Visible="false" Font-Size="14px" Text="Total Payable Amount : "></asp:Label>
            <asp:Label ID="lblttlamnt" runat="server" Font-Size="14px" Font-Bold="true" ForeColor="MidnightBlue" Visible="false"></asp:Label>
        </p>
        <br />
        <div id="invoicegrdvw" style="width: 85%; margin: 0 auto; padding-top: 10px; color: #21568c;">
            <asp:GridView ID="gvOrdersInvoice" runat="server" Width="100%" CellPadding="4" GridLines="None" ShowFooter="true"
                OnRowDataBound="gvOrdersInvoice_RowDataBound" AutoGenerateColumns="False">

                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="30px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="30px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                <Columns>
                    <asp:BoundField DataField="OrderId" HeaderText="Order ID" ItemStyle-Height="40px">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="productid" HeaderText="ProductId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="productname" HeaderText="Product Name" ItemStyle-Width="150">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SubCategoryId" HeaderText="SubCategoryId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Price" HeaderText="Web Price">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="ProcuctPercentage" HeaderText="Percentage">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:TemplateField HeaderText="Vendor Paying Price">
                        <ItemTemplate>
                            <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("PayingPrice") %>' />
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lblTotalPrice" runat="server" />
                        </FooterTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                </Columns>
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
               <FooterStyle BackColor="#012c5f" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
            </asp:GridView>
            <br />
            <br />
        </div>
    </div>

</asp:Content>

