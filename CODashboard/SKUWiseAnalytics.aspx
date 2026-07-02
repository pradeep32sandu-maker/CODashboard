<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SKUWiseAnalytics.aspx.cs" Inherits="CODashboard.SKUWiseAnalytics" %>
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
        .auto-style1 {
            width: 206px;
        }
        .auto-style2 {
            width: 151px;
        }
        .auto-style3 {
            width: 156px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 10px;">
        <fieldset style="width: 864px;">
            <legend style="color: #21568c;"><b>SKU Wise Analytics</b></legend>
            <table align="center">
                 <tr>
                    <td colspan="4" style="color: Red;text-align: center;">
                    <asp:RadioButton ID="rdoRecivedDate" runat="server" Text="Receive Date" Font-Bold="true"
                            GroupName="Recived" />
                        <asp:RadioButton ID="rdoDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
                  <tr>
                    <td style="color: #21568c;" align="right" class="auto-style2">
                        <b>Category Name :</b>
                    </td>
                    <td class="auto-style1">
                        <asp:DropDownList ID="ddlCategory" runat="server" Height="30px" Width="220px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="font-family: Verdana; padding-bottom: 15px; font-size: 11px; text-align: center;">
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right" class="auto-style2">
                        <b>StartDate :</b>
                    </td>
                    <td align="left" class="auto-style1">
                        <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small" class="auto-style3">
                        <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />
                        &nbsp; {MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regexpName" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right" class="auto-style2">
                        <b>EndDate :</b>
                    </td>
                    <td align="left" class="auto-style1">
                        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small" class="auto-style3">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />
                        &nbsp; {MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>
                        <%--<asp:CompareValidator ID="cmpDate" runat="server" 
                            ControlToValidate="txtEndDate" ControlToCompare="txtStartDate" 
                            Operator="GreaterThanEqual" Display="Dynamic" 
                            ErrorMessage="End Date should be greater than equal to Start Date" Type="Date"></asp:CompareValidator>--%>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEndDate" Font-Size="Small"
                            ForeColor="Red" ErrorMessage="End Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                            ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                            ControlToValidate="txtEndDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
            </table>
            <table width="100%">
               
              
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnSearchOrders" runat="server" Text="Search" class="style1" OnClick="btnSearchOrders_Click" />
                    </td>
                    </tr>
                     <tr>
                    <td colspan="2">
                        <p style="text-align:center;"> <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                    </td>
                </tr>
                     <tr>
                <td colspan="4" align="center">
                    <asp:GridView ID="GvOrders" runat="server" Width="98%" CellPadding="4"
                        GridLines="None" AutoGenerateColumns="False" Font-Size="14px" Font-Names="verdana"
                        AllowPaging="True" AllowSorting="True" 
                        Height="246px" OnPageIndexChanging="GvOrders_PageIndexChanging"  PageSize="20" >
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                        <Columns>
                              <asp:TemplateField HeaderText="Product Image" HeaderStyle-Font-Size="Small">
                            <ItemTemplate>
                                <img alt="" src="<%#Getfoldername (DataBinder.Eval(Container,"DataItem.SmallImage").ToString()) %>" height="100" width="100" />
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:BoundField DataField="ProductID" HeaderText="Product Id">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Qty" HeaderText="Qty">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                             <asp:BoundField DataField="Price" HeaderText="Price">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Ordervalue" HeaderText="Total Revenue">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                             <asp:BoundField DataField="RecipientCityName" HeaderText="CityName">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                    </asp:GridView>
                </td>
            </tr>
            </table>
        </fieldset>
    </div>
    <div>
    </div>
</asp:Content>
