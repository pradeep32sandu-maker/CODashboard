<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ProductAllotment.aspx.cs" Inherits="CODashboard.ProductAllotment"  ValidateRequest="false" %>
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
         .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 100px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="width: 100%; color: #21568c; padding-top: 20px;">
        <p align="center">
            <asp:Label ID="lblUpdateProduct" Font-Size="20px" align="center" runat="server" ForeColor="#21568C" Text="Update Product"></asp:Label>
            </p>
       <p align="center" style="padding-top: 5px;">
            <span style="color:red" >*</span>
       <asp:Label ID="lblProductId" runat="server" Text="ProductId :"></asp:Label>
       <asp:TextBox ID="txtProductId" runat="server"></asp:TextBox>
           <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtProductId" ErrorMessage="Enter ProductId" ForeColor="Red"></asp:RequiredFieldValidator>
        </p>
        <p align="center"> 
          <asp:Button ID="btnUpdate" runat="server" Text="Update"  Class="style1" OnClick="btnUpdate_Click"/>
            </br>
        </p>
        <p align="center">
          <asp:Label ID="lblMsg" runat="server" Text="Updated Successfully" ForeColor="Red"></asp:Label>
        </p>
</asp:Content>
