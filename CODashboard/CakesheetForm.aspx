<%@ Page Title="CakesheetForm" Language="C#" AutoEventWireup="true" CodeBehind="CakesheetForm.aspx.cs" Inherits="CODashboard.CakesheetForm" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div width="100%" align="center">
            <table width="100%">
                <tr align="center">
                    <td style="padding-top:20px;">
                        <asp:Label ID="lblSelectedDate" Font-Size="19px" Font-Bold="true" ForeColor="#004a80" runat="server"></asp:Label>
                        <br />
                        <p style="text-align:center;"> <asp:Button ID="btnExcel" Text="Main Cake Sheet Export to Excel" runat="server" OnClick="btnExcel_Click" /></p><br />
                    </td>
                </tr>
                <tr align="center">
                    <td>
                        <asp:Label ID="lblmsg" runat="server" Visible="false" Text="Invalid Date" ForeColor="Red" Font-Names="verdana" Font-Bold="true" Font-Size="12px"></asp:Label>
                    </td>
                </tr>
                <%--Start Main Cake Sheet--%>
                <tr align="center">
                    <td style="padding-top:20px;">
                        <asp:GridView ID="gvCakeSheet" Width="90%" runat="server" Font-Names="verdana" OnRowDataBound="gvCakeSheet_RowDataBound"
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
                                <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px" ImageUrl='<%# Bind("ImageName") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product  Name" DataField="productname" />
                                <asp:BoundField HeaderText="Qty" DataField="qty" />
                                <asp:BoundField HeaderText="Product Features" DataField="ProductFeatures" />
                                <asp:BoundField HeaderText="Delivery Time" DataField="deliverytiming" />
                                <asp:BoundField ItemStyle-Width="130px" HeaderText="Message" DataField="message" />
                            </Columns>
                            <PagerStyle BackColor="AliceBlue" ForeColor="MidnightBlue" HorizontalAlign="Center" />

                        </asp:GridView>
                    </td>
                </tr>
                <%--End Main Cake Sheet--%>
                <%--Start Addon Cake Sheet--%>
                <tr align="center">
                    <td style="padding-top: 40px;">
                        <br />
                        <asp:Label ID="lblAddonCakeSheet" Font-Size="19px" Font-Bold="true" ForeColor="#004a80" runat="server"></asp:Label>
                        <br />
                        <p style="text-align:center;"> <asp:Button ID="btnAddonCakesheet" Text="Addon Cakes Export to Excel" runat="server" Visible="false" OnClick="btnAddonCakesheet_Click" /></p><br />
                    </td>
                </tr>
                <tr align="center">
                    <td style="padding-top: 20px;">
                        <asp:GridView ID="gvAddonCakeSheet" Width="90%" runat="server" Font-Names="verdana" OnRowDataBound="gvAddonCakeSheet_RowDataBound"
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
                                <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px" ImageUrl='<%# Bind("ImageName") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product  Name" DataField="productname" />
                                <asp:BoundField HeaderText="Qty" DataField="qty" />
                                <asp:BoundField HeaderText="Delivery Time" DataField="deliverytiming" />
                                <asp:BoundField ItemStyle-Width="130px" HeaderText="Message" DataField="message" />
                            </Columns>
                            <PagerStyle BackColor="AliceBlue" ForeColor="MidnightBlue" HorizontalAlign="Center" />

                        </asp:GridView>
                    </td>
                </tr>
                <%--End Addon Cake Sheet--%>

                                <%--Start Hamper Cake Sheet--%>
                                <tr align="center">
                    <td style="padding-top: 40px;">
                        <br />
                        <asp:Label ID="lblHamperCakesheet" Font-Size="19px" Font-Bold="true" ForeColor="#004a80" runat="server"></asp:Label>
                        <br />
                        <p style="text-align:center;"> <asp:Button ID="btnHampercakesheet" Text="Hamper cakes Export to Excel" runat="server" Visible="false" OnClick="btnHampercakesheet_Click" /></p><br />
                    </td>
                </tr>
                <tr align="center">
                    <td style="padding-top:20px;">
                        <asp:GridView ID="gvHamperCakesheet" Width="90%" runat="server" Font-Names="verdana" OnRowDataBound="gvHamperCakesheet_RowDataBound"
                            Font-Size="12px" AutoGenerateColumns="False" >
                             <HeaderStyle HorizontalAlign="Left" Font-Size="12px" VerticalAlign="Middle" BackColor="#21568c" Height="30px" ForeColor="white" />
                            <EmptyDataRowStyle Font-Size="20px" HorizontalAlign="center" />
                            <Columns>
                                <asp:TemplateField HeaderText="SL No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSerial" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Invoice" DataField="sno" />
                                <asp:BoundField HeaderText="Order Id" DataField="orderid" />
                                <asp:BoundField HeaderText="Product Id" DataField="productid" />
                                <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px" ImageUrl='<%# Bind("ImageName") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Hamper Id" DataField="HamperId" />
                                 <asp:TemplateField HeaderText="Image">
                                    <ItemTemplate>
                                        <asp:Image ID="imgButton1" runat="server" Width="60px" Height="60px" ImageUrl='<%# Bind("HamperImage") %>'></asp:Image>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product  Name" DataField="productname" />
                                <asp:BoundField HeaderText="Qty" DataField="qty" />
                                <%--<asp:BoundField HeaderText="Product Features" DataField="ProductFeatures" />--%>
                                <asp:BoundField HeaderText="Delivery Time" DataField="deliverytiming" />
                                <asp:BoundField HeaderText="Status" DataField="orderstatus" />
                                <%--<asp:BoundField ItemStyle-Width="130px" HeaderText="Message" DataField="message" />--%>
                            </Columns>
                            <PagerStyle BackColor="AliceBlue" ForeColor="MidnightBlue" HorizontalAlign="Center" />

                        </asp:GridView>
                    </td>
                </tr>
                <%--End Hamper Cake Sheet--%>
            </table>
        </div>
    </form>
</body>
</html>
