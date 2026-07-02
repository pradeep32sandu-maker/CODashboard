<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="WalletRefund.aspx.cs" Inherits="CODashboard.WalletRefund" %>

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
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageCoWallet" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Refund Convert To Wallet Amount"></asp:Label>
        </p>
        <p align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label>
        </p>

        <table align="center" style="" id="AddCoWallet" runat="server">
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lablInvoice" runat="server" Text="Enter Invoice/Order No :"></asp:Label><br />

                </td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtInvoice" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Invoice No"
                        ControlToValidate="txtInvoice" ForeColor="red" Display="Dynamic" ValidationGroup="SearchOrder"></asp:RequiredFieldValidator>
                    <asp:Button ID="btnSearch" class="style1" runat="server" Text="Search" ValidationGroup="SearchOrder" OnClick="btnSearch_Click" />
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <asp:Label ID="lblCustomer" runat="server" Text="Customer Name :"></asp:Label></td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtCustomerFullName" runat="server" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <asp:Label ID="lblEmail" runat="server" Text="E-Mail ID :"></asp:Label>
                </td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtEmail" runat="server" ReadOnly="true"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Sorry! Search anotner Order"
                        ControlToValidate="txtEmail" ForeColor="red" Display="Dynamic" ValidationGroup="AddWallet"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <asp:Label ID="lblMobile" runat="server" Text="Mobile No :"></asp:Label>
                </td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtMobile" runat="server" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <asp:Label ID="lblExistingWallte" runat="server" Text="Present Wallet Amount :"></asp:Label>
                </td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtExistingWallte" runat="server" Height="20px" Width="80px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <asp:Label ID="lblDepositType" runat="server" Text="Type of Deposit :"></asp:Label>
                </td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtDepositType" runat="server" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong><span style="color: red">*</span></strong>
                    <asp:Label ID="lblAmout" runat="server" Text="Deposite Amount :"></asp:Label>
                    <br />
                </td>
                <td style="text-align: left">

                    <asp:TextBox ID="txtDeposit" runat="server" placeholder="0.00" Height="20px" Width="80px"></asp:TextBox>

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Please Enter Amount" ControlToValidate="txtDeposit" CssClass="failureNotification" ValidationGroup="AddWallet"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ValidationGroup="AddWallet" Display="Dynamic" ControlToValidate="txtDeposit" ValidationExpression="^[1-9]\d*(\.\d+)?$" ErrorMessage="Please Enter Numerical Number" CssClass="failureNotification" />
                    <br />

                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <strong><span style="color: red">*</span></strong>
                    <asp:Label ID="lblReson" runat="server" Text="Reason :"></asp:Label>
                </td>
                <td style="text-align: left">
                    <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ValidationGroup="AddWallet" ErrorMessage="Please Enter Reason" ControlToValidate="txtReason" CssClass="failureNotification"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="center" style="padding-right: 57px;" colspan="2">
                    <asp:Button ID="btnAdd" class="style1" runat="server" Text="Add Amount" ValidationGroup="AddWallet" OnClick="btnAdd_Click" />
                    &nbsp;&nbsp;
                    <asp:Button ID="btncancel" class="style1" runat="server" Text="Cancel" CausesValidation="false" OnClick="btncancel_Click" />
                </td>
            </tr>
        </table>
        </p>

        <br />
        <div id="orders" style="clear: both; width: 75%; text-align: center; padding: 10px 0px 0px 35px; margin: 0 auto;">
            <asp:GridView ID="GVOrders" runat="server" Width="1000px" AllowSorting="false" AutoGenerateColumns="False" GridLines="Both" RowStyle-BorderColor="#9CB1CE"
                BorderWidth="0px" CellPadding="4" BorderStyle="Ridge" CellSpacing="0" Font-Size="14px"
                Font-Names="verdana">
                <RowStyle BackColor="#eaeff7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderColor="#9CB1CE" />
                <FooterStyle BackColor="#012c5f" Font-Bold="True" ForeColor="#ffffff" />
                <Columns>
                    <asp:TemplateField HeaderText="Customer Details">
                        <ItemTemplate>

                            <p>
                                <b>Customer ID:</b>
                                <asp:Label ID="LabelCustId" runat="server" Text='<%# Bind("Customerid") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Email Id:</b>
                                <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("CustomerEmail") %>'></asp:Label>
                            </p>

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="150px" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="OrderID" DataField="OrderID" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />

                    <asp:BoundField HeaderText="Wallet Amount" DataField="Wallet" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                    <asp:BoundField HeaderText="Type of Deposite" DataField="TypeofDeposite" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                    <asp:BoundField HeaderText="Updated By" DataField="UpdatedBy" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                    <asp:BoundField HeaderText="updatedDate" DataField="updatedDate" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                    <asp:BoundField HeaderText="Reason" DataField="Reason" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />

                    <%-- <asp:BoundField HeaderText="Shipping Amount" DataField="ShippingCost" HeaderStyle-Font-Size="Small"
                    HeaderStyle-HorizontalAlign="Center" />
                <asp:BoundField HeaderText="DeliveryTimingRate" DataField="DeliveryTimingRate" HeaderStyle-Font-Size="Small"
                    HeaderStyle-HorizontalAlign="Center" />--%>
                </Columns>
                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Right" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>

