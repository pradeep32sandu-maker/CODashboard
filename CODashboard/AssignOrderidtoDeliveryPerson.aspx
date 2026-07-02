<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AssignOrderidtoDeliveryPerson.aspx.cs" Inherits="CODashboard.AssignOrderidtoDeliveryPerson" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 292px;
        }

        .Grid, .Grid th, .Grid td {
            border: 1px solid #fff;
        }

        .submitButton {
            text-align: right;
            padding-right: 10px;
        }

        .white_content {
            /*display: none;*/
            position: absolute;
            top: 30%;
            left: 25%;
            width: 60%;
            height: 60%;
            padding: 2px;
            border: 6px solid orange;
            background-color: white;
            z-index: 1002;
            overflow: auto;
            background-color: bisque;
        }

        #closeimage {
            top: 1px;
            position: absolute;
            padding-left: 720px;
        }

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblCurrentdayOrders" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Assign Delivery Orders"></asp:Label><br />
            <br />
            <asp:Button ID="btndeliveredstatus" Text="Change Status" Height="27" runat="server" OnClick="btndeliveredstatus_Click" />
        </p>
        <br />
        <div id="light" runat="server" visible="false" class="white_content">
            <table align="center">
                <tr>
                    <td align="right" style="font-weight: bold" class="auto-style3">Invoice No's:</td>
                    <td align="left" style="font-weight: bold">
                        <asp:TextBox ID="txtorderid" Width="500" Height="129" Placeholder="Enter Invoice Numbers" runat="server" TextMode="MultiLine" class="frmfield"></asp:TextBox></td>
                </tr>
                <tr>
                    <td align="right" style="font-weight: bold" class="auto-style3">Order Status :
                    </td>
                    <td align="left" style="font-weight: bold">
                        <asp:DropDownList ID="ddlOrderStatus" Width="300" Height="31" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="font-weight: bold" class="auto-style3">Assign Delivery Person  :
                    </td>
                    <td align="left" style="font-weight: bold">
                        <asp:DropDownList ID="ddlDeliveryPerson" AutoPostBack="True" OnSelectedIndexChanged="ddlDeliveryPerson_SelectedIndexChanged" Width="300" Height="31" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="trDeliveryPersonName" runat="server"  visible="false">

                    <td align="right" style="font-weight: bold" class="auto-style3">Delivery Person Name  :
                    </td>
                    <td>
                        <asp:TextBox ID="txtDeliveryBoyName" placeholder="Enter Delivery Person Name" Width="286" Height="21" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" align="center">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnsendmail" Width="87" Height="27" runat="server" Text="Submit" OnClick="btnsendmail_Click" />

                                </td>
                                <td><a href="javascript:void(0)" onclick="document.getElementById('MainContent_light').style.display='none';">
                                    <img id="img2" style="width: 72px; height: 27px;" src="/images/statusclose.jpg" /></a>
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>

                <tr>
                    <td colspan="2" align="center" style="color: black; font-weight: bold">
                        <asp:Label runat="server" ID="lblmailsent"></asp:Label></td>
                </tr>

            </table>

            <div id="closeimage">
                <a href="javascript:void(0)" onclick="document.getElementById('MainContent_light').style.display='none';">
                    <img id="img1" src="/images/close.png" /></a>
            </div>

        </div>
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
                        <%--                        <br />
                        <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regexpName" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />--%>
                    </td>
                    <td class="auto-style2">
                        <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                            PopupButtonID="imgEndDate">
                        </cc1:CalendarExtender>

                        <br />

                        <%--  <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtStartDate" Type="Date" ForeColor="Red"
                            ControlToValidate="txtEndDate" ErrorMessage="End date must be greater than or equal to start date" Display="Dynamic"
                            Operator="GreaterThanEqual"></asp:CompareValidator>--%>

                    </td>
                    <td>
                        <asp:Label ID="lblCity" runat="server" Text="Associate :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:DropDownList ID="ddlcities" runat="server" Height="28px" Width="175px">
                        </asp:DropDownList>
                        <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="~/images/search_icon.png" Width="27" Height="28" Style="padding-bottom: 10px; border-radius: 3px;"
                            CssClass="search-icon" ViewStateMode="Inherit" CausesValidation="false" OnClick="ImageButton1_Click" />
                    </td>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Total Orders : " ForeColor="#012C5F" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:Label ID="lbltotalorders" runat="server" ForeColor="Red" Font-Size="14px" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div style="width: 99%; margin: 0 auto; padding-top: 10px; padding-left: 23px; color: #21568c;">
            <asp:GridView ID="GvCurrentOrders" runat="server" Width="98%" CellPadding="4" CssClass="Grid" OnRowCommand="GvCurrentOrders_RowCommand" OnSorting="GvCurrentOrders_Sorting"
                GridLines="None" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana" AllowPaging="False" AllowSorting="True" PageSize="100">
                <FooterStyle BackColor="" ForeColor="#333333" />
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="2px" BorderColor="White" BorderStyle="Solid" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />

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

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="130px" />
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
                                <asp:Label ID="lblDeliverySlot" runat="server" Text='<%# Bind("DeliveryTiming") %>'></asp:Label>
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
                        <ItemStyle HorizontalAlign="Left" Width="110px" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Instructions" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="placeholdmessage" runat="server"></asp:PlaceHolder>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery Person" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <p>
                                <b>Name:</b>
                                <asp:Label ID="lblDeliveryPerson" runat="server" Text='<%# Bind("DeliveryPerson") %>'></asp:Label>
                                </p>
                            <p>
                                 <b>Live Tracking:</b>
                                <a href='<%#Eval("livetracking")%> '><asp:Label ID="lbllivetracking" runat="server" Text='<%# Bind("livetracking") %>'></asp:Label></a>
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
                                <b>Offfer:</b>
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
        </div>
    </div>
</asp:Content>
