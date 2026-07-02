<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SearchAddonProductsImage.aspx.cs" Inherits="CODashboard.SearchAddonProductsImage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="width: 100%; color: #21568c; padding-top: 30px;">
        <table style="margin-right: 0px; width: 730px;">
            <p align="center">
                <asp:Label ID="lblSearchAddonProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                    Text="Search Addon Products Image"></asp:Label>
            </p>
            <tr>
                <td align="center" colspan="2" style="padding-bottom: 5px; padding-top: 10px;">Enter Addon Product ID :
                                <asp:TextBox ID="txtSearchProduct" runat="server"></asp:TextBox>
                    <asp:Button ID="btnSeachProduct" class="style5" runat="server" Text="Search" OnClick="btnSeachProduct_Click" />
                </td>
            </tr>

        </table>
        <div>
            <asp:GridView ID="GVProducts" runat="server" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana"
                CellPadding="4" GridLines="Both"  RowStyle-BorderColor="White"
                 Style="margin-top: 15px">
                <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                <Columns>
                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="imgButton" runat="server" Height="300px" ImageUrl='<%#Bind("ImageUrl") %>'
                                Width="300px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AddOnProductId" HeaderText="AddOnProID">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="ProductName" HeaderText="ProductName">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                </Columns>
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>

