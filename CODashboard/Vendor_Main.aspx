<%@ Page Title="Manage Vendor" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Vendor_Main.aspx.cs" Inherits="CODashboard.Vendor_Main" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 23px;
            Width: 60px;
            margin-bottom: 8px;
            font-size: 13px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 23px;
            Width: 80px;
            margin: 0px 0px 8px 68px;
        }

        label {
            /*display: block;*/
            margin-bottom: 5px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>

    <div align="center" style="padding-top: 10px;">
        <fieldset style="width: 600px">
            <legend style="color: #21568c;"><b>SEARCH CRITERIA</b></legend>
            <table align="center">
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>StartDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;" />
                        &nbsp;{MM/DD/YYYY}
                   
                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>EndDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtEndDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtEndDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;" />
                        &nbsp;{MM/DD/YYYY}
                        <cc1:CalendarExtender
                            ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>

                    </td>
                </tr>
            </table>
            <table width="100%">

                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right" style="color: #21568c; padding-left: 20px;">
                        <asp:Label ID="lblSearchBased" runat="server" Text="Search Based on :" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="color: Red;" align="left">
                        <asp:RadioButton ID="rdbtnDeliverdOrders" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" Checked="True" />
                        <asp:RadioButton ID="rdbtnRecivedOrders" runat="server" Text="Receive Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnSearchOrders" runat="server" Text="Search" OnClick="btnSearchOrders_Click" class="style1" />
                    </td>
                </tr>
                 <tr>
                    <td colspan="2">
                        <p style="text-align:center;"> <asp:Button ID="btnExcel" Visible="false" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div align="center" style="padding-top: 10px; color:#21568c;">
        <table width="100%">
            <tr>
                <td align="left">
                    <%--<asp:Button ID="btnUpdateSatus" runat="server" Text="Update" OnClick="btnUpdateSatus_Click" />--%>
                </td>
                <td align="center" style="padding-bottom:10px;">
                    <asp:Label ID="lblCount" runat="server"></asp:Label><asp:Label ID="lblStartDate"
                        runat="server"></asp:Label>
                    <asp:Label ID="lblEndDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:GridView ID="GvOrders" runat="server" Width="90%" CellPadding="4" Font-Names="verdana" Font-Size="12px"
                        GridLines="Both" AutoGenerateColumns="False" AllowPaging="false" PageSize="100" RowStyle-BorderColor="White"
                        OnPageIndexChanging="GvOrders_PageIndexChanging" OnRowCommand="GvOrders_RowCommand">
                        <FooterStyle BackColor="" ForeColor="white" />
                        <RowStyle BackColor="#6f91b7" ForeColor="#000" HorizontalAlign="left" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO">
                                <ItemTemplate>
                                    <asp:Label ID="lblSerialNo" runat="server" Text='<%#Bind("SNo") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText=" Ord.No">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkOrderId" runat="server" CommandName="ViewOrder" 
                                        CommandArgument='<%#Eval("OrderID") %>' Text='<%#Bind("OrderID") %>'></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sender" ItemStyle-CssClass="align-left">
                                <ItemTemplate>
                                    <asp:Label ID="lblSender" runat="server" Text='<%#Bind("FullName") %>'></asp:Label>
                                    <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                                    <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                </ItemTemplate>
                                <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Deli.City" ItemStyle-CssClass="align-left">
                                <ItemTemplate>
                                    <asp:Label ID="lblDeliveryCity" runat="server" Text='<%#Bind("RecipientCityName") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Recipient" ItemStyle-CssClass="align-left">
                                <ItemTemplate>
                                    <asp:Label ID="lblRecipient" runat="server" Text='<%#Bind("ReciFullName") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="DeliveryDate" HeaderText="DeliveryDate" />
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkupdate" runat="server" CommandName="OrderStatus" CommandArgument='<%#Eval("OrderID") %>'
                                        Text='<% #Bind("CourierId")%>' Visible="false"></asp:LinkButton>
                                    <asp:Label ID="Label1" runat="server" Text='<% #Bind("Comment")%>'></asp:Label>
                                    <asp:LinkButton ID="lnkOrderStatus" runat="server" CommandName="OrderStatus" CommandArgument='<%#Eval("OrderID") %>'
                                        Text="Enter Courier Details"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle ForeColor="Black" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012C5F" ForeColor="White" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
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
                    <asp:BoundField DataField="OrderID" HeaderText="Order Id" />
                    <asp:BoundField DataField="FullName" HeaderText="Customer Name" />
                    <asp:BoundField DataField="CustomerEmail" HeaderText="Email Id" />
                    <asp:BoundField DataField="ReciFullName" HeaderText="Recepient Name" />
                    <asp:BoundField DataField="RecipientMobilePhone" HeaderText="Recipient Mobile" />
                    <asp:BoundField DataField="RecipientAddress" HeaderText="Recipient Address" />
                    <asp:BoundField DataField="RecipientCityName" HeaderText="Recipient City" />
                    <asp:BoundField DataField="RecipientZipCode" HeaderText="Recipient Zip Code" />
                     <asp:BoundField DataField="Message" HeaderText="Message" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Order Date" />
                    <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date" />
                    <asp:BoundField DataField="DeliveryTiming1" HeaderText="Delivery Timing" />
                    <asp:TemplateField HeaderText="Products & Quantity" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="placeholdgiftitemss" runat="server"></asp:PlaceHolder>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" Width="140px" />
                    </asp:TemplateField>
                     <asp:BoundField DataField="CourierId" HeaderText="Tracking Id" />
                     <asp:BoundField DataField="Comment" HeaderText="Courier Name" />

                </Columns>

            </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
