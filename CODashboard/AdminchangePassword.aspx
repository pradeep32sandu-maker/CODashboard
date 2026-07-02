<%@ Page Title="Country Oven Admin Change Password" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AdminchangePassword.aspx.cs" Inherits="CODashboard.AdminchangePassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .style1 {
           background-color:#21568c; 
           border:none; 
           color:white;
           Height:25px;
           Width:100px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="accountInfo" align="center">
        <div width="100%" style="margin: 0 auto; color: #21568c; padding-top: 10px;">
            <fieldset class="login" style="padding-top:25px;">
                <%--<legend>Change Password</legend>--%>
                <legend style="color: #21568c; text-align: center; margin-bottom:0px;"><b>CHANGE PASSWORD</b></legend>
                <table cellpadding="5" width="100%">
                    <tr>
                        <td align="right" >
                            <asp:Label ID="lblCurrentPassword" runat="server" Text="Current Password"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblNewPassword" runat="server" Text="New Password"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox>
                            <br />
                            <asp:RegularExpressionValidator ID="regExTextBox1" ForeColor="red" runat="server" ControlToValidate="txtNewPassword" Display="Dynamic"
                                ErrorMessage="Enter Minimum 6 characters" ValidationExpression=".{6}.*" />
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password"></asp:Label>
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td id="tdMessage" runat="server" colspan="3" style="color: #FF0000; text-align:center;">
                            <p>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Current Password Required"
                                    ControlToValidate="txtCurrentPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </p>
                            <p>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="New Password Required"
                                    ControlToValidate="txtNewPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </p>
                            <p>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Confirm Password Required"
                                    ControlToValidate="txtConfirmPassword" ForeColor="#FF3300" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Password does not Match"
                                    ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmPassword" Display="Dynamic"
                                    ForeColor="Red"></asp:CompareValidator>
                            </p>
                        </td>
                    </tr>
                </table>
            </fieldset>
            <asp:Button ID="btnSubmit" runat="server" class="style1" Text="Submit" OnClick="btnSubmit_Click1" />
            <asp:Button ID="btnreset" class="style1" runat="server" Style="margin-left: 1px;" Text="Cancel" CausesValidation="false" OnClick="btnreset_Click" />
        </div>
    </div>
</asp:Content>
