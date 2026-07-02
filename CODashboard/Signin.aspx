<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Signin.aspx.cs" Inherits="CODashboard.Signin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        body {
            height: 100%;
            width: 100%;
            margin: 0;
            padding: 0;
            background: #eee;
            background-image: url(http://subtlepatterns.com/patterns/furley_bg.png);
        }
    </style>

</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="dialog">
        <%--<div>
            <a href="https://www.countryoven.com/" target="_blank">
                <img src="https://comaxcdn-countryoven.netdna-ssl.com/images/Logo-CO.png" /></a>
        </div>--%>
        <div class="block">
            <p class="block-heading">Sign In</p>
            <p class="failureNotification" style="padding-left: 15px; margin-top: 10px;">
                <asp:Label runat="server" ID="lblFailureText"></asp:Label>
            </p>
            <div class="block-body">
                <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="txtUserName" Style="line-height: 25px;">Username:</asp:Label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="textEntry"></asp:TextBox>
                <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName" ErrorMessage="User Name is required." Display="Dynamic"
                    CssClass="failureNotification" ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="txtPassword" Style="line-height: 25px;">Password:</asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="passwordEntry" TextMode="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword" Display="Dynamic" CssClass="failureNotification"
                    ErrorMessage="Password is required." ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                <asp:Button ID="LoginButton" runat="server" CommandName="Login" Text="Sign In" OnClick="LoginButtonClick" CssClass="btn-primary" ValidationGroup="LoginUserValidationGroup" />
                <div class="clearfix"></div>
            </div>
        </div>
        <p><a href="ForgotPassword.aspx">Forgot your password?</a></p>
        <br />
    </div>

</asp:Content>
