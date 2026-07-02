<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="CashOnDelivery.aspx.cs" Inherits="CODashboard.CashOnDelivery" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
         <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />
     <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 292px;
        }

        .Grid, .Grid th, .Grid td {
            border: 1px solid #9CB1CE;
        }
        a {
            color: #0088cc;
            text-decoration: underline;
        }

        a:hover {
                color: #ff0000;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    


     <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
          <p align="center">
                    <asp:Label ID="lblDeclinedCustomers" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;" Text="Manage Timings Delivery Orders"></asp:Label>
                    
                </p>
        <%--<table width="90%" align="center">--%>
           <%-- <tr>--%>
                    
          <%-- </tr>--%>
         
            <div style="width: 75%; margin: 0 auto; padding-top: 25px; color: #21568c;">

            <table class="auto-style1">
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblfromdate" runat="server" Text="Start Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        
                    </td>
                    <td class="auto-style2">
                        <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                            PopupButtonID="imgEndDate">
                        </cc1:CalendarExtender>

                       <%-- <br />

                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtStartDate" Type="Date" ForeColor="Red"
                            ControlToValidate="txtEndDate" ErrorMessage="End date must be greater than or equal to start date" Display="Dynamic"
                            Operator="GreaterThanEqual"></asp:CompareValidator>--%>
                    </td>
                    <td>
                        <asp:Label ID="lblCity" runat="server" Text="Associate :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:DropDownList ID="ddlcities" runat="server" Height="28px" Width="175px">
                        </asp:DropDownList>
                        <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="~/images/search_icon.png" Width="27" Height="28" Style="padding-bottom: 10px; border-radius: 3px;"
                            CssClass="search-icon" ViewStateMode="Inherit" CausesValidation="true" OnClick="ImageButton1_Click" />
                    </td>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Total Orders : " ForeColor="#012C5F" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:Label ID="lbltotalorders" runat="server" ForeColor="Red"  Font-Size="14px" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
            
            <tr>
                <td class="auto-style1"></td>
                <td>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label></td>
            </tr>
            <div style="width: 99%; margin: 0 auto; padding-top: 10px; padding-left: 23px; color: #21568c;">
                    <asp:GridView ID="GvUnOrder" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
                        BorderStyle="None" BorderWidth="1px" AutoGenerateColumns="False" Height="32px" OnRowCommand="GvUnOrder_RowCommand">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                        <Columns>
                            <asp:TemplateField HeaderText="Invoice No.">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                        CommandName="ViewOrder" Text='<%#Bind("SNo") %>'></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Customer Details" HeaderStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <p>
                                        <b>Name:</b>
                                        <asp:Label ID="lblName" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                                    </p>
                                    <p>
                                        <b>Email:</b>
                                        <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("CustomerEmail") %>'></asp:Label>
                                    </p>
                                    <b>Mobile No:</b>
                                    <asp:Label ID="lblMobile" runat="server" Text='<%# Bind("CustomerPhone") %>'></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Order History" HeaderStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <p>
                                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                        <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                                    </p>
                                    <p>
                                        <b>Date:</b>
                                        <asp:Label ID="lblDate" runat="server" Text='<%# Bind("OrderedDate") %>'></asp:Label>
                                    </p>
                                     <p>
                                    <b>Time:</b>
                                    <asp:Label ID="lblTime" runat="server" Text='<%# Bind("ordertime") %>'></asp:Label>
                                   </p>
                                    <b>Gateway:</b>
                                    <asp:Label ID="lblGateway" runat="server" Text='<%# Bind("Gateway") %>'></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText=" Customer Remarks">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Text='<%# Eval("remarks") %>' Width="200px" ForeColor="#CC0000"></asp:TextBox>
                                    <br>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Confirm" OnClick="lnkEdit_Click"></asp:LinkButton> /

                                     <asp:LinkButton ID="LinkCancel" runat="server" CommandName="EditRow" Text="Decline" OnClick="LinkCancel_Click"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="UpdateBy" HeaderText="Update By">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
                        <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                    </asp:GridView>
                </div>
               
       <%-- </table>--%>
    </div>
</asp:Content>
