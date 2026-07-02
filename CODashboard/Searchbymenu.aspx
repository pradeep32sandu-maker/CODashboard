<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Searchbymenu.aspx.cs" Inherits="CODashboard.Searchbymenu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <br />
    <br />
    <div id="orders" style="clear: both; width: 95%; text-align: center; padding: 0px 0px 0px 35px; margin: 0 auto;">
        <p align="center">
            <asp:Label ID="lblCustomerDetails" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text="Customer Details"></asp:Label>
        </p>
        <br />
        <asp:GridView ID="GVDetails" runat="server" Width="99%" CellPadding="4" OnRowCommand="GvOrders_RowCommand"
            GridLines="None" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana"
            AllowPaging="False" AllowSorting="True" PageSize="100">
            <FooterStyle BackColor="" ForeColor="#333333" />
            <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
            <Columns>
                <asp:TemplateField HeaderText="Invoice No">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                            CommandName="ViewOrder" Text='<%#Bind("SNo") %>'></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                
                 <asp:TemplateField HeaderText="Customer Name">
                    <ItemTemplate>
                        <asp:Label ID="lblCusermerName" runat="server" Text='<%# Eval("CustomerFirstName")  + " "+  Eval("CustomerLastName") %>'></asp:Label>
                        <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>

                 <asp:BoundField DataField="CustomerEmail" HeaderText="Email ID">
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>

                <asp:BoundField DataField="OrderDate" HeaderText="Order Date">
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date">
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="deliverytiming" HeaderText="Delivery Timing">
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
               

                <asp:TemplateField HeaderText="Order History">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>

                <asp:BoundField DataField="RecipientCityName" HeaderText="Delivery City">
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>

                <asp:BoundField DataField="OrderStatus" HeaderText="Order Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>

            </Columns>
            <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
        </asp:GridView>
    </div>
</asp:Content>
