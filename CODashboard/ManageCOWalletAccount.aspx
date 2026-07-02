<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCOWalletAccount.aspx.cs" Inherits="CODashboard.ManageCOWalletAccount" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .auto-style1
        {
            width: 481px;
            padding-top: 20px;
            font-family: Verdana;
        }

        .style1
        {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 90px;
        }
        .auto-style5 {
            width: 169px;
            height: 34px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageCoWallet" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Co-Wallet Account"></asp:Label>
        </p>
        <p align="center">
            <strong>
                <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label></strong>
        </p>

        <table align="center" style="width: 45%; margin-left: 400px;" id="AddCoWallet" runat="server">
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblEmail" runat="server" Text="Customer Email :"></asp:Label></td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtEmailAddress" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqEmailAddress" runat="server" ErrorMessage="Enter Email Address"
                        ControlToValidate="txtEmailAddress" ForeColor="red"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="regEmailAddress" runat="server" ForeColor="Green"
                        ErrorMessage="Enter Valid Email Address" ControlToValidate="txtEmailAddress"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </td>
            </tr>

            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="Label1" runat="server" Text="OrderId :"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="txtOrderId" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="failureNotification" ErrorMessage="Enter Orderid" Style="text-align: center" ControlToValidate="txtOrderId"></asp:RequiredFieldValidator>
                </td>
            </tr>


            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblAmount" runat="server" Text="Amount :"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="AltImage" runat="server" CssClass="failureNotification" ErrorMessage="Enter Amount" Style="text-align: center" ControlToValidate="txtAmount"></asp:RequiredFieldValidator>
                    <br />
                    <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" Display="Dynamic" ControlToValidate="txtAmount" ValidationExpression="^[1-9]\d*(\.\d+)?$" ErrorMessage="Please Enter Numerical Number" CssClass="failureNotification" />
                </td>
            </tr>

            <tr>
                <td align="center" style="padding-right: 57px;" colspan="2">
                    <asp:Button ID="btnAdd" class="style1" runat="server" Text="Add Amount" OnClick="btnAdd_Click" OnClientClick="if(!confirm('Are you sure you want to Add the Amount?')) return false;"/>
                    <asp:Button ID="btncancel" class="style1" runat="server" Text="Cancel" CausesValidation="false" OnClick="btncancel_Click" />
                </td>
            </tr>
        </table>

        <table align="center" style="padding-left: 30px; margin-top: 25px; text-align: center; width: 70%;" id="manageCoWallet" runat="server">
            <tr>
                <td align="right" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblCustomerId" runat="server" Text="Customer ID :"></asp:Label></strong></td>
                <td align="left" style="color: blue">
                    <asp:Label ID="txtCustomerId" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" style="padding-right: 9px; color: black">
                    <strong>
                        <asp:Label ID="lblCustomerName" runat="server" Text="Customer Name :"></asp:Label></strong>
                </td>
                <td  style="color: blue;text-align: left;">
                    <asp:Label ID="txtCustomerName" runat="server"></asp:Label>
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
                        <asp:Label ID="lblMobileNo" runat="server" Text="Mobile No  :"></asp:Label></strong>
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
    <div id="orders" style="clear: both; width: 75%; text-align: left; padding: 10px 0px 0px 35px; margin: 0 auto;">
        <asp:GridView ID="gvCoWalletAccount" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
            BorderStyle="None" BorderWidth="1px"
            AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvCoWalletAccount_RowCommand"
            OnPageIndexChanging="gvCoWalletAccount_PageIndexChanging"
            OnSelectedIndexChanged="gvCoWalletAccount_SelectedIndexChanged" RowStyle-Wrap="true">
            <FooterStyle BackColor="" ForeColor="#333333" />
            <RowStyle BackColor="White" ForeColor="#003399" />
            <Columns>
                <asp:BoundField DataField="customerid" HeaderText="Customer ID">
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Customer Name">
                    <ItemTemplate >
                        <%# DataBinder.Eval(Container.DataItem, "CustomerFirstName")%>
                        <%# DataBinder.Eval(Container.DataItem, "CustomerLastName")%>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="PrimaryEmail" HeaderText="Customer Email">
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="PhoneNo" HeaderText="Customer Phone">
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="MobilePhone" HeaderText="Customer Mobile">
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="CoWallet" HeaderText="Balance">
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <%--   <asp:TemplateField HeaderText="Edit">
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
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("customerid") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                </asp:TemplateField>
            </Columns>
            <PagerSettings PreviousPageImageUrl="~/Dashboard/ManageCOWalletAccount.aspx.cs" />
            <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
            <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
        </asp:GridView>
    </div>
</asp:Content>

