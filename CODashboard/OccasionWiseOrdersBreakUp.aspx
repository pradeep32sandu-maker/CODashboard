<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="OccasionWiseOrdersBreakUp.aspx.cs" Inherits="CODashboard.OccasionWiseOrdersBreakUp" %>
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

        .auto-style4 {
            width: 478px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 20px; width: 100%; color: #21568c;">
        <table width="90%" align="center">
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lblCategoryWiseSales" Font-Size="20px" runat="server" ForeColor="#21568c" Text="Occasion Wise Orders Break-Up"></asp:Label><br />
                    <br />
                </td>
            </tr>
               <tr>
                    <td colspan="2" style="color: Red;text-align: center;">
                    <asp:RadioButton ID="rdoRecivedDate" runat="server" Text="Receive Date" Font-Bold="true"
                            GroupName="Recived" />
                        <asp:RadioButton ID="rdoDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true"
                            GroupName="Recived" />
                    </td>
                </tr>
            <tr>
                <td style="color: #21568c;" align="right" class="auto-style4">
                    <b>Category Name :</b>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlOccasionList" runat="server" Height="30px" Width="220px">
                        <asp:ListItem Value="Select Occasion" Text="Select Occasion"></asp:ListItem>
                        <asp:ListItem Value="Birthday" Text="Birthday"></asp:ListItem>
                        <asp:ListItem Value="Enagement" Text="Enagement"></asp:ListItem>
                        <asp:ListItem Value="Congratulations" Text="Congratulations"></asp:ListItem>
                        <asp:ListItem Value="Anniversary" Text="Anniversary"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="auto-style4" align="right">
                    <asp:Label ID="lblfromdate" runat="server" Text="From Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                        TargetControlID="txtStartDate">
                    </cc1:CalendarExtender>

                </td>
                <td align="Center">
                    <asp:Label ID="lblToDate" runat="server" Text="To Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                        PopupButtonID="imgEndDate">
                    </cc1:CalendarExtender>

                    <br />
                </td>

            </tr>
            <tr>
                <td class="auto-style4" align="right">
                    <asp:Label ID="Label1" runat="server" Text="Compare with From Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtBStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                    <asp:Image ID="imgBStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgBStartDate" CssClass="cal_Theme1"
                        TargetControlID="txtBStartDate">
                    </cc1:CalendarExtender>

                </td>
                <td align="Center">
                    <asp:Label ID="Label2" runat="server" Text="To Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtBEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                    <asp:Image ID="imgBEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />

                    <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="MM/dd/yyyy" TargetControlID="txtBEndDate" CssClass="cal_Theme1"
                        PopupButtonID="imgBEndDate">
                    </cc1:CalendarExtender>

                    <br />
                </td>

            </tr>
            <tr>
                <td align="center" colspan="2">
                    <asp:Button ID="btnSearchOrders" runat="server" Text="Search" class="style1" OnClick="btnSearchOrders_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style4"></td>
                <td>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td align="center" colspan="2">
                    <p style="text-align: center;">
                        <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">&nbsp;</td>
            </tr>


        </table>
        <asp:Table ID="tbl" runat="server" Style="text-align: center; border: 1px solid black; border-color: inherit; border-width: 1px; height: 160px; width: 755px;">
            <asp:TableRow>
                <asp:TableCell Style="background-color: #4CAF50; color: white;">Duration</asp:TableCell>
                <asp:TableCell Style="background-color: #4CAF50; color: white;">Total Order</asp:TableCell>
                <asp:TableCell Style="background-color: #4CAF50; color: white;">Total Revenue</asp:TableCell>
                 <asp:TableCell Style="background-color: #4CAF50; color: white;">Avg Revenue</asp:TableCell>
            </asp:TableRow>

            <asp:TableRow Style="text-align: center; border: 1px solid black">
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblAtimeSpan" runat="server"></asp:Label></asp:TableCell>
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblAqty" runat="server"></asp:Label></asp:TableCell>
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblASales" runat="server"></asp:Label></asp:TableCell>
                  <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblAAvg" runat="server"></asp:Label></asp:TableCell>
            </asp:TableRow>
            <asp:TableRow Style="text-align: center; border: 1px solid black">
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblBtimeSpan" runat="server"></asp:Label></asp:TableCell>
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblBqty" runat="server"></asp:Label></asp:TableCell>
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblBSales" runat="server"></asp:Label></asp:TableCell>
                <asp:TableCell Style="text-align: center; border: 1px solid black;">
                    <asp:Label ID="lblBAvg" runat="server"></asp:Label></asp:TableCell>
            </asp:TableRow>
           
        </asp:Table>
        <%--<table id="tbl" runat="server" style="text-align:center; border:1px solid black; border-color:inherit; border-width: 1px; height: 160px; width:755px;">
            <tr>
                <td style="background-color: #4CAF50;color: white;">Duration</td>
                <td style="background-color: #4CAF50;color: white;">Total Order</td>
                <td style="background-color: #4CAF50;color: white;">Total Revenue</td>
            </tr>
            <tr style="text-align:center;border:1px solid black";>
                <td style="text-align:center;border:1px solid black";><asp:Label ID="lblAtimeSpan" runat="server"></asp:Label></td>
                <td style="text-align:center;border:1px solid black";> <asp:Label ID="lblAqty" runat="server"></asp:Label></td>
                <td style="text-align:center;border:1px solid black";><asp:Label ID="lblASales" runat="server"></asp:Label></td>
                
                
            </tr>
             <tr style="text-align:center;border:1px solid black";>
                <td style="text-align:center;border:1px solid black";><asp:Label ID="lblBtimeSpan" runat="server"></asp:Label></td>
                <td style="text-align:center;border:1px solid black";> <asp:Label ID="lblBqty" runat="server"></asp:Label></td>
                <td style="text-align:center;border:1px solid black";><asp:Label ID="lblBSales" runat="server"></asp:Label></td>
            </tr>
            <tr>
                 <td style="background-color: #4CAF50;color: white;">Growth </td>
                <td style="text-align:center;border:1px solid black;"><asp:Label ID="lblGrowthQty" runat="server"></asp:Label></td>
                <td style="text-align:center;border:1px solid black;"><asp:Label ID="lblGrowthSale" runat="server"></asp:Label></td>
            </tr>
        <%--</table>--%>
    </div>
</asp:Content>
