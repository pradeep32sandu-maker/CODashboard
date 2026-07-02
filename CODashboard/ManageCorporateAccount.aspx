<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCorporateAccount.aspx.cs" Inherits="CODashboard.ManageCorporateAccount" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 481px;
            padding-top: 20px;
            font-family: Verdana;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 90px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageCorporate" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Manage Corporate Account"></asp:Label>
        </p>
        <p align="center">
            <strong>
                <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label></strong>
        </p>
        <table align="center" style="padding-left: 30px; margin-top:25px; text-align: center; width: 70%;" id="manageCorporate" runat="server">
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblCustomerId" runat="server" Text="Customer ID :"></asp:Label></strong></td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtCustomerId" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblCompanyName" runat="server" Text="Company Name :"></asp:Label></strong>
                </td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtCompanyName" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblEmailID" runat="server" Text="Email Id :"></asp:Label></strong>
                </td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtEmailID" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblMobileNo" runat="server" Text="OTP Activated Mobile No  :"></asp:Label></strong>
                </td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtMobileNo" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblBalance" runat="server" Text="Available Amount :"></asp:Label></strong>
                </td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtBalance" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong><span style="color: red">*</span>
                        <asp:Label ID="lblDepositedAmount" runat="server" Text="Deposited Amount :"></asp:Label></strong>

                    <br />
                </td>
                <td style="text-align: left">

                    <asp:TextBox ID="txtDepositedAmount" runat="server" placeholder="0.00" Height="20px" Width="80px"></asp:TextBox>

                    <asp:RequiredFieldValidator ID="reqDepositedAmount" runat="server" Display="Dynamic" ErrorMessage="Please Enter Amount" ControlToValidate="txtDepositedAmount" CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ID="rexNumber" Display="Dynamic" ControlToValidate="txtDepositedAmount" ValidationExpression="^[1-9]\d*(\.\d+)?$" ErrorMessage="Please Enter Numerical Number" CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup" />
                    <br />

                </td>
            </tr>
            <tr align="center">
                <td align="center" colspan="2">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="style1"
                        ValidationGroup="LoginUserValidationGroup" Visible="false" OnClick="btnUpdate_Click" />
                    &nbsp;
                    <asp:Button ID="btnReset" class="style1" runat="server" Text="Reset"
                        OnClick="btnReset_Click" />
                </td>
            </tr>
        </table>
        <br />
        <br />
    </div>
    <div id="orders" style="clear: both; width: 75%; text-align: center; padding: 10px 0px 0px 35px; margin: 0 auto;">
        <asp:GridView ID="gvCorporateAccount" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
            BorderStyle="None" BorderWidth="1px"
            AutoGenerateColumns="False" AllowPaging="True" PageSize="10" OnRowCommand="gvCorporateAccount_RowCommand"
            OnPageIndexChanging="gvCorporateAccount_PageIndexChanging"
            OnSelectedIndexChanged="gvCorporateAccount_SelectedIndexChanged" RowStyle-Wrap="true">
            <FooterStyle BackColor="" ForeColor="#333333" />
            <RowStyle BackColor="White" ForeColor="#003399" />
            <Columns>
                <asp:BoundField DataField="customerid" HeaderText="Customer ID">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>

                <asp:BoundField DataField="CompanyName" HeaderText="Company Name">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="customeremail" HeaderText="E-Mail">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="CustomerMobile" HeaderText="OTP Activated Mobile">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="CouponCode" HeaderText="Promo Code">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="Balance" HeaderText="Balance">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:Label ID="lblUpdateby" runat="server" Text='<%# Bind("UpdatedBy") %>'></asp:Label><br />
                        <asp:Label ID="lblUpdateDate" runat="server" Text='<%# Bind("UpdatedDate1") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("customerid") %>'
                            Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("customerid") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns>
            <PagerSettings PreviousPageImageUrl="~/Admin/ManageCorporateAccoun.aspx.cs" />
            <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
            <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
        </asp:GridView>
    </div>
</asp:Content>

