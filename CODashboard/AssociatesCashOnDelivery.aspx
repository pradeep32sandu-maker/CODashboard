<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AssociatesCashOnDelivery.aspx.cs" Inherits="CODashboard.AssociatesCashOnDelivery" %>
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
            <asp:Label ID="lblmidnightOrders" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Cash On Delivery Orders"></asp:Label>(Based on Delivery Date)
        </p>
          <p style="text-align:center">
                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblCODRevenue" runat="server">
                    </asp:Label>
                </span></h2>
                <asp:Label ID="lblAssociatesCOD" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Revenue</span></h3>
                </asp:Label>
        </p>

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
                 <tr>
                    <td colspan="3">
                        <p style="text-align:center;"> <asp:Button ID="btnExcel" Visible="false" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                    </td>
                </tr>
            </table>
        </div>


        <div style="width: 99%; margin: 0 auto; padding-top: 10px; padding-left: 23px; color: #21568c;">
            <asp:GridView ID="GvCurrentOrders" runat="server" Width="98%" CellPadding="4" CssClass="Grid" OnRowCommand="GvCurrentOrders_RowCommand" OnSorting="GvCurrentOrders_Sorting"
                GridLines="Both" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana" RowStyle-BorderColor="#9CB1CE" 
                 AllowPaging="False" AllowSorting="True" PageSize="100">
                <FooterStyle BackColor="" ForeColor="#333333" />
                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />

                <Columns>
                    <asp:TemplateField HeaderText="Customer Details">
                        <ItemTemplate>
                            <p>
                                <b>Invoice No:</b>
                                <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                    CommandName="ViewOrder" Text='<%#Bind("SNo") %>'></asp:LinkButton>
                                <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("OrderID") %>' />
                            </p>
                            <p>
                                <b>Order History:</b>
                                <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                            </p>

                            <p>
                                <b>Name:</b>
                                <asp:Label ID="lblName" runat="server" Text='<%# Bind("CustomerName") %>'></asp:Label>
                            </p>
                            
                            <p>
                                <b>Email Id:</b>
                                <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("CustomerEmail") %>'></asp:Label>
                            </p>

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="150px" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Recipient Details" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>Name:</b>
                                <asp:Label ID="lblRecpName" runat="server" Text='<%# Bind("RecipientName") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Mobile No:</b>
                                <asp:Label ID="lblMobile" runat="server" Text='<%# Bind("RecipientMobilePhone") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Address:</b>
                                <asp:Label ID="lblAddress" runat="server" Text='<%# Bind("RecipientAddress") %>'></asp:Label>
                            </p>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="200px" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="City" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>City:</b>
                                <asp:Label ID="lblCity" runat="server" Text='<%# Bind("RecipientCityName") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Pincode:</b>
                                <asp:Label ID="lblPincode" runat="server" Text='<%# Bind("RecipientZipCode") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Order Date & Time:</b>
                                <asp:Label ID="lblOrderDate" runat="server" Text='<%# Bind("OrderDate") %>'></asp:Label>
                            </p>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="150px" />
                    </asp:TemplateField>


                    <asp:TemplateField HeaderText="Time of Delivery" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>Delivery Date:</b>
                                <asp:Label ID="lblDeliveryDate" runat="server" Text='<%# Bind("DeliveryDate") %>'></asp:Label>
                            </p>
                            <p>
                                <b>Delivery Slot:</b>
                                <asp:Label ID="lblDeliverySlot" runat="server" Text='<%# Bind("DeliveryTiming1") %>'></asp:Label>
                            </p>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="150px" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Products & Quantity" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="placeholdgiftitems" runat="server"></asp:PlaceHolder>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="140px" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Message" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="placeholdmessage" runat="server"></asp:PlaceHolder>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left"  />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Associate" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <asp:Label ID="lblAssociateName" runat="server" Text='<%# Bind("AssociateName") %>'></asp:Label>
                            </p>

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>Current Status:</b>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("OrderStatus") %>'></asp:Label>
                            </p>
                             <p>
                                <b>Delivery Person:</b>
                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("DeliveryPerson") %>'></asp:Label>
                            </p>

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="80px" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Payment" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>Cost:</b>
                                <asp:Label ID="lblTotalAmount" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:Label>
                            </p>

                            <p>
                                <b>Offer:</b>
                                <asp:Label ID="LblCoupon" runat="server" Text='<%# Bind("CouponCode") %>'></asp:Label>
                            </p>

                            <p>
                                <b>Payment Mode:</b>
                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("PaymentGateway") %>'></asp:Label>
                            </p>

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="90px" />
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

                        <%--Export GridView--%>
              <asp:GridView ID="ExportGridview" runat="server" Width="98%" CellPadding="4" CssClass="Grid"
                GridLines="Both" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana" RowStyle-BorderColor="#9CB1CE"
                AllowPaging="False" AllowSorting="True" PageSize="100">
                <FooterStyle BackColor="" ForeColor="#333333" />
                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />

                <Columns>
                     <asp:TemplateField HeaderText="Products & Quantity" HeaderStyle-HorizontalAlign="Left" Visible="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkOrderNoo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                CommandName="ViewOrder" Text='<%#Bind("SNo") %>'></asp:LinkButton>
                            <asp:HiddenField ID="HiddenFieldd" runat="server" Value='<%#Eval("OrderID") %>' />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="140px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="SNo" HeaderText="Invoice No" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
                    <asp:BoundField DataField="CustomerEmail" HeaderText="Email Id" />
                    <asp:BoundField DataField="RecipientName" HeaderText="Recepient Name" />
                    <asp:BoundField DataField="RecipientMobilePhone" HeaderText="Recipient Mobile" />
                    <asp:BoundField DataField="RecipientAddress" HeaderText="Recipient Address" />
                    <asp:BoundField DataField="RecipientCityName" HeaderText="Recipient City" />
                    <asp:BoundField DataField="RecipientZipCode" HeaderText="Recipient Zip Code" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Order Date& Time" />
                    <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date" />
                    <asp:BoundField DataField="DeliveryTiming1" HeaderText="Delivery Timing" />
                    <asp:TemplateField HeaderText="Products & Quantity" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="placeholdgiftitemss" runat="server"></asp:PlaceHolder>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="140px" />
                    </asp:TemplateField>
                     <asp:BoundField DataField="OrderStatus" HeaderText="Order Status" />
                    <asp:BoundField DataField="AssociateName" HeaderText="Associate Name" />
                    <asp:BoundField DataField="DeliveryPerson" HeaderText="Delivery Person" />
                    <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" />
                    <asp:BoundField DataField="PaymentGateway" HeaderText="Payment Gateway" />
                </Columns>

            </asp:GridView>
        </div>
    </div>

</asp:Content>

