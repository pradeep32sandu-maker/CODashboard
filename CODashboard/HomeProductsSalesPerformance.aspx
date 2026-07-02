<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="HomeProductsSalesPerformance.aspx.cs" Inherits="CODashboard.HomeProductsSalesPerformance" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 107px;
            margin-bottom: 8px;
        }

        .auto-style4 {
            width: 478px;
        }
        .auto-style6 {
            width: 281px;
        }
        .auto-style7 {
            width: 304px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 20px; width: 100%; color: #21568c;">
        <table width="90%" align="center">
            <tr>
                <td colspan="4" align="center">
                    <asp:Label ID="lblCategoryWiseSales" Font-Size="20px" runat="server" ForeColor="#21568c" Text="Sales Performance of Home Page Products"></asp:Label><br />
                    <br />
                </td>
            </tr>
               <tr>
                    <td colspan="4" style="color: Red;text-align: center;">
                    <asp:RadioButton ID="rdoRecivedDate" runat="server" Text="Receive Date" Font-Bold="true"
                            GroupName="Recived" />
                        <asp:RadioButton ID="rdoDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
            <tr>
                <td style="color: #21568c;" align="right" class="auto-style6">
                    <b>Home Page Row Name :</b>
                </td>
                <td align="left" class="auto-style7">
                    <asp:DropDownList ID="ddlCategory" runat="server" Height="30px" Width="220px">
                        <asp:ListItem Text="Most Gifted Cakes" Value="Most Gifted Cakes"></asp:ListItem>
                        <asp:ListItem Text="Most Gifted Flowers" Value="Most Gifted Flowers"></asp:ListItem>
                        <asp:ListItem Text="Most Gifted Birthdays" Value="Most Gifted Birthdays"></asp:ListItem>
                        <asp:ListItem Text="Most Gifted Aniversary" Value="Most Gifted Aniversary"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td colspan="2" style="color: #21568c;" align="center" class="auto-style4">
                    <b>Associate Name :</b><asp:DropDownList ID="ddlAssociate" runat="server" Height="30px" Width="220px">
                        </asp:DropDownList></td>
            </tr>
            <tr>
                <td colspan="2" class="auto-style4" align="right">
                    <asp:Label ID="lblfromdate" runat="server" Text="From Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                        TargetControlID="txtStartDate">
                    </cc1:CalendarExtender>

                </td>
                <td colspan="2" align="Center">
                    <asp:Label ID="lblToDate" runat="server" Text="To Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                        PopupButtonID="imgEndDate">
                    </cc1:CalendarExtender>

                    <br />
                </td>

            </tr>
            <tr>
                <td colspan="2" class="auto-style4" align="right">
                    <asp:Label ID="Label1" runat="server" Text="Compare with From Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtBStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                    <asp:Image ID="imgBStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgBStartDate" CssClass="cal_Theme1"
                        TargetControlID="txtBStartDate">
                    </cc1:CalendarExtender>

                </td>
                <td colspan="2" align="Center">
                    <asp:Label ID="Label2" runat="server" Text="To Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtBEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                    <asp:Image ID="imgBEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="MM/dd/yyyy" TargetControlID="txtBEndDate" CssClass="cal_Theme1"
                        PopupButtonID="imgBEndDate">
                    </cc1:CalendarExtender>

                    <br />
                </td>

            </tr>
            <tr>
                <td align="center" colspan="4">
                    <asp:Button ID="btnSearchOrders" runat="server" Text="Search" class="style1" OnClick="btnSearchOrders_Click" />
                </td>
            </tr>
             <tr>
                <td colspan="4"  align="center" class="auto-style4">
                     <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
                </td>
                
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <p style="text-align:center;"> <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">&nbsp;</td>
            </tr>
            <tr>
               <td colspan="4">
                    <asp:GridView ID="GvHomePageSales" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
                        BorderStyle="None" BorderWidth="1px" AutoGenerateColumns="False" Height="32px">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <Columns>
                            <asp:BoundField DataField="Productid" HeaderText="Product Code">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="FirstQty" HeaderText="From Duration Quantity">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SecondQty" HeaderText="Compared Duration Quantity">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="FirstProductRevenue" HeaderText="From Duration Revenue" >
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SecondProductRevenue" HeaderText="Compared Duration Revenue">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
                        <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                    </asp:GridView>
                </td>
            </tr>

        </table>

           
    </div>
</asp:Content>
