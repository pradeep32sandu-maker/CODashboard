<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageReferralCandy.aspx.cs" Inherits="CODashboard.ManageReferralCandy" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
        .style1
        {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
      <div style="width: 910px; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageReferralCandy" Font-Size="20px" runat="server" Text="Manage ReferralCandy" ForeColor="#21568c"></asp:Label>
        </p>
            <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">
                            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblCustomerEmail" runat="server" Text="Customer Email :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtCustomerEmail" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="CustomerEmail" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtCustomerEmail" ErrorMessage="Enter CustomerEmail" ToolTip="Select CustomerEmail"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblRefferedCustomerEmail" runat="server" Text="RefferedCustomerEmail :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtRefferedCustomerEmail" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqCouponName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtRefferedCustomerEmail" ErrorMessage="Enter RefferedCustomerEmail" ToolTip="Enter RefferedCustomerEmail"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
            </tr>
           <%-- <tr>
                <td align="right">
                <span style="color: Red;">*</span>
                    <asp:Label ID="lblDiscount" runat="server" Text="Discount Percentage :"></asp:Label>

                </td>
                <td align="left">
                    <asp:TextBox ID="txtDiscount" runat="server"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="reqdiscount" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtDiscount" ErrorMessage="Enter Discount Amount" ToolTip="Enter Discount Amount"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>

                </td>

            </tr>--%>
                  <tr>
                <td align="right">
                <span style="color: Red;">*</span>
                    <asp:Label ID="lblAmount" runat="server" Text="Amount :"></asp:Label>

                </td>
                <td align="left">
                    <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtAmount" ErrorMessage="Enter  Amount" ToolTip="Enter  Amount"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>

                </td>

            </tr>
            <tr id="trOrderId" runat="server">
                <td align="right">
                      <span style="color: Red;">*</span>
                    <asp:Label ID="lblOrderId" runat="server" Text="OrderId :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtOrderId" runat="server"></asp:TextBox>
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtOrderId" ErrorMessage="Enter OrderId" ToolTip="Enter Discount Amount"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>     
             
            </tr>
                <tr align="center">
  
   <td style="padding-right: 25px" align="center" colspan="2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" class="style1" ValidationGroup="LoginUserValidationGroup" OnClick="btnAdd_Click"  />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="style1" />
                </td>
            </tr>
                </table>
            <p style="width: 674px; height: 25px" align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="Updated Customer Wallet Successfully"></asp:Label>
            <br />
        </p>
          </div>
</asp:Content>
