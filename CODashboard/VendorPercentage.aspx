<%@ Page Title="Vendor Percentage" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="VendorPercentage.aspx.cs" Inherits="CODashboard.VendorPercentage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .style3 {
            width: 38%;
            padding-bottom: 5px;
        }

        .style4 {
            padding-left: 5px;
        }

        .auto-style1 {
            width: 38%;
            height: auto;
        }

        .auto-style2 {
            height: auto;
            padding-left: 5px;
        }

        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 80px;
            margin-bottom: 10px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <div style="width: 90%; margin: 0 auto; padding-top: 30px;">
        <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
        <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">

            <p align="center">
                <asp:Label ID="lblVendorPercentage" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                    Text="Vendor Percentage"></asp:Label>
            </p>

            <tr>
                <td>&nbsp;</td>
                <td>
                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label></td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label1" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Select Brand :
                </td>
                <td height="25" align="left" class="style4">
                    <asp:DropDownList ID="ddlBrands" runat="server" Width="220px" Height="33px" AutoPostBack="True" OnSelectedIndexChanged="ddlBrands_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="lblvendor" runat="server" ForeColor="Red" Text="Please Select Brand" Visible="false"></asp:Label>
                </td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label6" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Percentage :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtPercentage" runat="server" MaxLength="3"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqpercentage" runat="server" Display="Dynamic" ControlToValidate="txtPercentage" ForeColor="Red" ErrorMessage="Percentage Required"></asp:RequiredFieldValidator>
                    <cc1:FilteredTextBoxExtender ID="E3" runat="server" TargetControlID="txtPercentage" FilterType="Numbers">
                    </cc1:FilteredTextBoxExtender>
                </td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label2" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    From Date :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>
                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    (view in MM/dd/yyyy)
                                              
                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                    <br />
                    <asp:Label ID="lblstartdate" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label>
                </td>
            </tr>


            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label4" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    To Date :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    (view in MM/dd/yyyy)
                                              
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgEndDate" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>
                    <br />
                    <asp:Label ID="lblenddate" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td></td>
                 <td align="left" style="padding-left: 5px;">
                    <asp:Button ID="btnAdd" runat="server" class="style1" Text="ADD" Display="Dynamic" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnreset" runat="server" class="style1" Text="RESET" Display="Dynamic" OnClick="btnreset_Click" CausesValidation="false" />
                </td>
            </tr>
        </table>
        <p align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
        </p>
        <br />

        <div id="grdvw" style="width: 85%; margin: 0 auto; padding-top: 10px; color: #21568c;">
            <asp:GridView ID="gvSubCategories" runat="server" Width="100%" CellPadding="4" GridLines="None" OnRowCommand="gvSubCategories_RowCommand"
                AutoGenerateColumns="False">

                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                <Columns>

                    <asp:BoundField DataField="BrandName" HeaderText="Brand Name" ItemStyle-Height="40px">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Percentage" HeaderText="Percentage">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="FromDate" HeaderText="From Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="ToDate" HeaderText="To Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="EditedDate" HeaderText="Edited Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="EditedBy" HeaderText="Edited By">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("BrandId") %>'
                                CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>

                  <%-- <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("SubCategoryId") %>'
                                Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>--%>

                    <%--<asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                            CommandName="DeleteRow" CommandArgument='<%#Eval("SubCategoryId") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>--%>

                </Columns>
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                <FooterStyle BackColor="" ForeColor="white" />
            </asp:GridView>
            <br />
            <br />
        </div>
    </div>

</asp:Content>
