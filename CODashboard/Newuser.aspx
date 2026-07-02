<%@ Page Title="New User Creation" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Newuser.aspx.cs" Inherits="CODashboard.Newuser" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <cc1:ToolkitScriptManager ID="ToolkitScriptManagernewuser" runat="server">
    </cc1:ToolkitScriptManager>
    <div width="100%" style="margin: 0 auto; color: #21568c; padding-top: 10px;">
        <div align="center">
            <span class="failureNotification">
                <asp:Literal ID="lblFailureText" runat="server"></asp:Literal>
            </span>
            <asp:ValidationSummary ID="LoginUserValidationSummary" runat="server" CssClass="failureNotification"
                ValidationGroup="LoginUserValidationGroup" />
            <div class="accountInfo">
                <fieldset class="login">
                    <legend style="color: #21568c; text-align:center; margin-bottom:0px;"><b>NEW USER CREATION</b></legend>
                    <p align="left" style="margin-left: 65px; margin-top:15px;">
                        Full Name :
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="FullNameRequired" runat="server" ControlToValidate="txtFullName"
                            CssClass="failureNotification" ErrorMessage="Full Name is required." ToolTip="Full Name is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <p align="left" style="margin-left: 60px;">
                        User Name :
                        <asp:TextBox ID="txtUserName" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName"
                            CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <p align="left" style="margin-left: 70px;">
                        Password :
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword"
                            CssClass="failureNotification" ErrorMessage="Password is rquired." ToolTip="Password is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regNewPassword" runat="server" ErrorMessage="Enter Minimum 6 Characters"
                            ValidationExpression="(?=^.{6,}$).*$" ForeColor="Red" Font-Bold="true" ControlToValidate="txtPassword"
                            ValidationGroup="LoginUserValidationGroup" Display="Dynamic"></asp:RegularExpressionValidator>
                        <cc1:PasswordStrength ID="PasswordStrength1" runat="server" TargetControlID="txtPassword"
                            MinimumNumericCharacters="1" MinimumSymbolCharacters="1">
                        </cc1:PasswordStrength>
                    </p>
                    <p align="left" style="margin-left: 45px;">
                        Email Address :
                        <asp:TextBox ID="txtEmailAddress" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="reqEmailAddress" runat="server" ControlToValidate="txtEmailAddress"
                            CssClass="failureNotification" ErrorMessage="Email Address is required." ToolTip="Email Address is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regEmailAddress" runat="server" ControlToValidate="txtEmailAddress"
                            CssClass="failureNotification" ErrorMessage="Invalid Email Address." ToolTip="Invalid Email Address."
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="LoginUserValidationGroup">*</asp:RegularExpressionValidator>
                    </p>
                    <p align="left" style="margin-left: 100px;">
                        Role :
                        <asp:DropDownList ID="ddlRole" runat="server" Height="29px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="reqRole" runat="server" ControlToValidate="ddlRole"
                            InitialValue="0" CssClass="failureNotification" ErrorMessage="Role is required."
                            ToolTip="Role is required." ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                </fieldset>
                <p class="submitButton">
                    <asp:Button ID="btnSave" runat="server" CommandName="Login" Text="Save" ValidationGroup="LoginUserValidationGroup" class="style1" OnClick="BtnSaveClick" />
                    <asp:Button ID="btnreset" class="style1" runat="server" Style="margin-left: 1px;" Text="Cancel" CausesValidation="false" OnClick="btnreset_Click" ValidationGroup="LoginUserValidationGroup" />
                    <asp:Button ID="btnUpdate" class="style1" runat="server" Visible="false" CommandName="Login" Text="Update" ValidationGroup="LoginUserValidationGroup" OnClick="BtnUpdateClick" />
                </p>
            </div>
        </div>
    </div>
</asp:Content>
