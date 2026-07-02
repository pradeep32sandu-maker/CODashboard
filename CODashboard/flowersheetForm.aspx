<%@ Page Title="flowersheetForm" Language="C#" AutoEventWireup="true" CodeBehind="flowersheetForm.aspx.cs" Inherits="CODashboard.flowersheetForm" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div width="100%" align="center">
            <table width="100%">
                <tr align="center">

                    <td style="padding-top: 20px;">
                        <asp:Label ID="lblSelectedDate" Font-Size="19px" Font-Bold="true" ForeColor="#004a80" runat="server"></asp:Label>
                    </td>

                </tr>

                <tr align="center">
                    <td>
                        <asp:Label ID="lblmsg" runat="server" Visible="false" Text="Invalid Date" ForeColor="Red" Font-Names="verdana" Font-Bold="true" Font-Size="12px"></asp:Label>
                    </td>
                </tr>
                <%--Start Main flower Sheet--%>
                <tr align="center">
                    <td style="padding-top: 20px;">
                        <asp:GridView ID="gvFlowerSheet" Width="90%" runat="server" Font-Names="verdana" OnRowDataBound="gvFlowerSheet_RowDataBound"
                            Font-Size="12px" AutoGenerateColumns="False">
                            <HeaderStyle HorizontalAlign="Left" Font-Size="12px" VerticalAlign="Middle" BackColor="#21568c" Height="30px" ForeColor="white" />
                            <EmptyDataRowStyle Font-Size="20px" HorizontalAlign="center" />
                            <Columns>
                                <asp:TemplateField HeaderText="SL No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSerial" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Invoice" DataField="sno" />
                                <asp:BoundField HeaderText="Product Id" DataField="productid" />
                                <asp:BoundField HeaderText="Vendor Code" DataField="vendorecode" />
                                <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton" runat="server" Width="100px" Height="100px" ImageUrl='<%# Bind("ImageName") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product  Name" DataField="productname" />
                                <asp:BoundField HeaderText="Price" DataField="finalprice" />
                                <asp:BoundField HeaderText="Qty" DataField="qty" />
                                <asp:BoundField HeaderText="Delivery Timing" DataField="deliverytiming" />
                            </Columns>
                            <PagerStyle BackColor="AliceBlue" ForeColor="MidnightBlue" HorizontalAlign="Center" />

                        </asp:GridView>
                    </td>
                </tr>
                 <%--End Main flower Sheet--%>
                 <%--Start Addon flower Sheet--%>
                <tr align="center">
                    <td style="padding-top: 40px;">
                        <asp:Label ID="lblAddonFlower" Font-Size="19px" Font-Bold="true" ForeColor="#004a80" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr align="center">
                    <td style="padding-top: 20px;">
                        <asp:GridView ID="gvAddonFlowerSheet" Width="90%" runat="server" Font-Names="verdana" OnRowDataBound="gvAddonFlowerSheet_RowDataBound"
                            Font-Size="12px" AutoGenerateColumns="False">
                            <HeaderStyle HorizontalAlign="Left" Font-Size="12px" VerticalAlign="Middle" BackColor="#21568C" Height="30px" ForeColor="white" />
                            <EmptyDataRowStyle Font-Size="20px" HorizontalAlign="center" />
                            <Columns>
                                <asp:TemplateField HeaderText="SL No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSerial" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Invoice" DataField="sno" />
                                <asp:BoundField HeaderText="Product Id" DataField="productid" />
                                <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton" runat="server" Width="100px" Height="100px" ImageUrl='<%# Bind("ImageName") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product  Name" DataField="productname" />
                                <asp:BoundField HeaderText="Price" DataField="finalprice" />
                                <asp:BoundField HeaderText="Qty" DataField="qty" />
                                <asp:BoundField HeaderText="Delivery Timing" DataField="deliverytiming" />
                            </Columns>
                            <PagerStyle BackColor="AliceBlue" ForeColor="MidnightBlue" HorizontalAlign="Center" />

                        </asp:GridView>
                    </td>
                </tr>
                 <%--End Addon flower Sheet--%>
            </table>
        </div>
    </form>
</body>
</html>
