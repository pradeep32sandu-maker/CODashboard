<%@ Page Title="SearchCustomers" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SearchCustomers.aspx.cs" Inherits="CODashboard.SearchCustomers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px;
            margin: 0px 0px 4px 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div align="center" style="width: 100%; padding-top:20px;">
        <p align="center">
            <asp:Label ID="Label1" Font-Size="20px" align="center" runat="server" ForeColor="#21568c" Text="Search Customer Details"></asp:Label>
        </p>
        <p align="center">
            <span style="color: Red;">*</span>
            <asp:Label ID="lblCustemailid" runat="server" Text="Customer Email ID :"></asp:Label>
            <asp:TextBox ID="txtCustomermailid" runat="server"></asp:TextBox>
            &nbsp;
            <asp:RequiredFieldValidator ID="rfvCustomeremailid" runat="server" ControlToValidate="txtCustomermailid" CssClass="failureNotification" ErrorMessage="Enter Email ID"></asp:RequiredFieldValidator>
        </p>
        <asp:Button ID="btnSubmit" runat="server" class="style1" Text="Submit" />

        <br />
        <asp:GridView ID="gvCustomerdetails" Width="90%" runat="server">
        </asp:GridView>
        <asp:GridView ID="gvOrderdetails" Width="90%" runat="server">
        </asp:GridView>
    </div>
</asp:Content>
