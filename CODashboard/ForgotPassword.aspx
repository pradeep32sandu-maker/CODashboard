<%@ Page Title="ForgotPassword" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="CODashboard.ForgotPassword" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="head">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div class="AccountInfo">

        <div class="row-fluid">
            <div class="dialog">
                <asp:Label ID="lblMsg" ForeColor="Red" runat="server" Visible="false"></asp:Label>
                <div class="block">
                    <p class="block-heading">Forget password</p>
                    <div class="block-body">

                        <asp:Label ID="Label1" runat="server" Text="Enter User Name" Style="line-height: 25px;"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" Text="User Name Required"
                            ControlToValidate="txtUsername" runat="server" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>
                        <asp:Button ID="btnReset" runat="server" Text="Cancel" OnClick="btnReset_Click" CssClass="btn-primary" CausesValidation="false" />
                        &nbsp;
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn-primary" />
                        <br />
                        
                        <div class="clearfix"></div>

                    </div>
                </div>
                <a href="Signin.aspx">Sign in to your account</a>
            </div>
        </div>

    </div>
</asp:Content>

