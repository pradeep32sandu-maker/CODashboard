<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="NewVsOldOrders.aspx.cs" Inherits="CODashboard.NewVsOldOrders" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />
    <style type="text/css">
        .auto-style1 {
            width: 502px;
            padding-top: 20px;
            font-family: Verdana;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 120px;
        }

        .auto-style3 {
            width: 502px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 20px; width: 100%; color: #21568c;">
        <table width="90%" align="center">
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lblCategoryWiseSales" Font-Size="20px" runat="server" ForeColor="#21568c" Text="Orders break up - old vs new Customer"></asp:Label><br />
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
                <td class="auto-style3" align="right">
                    <asp:Label ID="lblfromdate" runat="server" Text="Start Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                        TargetControlID="txtStartDate">
                    </cc1:CalendarExtender>

                </td>
                <td align="left">
                    <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                        PopupButtonID="imgEndDate">
                    </cc1:CalendarExtender>

                    <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="~/images/search_icon.png" Width="25" Height="25" Style="padding: 0px 0px 10px 10px; border-radius: 3px;"
                        CssClass="search-icon" ViewStateMode="Inherit" CausesValidation="true" OnClick="ImageButton1_Click" />

                    <br />
                </td>

            </tr>
            <tr>
                <td class="auto-style1"></td>
                <td>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <p style="text-align: center;">
                        <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" />
                    </p>
                </td>
            </tr>
           <%-- <tr>
                <td colspan="4" align="center">
                    <div style="width: 40%">
                        <ajaxToolkit:PieChart ID="countrychart" runat="server" ChartHeight="300"
                            ChartWidth="450" ChartTitle="Category Wise Orders" ChartTitleColor="green">
                        </ajaxToolkit:PieChart>
                      <cc1:BarChart ID="BarChart1" runat="server" ChartHeight="300" ChartWidth="450"
                            ChartType="Column" ChartTitleColor="#0E426C" Visible="true"
                            CategoryAxisLineColor="#D08AD9" ValueAxisLineColor="#D08AD9" BaseLineColor="#A156AB">
                        </cc1:BarChart>
                    </div>
                </td>
            </tr>--%>

            <tr>
                <td colspan="4">
                    <asp:GridView ID="GvNewVsOldOrders" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
                        BorderStyle="None" BorderWidth="1px" AutoGenerateColumns="False" Height="32px">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <Columns>
                            <asp:BoundField DataField="newdate" HeaderText="Date">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                             <asp:BoundField DataField="newdatemonth" HeaderText="Month & Year">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NewCount" HeaderText="New Customer">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="OldCount" HeaderText="Old Customer">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="TotalCount" HeaderText="Total Customer">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NewRevenue" HeaderText="New Customer Revenue">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                             <asp:BoundField DataField="NewAvgSize" HeaderText="New Customer Avg Value">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="OldRevenue" HeaderText="Old Customer Revenue">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="OldAvgSize" HeaderText="Old Customer Avg Value">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NewPerc" DataFormatString="{0:0}%" HeaderText="New Customer Percentage">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="OldPerc" DataFormatString="{0:0}%" HeaderText="Old Customer Percentage">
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
