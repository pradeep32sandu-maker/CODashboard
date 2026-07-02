<%@ Page Title="Dropped Customers" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="UnorderCustomers.aspx.cs" Inherits="CODashboard.UnorderCustomers" %>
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
                    <asp:Label ID="lblDeclinedCustomers" Font-Size="20px" runat="server" ForeColor="#21568c" Text="Declined Orders List"></asp:Label>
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

                        <%--<asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtStartDate" Type="Date" ForeColor="Red"
                            ControlToValidate="txtEndDate" ErrorMessage="End date must be greater than or equal to start date" Display="Dynamic"
                            Operator="GreaterThanEqual"></asp:CompareValidator>--%>

                    </td>
                    
                </tr>
  <%--          <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style1">
                    <asp:Label ID="lblSLNo" runat="server" Text="SL No :"></asp:Label></td>
                <td align="left" style="padding-right: 9px;">
                    <asp:Label ID="lblSLNo1" runat="server" Font-Bold="True"></asp:Label></td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;" class="auto-style1">
                    <asp:Label ID="lblRemarks" runat="server" Text="Customer Remarks :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" ValidationGroup="LoginUserValidationGroup"
                        CausesValidation="false" Height="53px" Width="238px"></asp:TextBox>

                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Button ID="btnAddRemarks" runat="server" Text="Add Remarks" class="style1" OnClick="btnAddRemarks_Click" Visible="false" /></td>
                <td></td>
            </tr>--%>
            <tr>
                <td class="auto-style1"></td>
                <td>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="GvUnOrder" runat="server" Width="98%" CellPadding="4" BackColor="White" BorderColor="#cccccc"
                        BorderStyle="None" BorderWidth="1px" AutoGenerateColumns="False" Height="32px" OnRowCommand="GvUnOrder_RowCommand">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="White" ForeColor="#003399" />
                        <Columns>
                            <asp:TemplateField HeaderText="SL No.">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkOrderNo" runat="server" CommandArgument='<%#Eval("OrderID") %>'
                                        CommandName="ViewOrder" Text='<%#Bind("SNo") %>'></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <%--<asp:BoundField DataField="CustomerName" HeaderText="Customer Name">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>--%>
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
                            <asp:TemplateField HeaderText="Order Count" HeaderStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                    <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Order Timing" HeaderStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <p>
                                        <b>Date:</b>
                                        <asp:Label ID="lblDate" runat="server" Text='<%# Bind("OrderedDate") %>'></asp:Label>
                                    </p>
                                    <b>Time:</b>
                                    <asp:Label ID="lblTime" runat="server" Text='<%# Bind("ordertime") %>'></asp:Label>
                                </ItemTemplate>

                                <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText=" Customer Remarks">
                                <ItemTemplate>
                                     <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Text='<%# Eval("remarks") %>' Width="200px" ForeColor="#CC0000"></asp:TextBox>
                                    <br>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Update" OnClick="lnkEdit_Click"></asp:LinkButton>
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
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
