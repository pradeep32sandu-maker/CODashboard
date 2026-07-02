<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Updatexmlfile.aspx.cs" Inherits="CODashboard.Updatexmlfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
        <style type="text/css">
        .auto-style1 {
            width: 425px;
        }

        .auto-style2 {
            width: 257px;
        }

        .auto-style3 {
        }

        .auto-style4 {
            text-align: left;
            width: 416px;
            height: 46px;
        }

        .auto-style5 {
            width: 169px;
            height: 34px;
        }

        .auto-style6 {
            width: 169px;
            height: 28px;
        }

        .auto-style7 {
            text-align: left;
            height: 28px;
            width: 416px;
        }

        .auto-style8 {
            width: 416px;
            height: 34px;
        }

        .auto-style9 {
            width: 169px;
            height: 46px;
        }

        .auto-style11 {
            width: 169px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 90px;
            margin-bottom: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageXML" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Manage XML files"></asp:Label><br /><br />
        </p>
        <p align="center">
            <strong>
                <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label></strong>
        </p>
        <table align="center" style="width: 45%; margin-left: 400px;">
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblselectXml" runat="server" Text="Select Item :"></asp:Label></td>
                <td style="text-align: left" class="auto-style8">
                    <asp:DropDownList ID="ddlxml" runat="server" Height="30px" Width="185px">
            <asp:ListItem>------Select Item------</asp:ListItem>
            <asp:ListItem Text="Category" Value="1"></asp:ListItem>
            <asp:ListItem Text="Occassion" Value="2"></asp:ListItem>
            <asp:ListItem Text="Country" Value="3"></asp:ListItem>
            <asp:ListItem Text="States" Value="4"> </asp:ListItem>
        </asp:DropDownList>
                </td>
            </tr>

      <tr style="text-align:center">
          <td colspan="2" ><asp:Button ID="btnUpdate" runat="server" class="style1" Text="Update" OnClick="btnUpdate_Click" /></td>
      </tr>
            </table>
        

    </div>
</asp:Content>
