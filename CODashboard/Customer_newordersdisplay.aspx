<%@ Page Title="Customer_newordersdisplay" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Customer_newordersdisplay.aspx.cs" Inherits="CODashboard.Customer_newordersdisplay" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 29px;
            Width: 70px;
            margin-bottom: 10px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 29px;
            Width: 35px;
            margin-bottom: 10px;
        }

        .style3 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 29px;
            Width: 170px;
            margin-bottom: 10px;
        }

        input {
            width: 30px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager runat="Server" ID="ScriptManager1"></cc1:ToolkitScriptManager>
    <br />
    <br />
    <div style="color: #f00; font-family: Verdana;" width="90%">
        <p style="padding-left: 50px;">
            <b>
                <asp:Label ID="lblorderdispaly" runat="server" Text="Manage OrderDetails" ForeColor="#21568c" Font-Bold="true"></asp:Label></b>
            <br />
            <asp:TextBox ID="txtSearch" runat="server" Width="180px"></asp:TextBox>
            &nbsp;
            <asp:Button ID="btnSearch" runat="server" Text="Search" class="style1" OnClick="btnSearch_Click" />
        </p>
        <p align="right" style="padding-right: 50px;">
            <b>
                <asp:Label ID="lbl1" runat="server" Text="Search Result Based On : " Font-Bold="true"
                    ForeColor="#21568c"></asp:Label></b>
            <%= Session["Searchmethod"].ToString() %>
        </p>
        <p align="right" style="padding-right: 50px;">
            <b>
                <asp:Label ID="lblName" runat="server" Text="Associate :" Font-Bold="true" ForeColor="#21568c"></asp:Label></b>
            <%= Session["Associate"].ToString() %>
        </p>
        <p align="center">
            <asp:Label ID="lblTotalOrders" runat="server" ForeColor="Black"> </asp:Label>
            <font color="red"> Orders Found On </font>
            <asp:Label ID="lblStartDate" runat="server" ForeColor="Black"></asp:Label>
            to
            <asp:Label ID="lblEndDate" runat="server" ForeColor="Black"></asp:Label>
        </p>
        <p style="padding-left: 50px;">
            <asp:HyperLink ID="hyplnk" runat="server" NavigateUrl="~/CUstomerCare_Main.aspx">Click on for modifying search</asp:HyperLink>
        </p>
        <table width="100%">
            <tr>
                <td align="left" width="10%" style="padding-left: 50px;">
                    <asp:Button ID="btnForward" runat="server" Text="Forward" class="style1" OnClick="btnForward_Click" />
                </td>
                <td align="left" width="60%">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="style1" OnClick="btnUpdate_Click" />
                    &nbsp;&nbsp;&nbsp;
                 <asp:Button ID="btnYellowPagePrint" runat="server" Text="Print Acknowledgement " class="style3" OnClick="btnYellowPagePrint_Click" ValidationGroup="GridviewButtons" />
                    &nbsp;&nbsp;&nbsp;
                </td>
                <td align="left" width="30%">
                    <asp:DropDownList ID="ddlAssociate" runat="server" Height="30px" Width="200px">
                    </asp:DropDownList>&nbsp;
                    <asp:Button ID="btnSearchbyAssociate" CausesValidation="false" runat="server" class="style2" Text="Go" OnClick="btnSearchbyAssociate_Click" />
                </td>
                <td align="left" width="7%"></td>
            </tr>
            <tr>
                <td colspan="4">&nbsp;
                </td>
            </tr>
            <tr>
                <td align="left" width="7%"></td>
               <%-- <td colspan="3">
                    <asp:TextBox ID="txtDate" runat="server" Width="220px" placeholder="MM/DD/YYYY"></asp:TextBox>
                    <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                        TargetControlID="txtDate">
                    </cc1:CalendarExtender>
                    <asp:RegularExpressionValidator ID="regexpName" runat="server"
                        ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                        ControlToValidate="txtDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" OnClick="btnExcel_Click" class="style3" />
                </td>--%>
                <td align="left" width="30%"></td>

            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:GridView ID="GvOrders" runat="server" Width="93%" CellPadding="4"
                        GridLines="None" AutoGenerateColumns="False" OnRowCommand="GvOrders_RowCommand" Font-Size="12px" Font-Names="verdana"
                        AllowPaging="False" AllowSorting="True" OnSorting="GvOrders_Sorting" 
                        PageSize="100">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                        <Columns>
                            <asp:TemplateField HeaderText="OrderNo.">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                        CommandName="ViewOrder" Text='<%#Bind("OrderID") %>'></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" EnableTheming="True" />
                                    <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("OrderId") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Message Forwarded" Visible="false">
                                <ItemTemplate>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/images/reply-icon.gif" Width="16px"
                                        Visible="true" /><asp:Image ID="Image2" runat="server" ImageUrl="~/images/forward-green-icon.gif"
                                            Width="16px" Visible="true" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <%-- <asp:BoundField DataField="TransactionId" HeaderText="Trans.No">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>--%>
                            <asp:BoundField DataField="DeliveryDate1" HeaderText="Delivery Date">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="deliverytiming1" HeaderText="Delivery Timing">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="CustomerName">
                                <ItemTemplate>
                                    <asp:Label ID="lblCusermerName" runat="server" Text='<%# Eval("CustomerFirstName")  + " "+  Eval("CustomerLastName") %>'></asp:Label>
                                    <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                                    <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Order History">
                                <ItemTemplate>
                                    <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:BoundField DataField="RecipientCityName" HeaderText="DeliveryCity">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Modify Order">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkModifyorder" runat="server" CommandName="Modifyorder" CommandArgument='<%#Eval("OrderID") %>'>Modify 
                                        Order</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Courier Details">
                                <ItemTemplate>
                                    <asp:Label ID="lblCourierdetails" runat="server" Text='<% #Bind("CourierId")%>'></asp:Label>
                                    <asp:Label ID="Label1" runat="server" Text='<% #Bind("Comment")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkOrderSatus" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                        Text='<%#Bind("OrderStatus") %>' CommandName="OrderStatus"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                    </asp:GridView>
                    <%--ExportGridView--%>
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
                            <asp:TemplateField HeaderText="Order History">
                                <ItemTemplate>
                                    <asp:HiddenField ID="CustHiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                    <asp:Label ID="lblOrderCount" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
                            <asp:BoundField DataField="CustomerEmail" HeaderText="Email Id" />
                            <asp:BoundField DataField="CustomerPhone" HeaderText="Customer Contact" />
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
                            <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" />
                            <asp:BoundField DataField="PaymentGateway" HeaderText="Payment Gateway" />
                        </Columns>

                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
    <cc1:ModalPopupExtender ID="Button1_ModalPopupExtender" runat="server" DynamicServicePath=""
        Enabled="True" PopupControlID="Panel1" TargetControlID="Button1" CancelControlID="Button3"
        BackgroundCssClass="modalBackground">
    </cc1:ModalPopupExtender>
    <asp:Panel ID="Panel1" runat="server" BorderColor="#990033" BorderWidth="2px">
        <table class="style1" bgcolor="#FFFFCC">
            <tr>
                <td align="center" bgcolor="#FFFF99" colspan="2" style="background-color: #990033; color: #FFFFFF; font-size: large; font-weight: 700;">Update Status
                </td>
            </tr>
            <tr>
                <td class="style5">Order Id:
                </td>
                <td class="style5">
                    <asp:Label ID="Id" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Customer Name:
                </td>
                <td>
                    <asp:TextBox ID="TextBox2" runat="server">
                    </asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>Delivery City:
                </td>
                <td>
                    <asp:TextBox ID="TextBox3" runat="server">
                    </asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>Status:
                </td>
                <td>
                    <asp:TextBox ID="TextBox4" runat="server">
                    </asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
                <td>
                    <asp:Button ID="Button2" runat="server" Text="Update" />
                    <asp:Button ID="Button3" runat="server" Text="Cancel" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="background-color: #990033">&nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
