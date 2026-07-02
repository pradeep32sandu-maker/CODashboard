<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="UpdateReviews.aspx.cs" Inherits="CODashboard.UpdateReviews" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .auto-style1
        {
            width: 100%;
        }

        .Grid, .Grid th, .Grid td
        {
            border: 1px solid #9CB1CE;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblCityWiseSales" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Reviews Update"></asp:Label>
        </p>

        <div style="width: 47%; margin: 0 auto; padding-top: 20px; color: #21568c;">

            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:Label ID="lblfromdate" runat="server" Text="Start Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>

                    </td>
                    <td>
                        <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                            PopupButtonID="imgEndDate">
                        </cc1:CalendarExtender>

                        <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="~/images/search_icon.png" Width="25" Height="25" Style="padding: 0px 0px 10px 10px; border-radius: 3px;"
                            CssClass="search-icon" ViewStateMode="Inherit" CausesValidation="true" OnClick="ImageButton1_Click" />
                    </td>

                </tr>
                 <tr>
                    <td colspan="3">
                        <p style="text-align: center;">
                            <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                    </td>
                </tr>
            </table>
        </div>

        <div id="orders" style="clear: both; width: 75%; text-align: center; padding: 10px 0px 0px 35px; margin: 0 auto;">
            <asp:GridView ID="GVOrders" runat="server" Width="1000px" AllowSorting="false" AutoGenerateColumns="False" GridLines="Both" RowStyle-BorderColor="#9CB1CE"
                BorderWidth="0px" CellPadding="4" BorderStyle="Ridge" CellSpacing="0" Font-Size="14px" OnRowCommand="GVOrders_RowCommand"
                Font-Names="verdana">
                <FooterStyle BackColor="" ForeColor="#333333" />
                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                <Columns>
                      <asp:TemplateField HeaderText="Invoice No">
                        <ItemTemplate>
                                <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                    CommandName="ViewOrder" Text='<%#Bind("invoiceno") %>'></asp:LinkButton>
                                <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("OrderID") %>' />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="15px"/>
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                     <asp:BoundField HeaderText="Delivery City" DataField="RecipientCityName" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" HeaderStyle-Width="15px"/>
                    <asp:BoundField HeaderText="Delivery Date" DataField="deliverydate" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" HeaderStyle-Width="15px"/>
                  <%--  <asp:BoundField HeaderText="Customer Email" DataField="CustomerEmail" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" HeaderStyle-Width="15px"/>--%>
                    <asp:BoundField HeaderText="Customer Name" DataField="CustomerName" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" HeaderStyle-Width="15px"/>
                      <asp:TemplateField HeaderText="Order History">
                                <ItemTemplate>
                                    <asp:HiddenField ID="CustHiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                    <asp:Label ID="lblOrderCount" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                    <asp:BoundField HeaderText="Title" DataField="Title" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller"  HeaderStyle-Width="30px"/>
                    <asp:BoundField HeaderText="Review" DataField="Review" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="center"  HeaderStyle-Width="300px"/>
                    <asp:BoundField HeaderText="Product Rating" DataField="ProductReview" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left"  HeaderStyle-Width="5px"/>
                     <asp:BoundField HeaderText="Website Rating" DataField="WebsiteReview" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left"  HeaderStyle-Width="5px"/>
                     <asp:BoundField HeaderText="Service Rating" DataField="ServiceReview" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left"  HeaderStyle-Width="5px"/>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("Sno") %>'
                                            Text='<%#Bind("ActiveStatus") %>'></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="10px"/>
                    </asp:TemplateField>
                    
                </Columns>
                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Right" />
            </asp:GridView>
        </div>
    </div>


</asp:Content>
