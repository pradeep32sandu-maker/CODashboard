<%@ Page Title="Procurement" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Procurement.aspx.cs" Inherits="CODashboard.Procurement" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
            margin: 0px 0px 8px 5px;
            font-size: 13px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 20px;
            Width: 120px;
            margin: 0px 0px 5px 15px;
            font-size: 12px;
        }

        input[type="checkbox"] {
            width: 80px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <script lang="javascript" type="text/javascript">
        function validation() {
            //debugger;


            var now = new Date();
            var str = "";
            //if((Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txtStartDate").value) > now) || (Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txttodate").value) > now))
            //{
            //    str=str+ ", Selected Dates should be less than Todays Date "
            //}
            if (Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txtStartDate").value) > Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txttodate").value)) {
                str = str + ", End Date Must Be Greater Start From Date";
            }
            if (str != "") {
                alert("" + str.substring(1) + ".");
                return false;
            }
        }
    </script>
    <div style="text-align: center; width: 100%;">
        <div style="clear: both; font-size: 13px; padding: 10px 0px 10px 0px; color: #21568c; text-align: center;">
            <table align="center">
                <tr align="center">
                    <td style="font-size: 13px; font-weight: bold">
                        <b>Start Date</b> :
                                    <asp:Label ID="lblsdate" runat="server"></asp:Label>
                    </td>
                    <td style="font-size: 13px; padding-left: 10px; font-weight: bold">
                        <b>Till Date </b>:
                                    <asp:Label ID="lbledate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div style="clear: both; text-align: left;">
            <table align="center" style="color: White" border="0">
                <tr>
                    <td bgcolor="SteelBlue">
                        <table border="0" width="770px">
                            <tr>
                                <td style="font-size: 11px; font-weight: bold">Cakes
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Flowers
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Combos
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Confectionary
                                </td>
                                 <td style="font-size: 11px; font-weight: bold">Gifts
                                </td>
                                 <td style="font-size: 11px; font-weight: bold">Others
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Addon Product
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Custom Product
                                </td>
                                <td style="font-size: 11px; font-weight: bold">Total
                                </td>
                            </tr>
                            <tr style="color: Black">
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblcakes" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblFlowers" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblCombos" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblConfectionary" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblGifts" runat="server"></asp:Label>
                                </td>
                                 <td bgcolor="#ffffff">
                                    <asp:Label ID="lblOthers" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblAddon" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lblcustomprod" runat="server"></asp:Label>
                                </td>
                                <td bgcolor="#ffffff">
                                    <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <br />
        <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
        <table align="center" style="color: #21568c;">
            <tr>
                <td align="right">
                    <b>Start Date :</b>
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
                <td align="left" style="font-size: x-small">
                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    &nbsp;(MM/DD/YYYY)
                   
                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <b>End Date :</b>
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
                <td align="left" style="font-size: x-small">
                    <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px"
                        Style="margin: -13px 0px 0px 2px;" />
                    &nbsp;(MM/DD/YYYY)
                        <cc1:CalendarExtender
                            ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>

                </td>
            </tr>
        </table>
        <br />
        <div style="text-align: center; color: #21568c;">
            <asp:Label ID="lblAssociates" runat="server">Select Associates :</asp:Label>&nbsp;
            <asp:DropDownList ID="ddlassociates" runat="server" Height="30px" Width="220px" AppendDataBoundItems="True">
                <asp:ListItem>All</asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlassociates" Font-Size="Small" Display="Dynamic"
                ForeColor="Red" InitialValue="Select Associate" ValidationGroup="Procurement" ErrorMessage="Select Associate"></asp:RequiredFieldValidator>
            <asp:Button ID="btnsubmit" runat="server" Text="Procurement" class="style1" ValidationGroup="Procurement" OnClick="btnsubmit_Click" />
        </div>

        <div align="center" style="margin-top: 25px; width: 100%;">
            <asp:Label ID="lblmessage" ForeColor="Red" runat="server" Visible="false" Font-Bold="true"
                Font-Size="13px"></asp:Label>
            <br />
            <br />
            <div id="chkproductprice" style="clear: both; font-size: 13px; padding: 0px 0px 10px 60px; text-align: left;">
                <asp:LinkButton ID="LinkButton1" runat="server" Text="Check All" OnClick="btnSelectAll_Click" Visible="true" CausesValidation="false" />&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;
                        <asp:LinkButton ID="LinkButton2" runat="server" Text="Uncheck All" OnClick="btndeselectall_Click" Visible="true" CausesValidation="false"></asp:LinkButton>
                <asp:Button ID="btntotal" runat="server" Text="Total Product Cost" OnClick="btntotal_Click" Visible="true" class="style2" CausesValidation="false" />
                &nbsp;
                <asp:Label ID="ltotl" runat="server" Font-Bold="true" Font-Size="Medium" ForeColor="Green" Visible="false" Text=""></asp:Label><br />
            </div>
            <div align="center" style="clear: both; font-size: 13px; text-align: left; width: 92%;">
                <asp:GridView ID="gvFinanceOrders" PageSize="200" runat="server" Width="100%" AllowSorting="false" Font-Size="12px" Font-Names="verdana"
                    AutoGenerateColumns="False" BorderWidth="0px" AllowPaging="true" CellPadding="4"
                    BorderStyle="Ridge" CellSpacing="0" GridLines="none"
                    OnPageIndexChanging="gvFinanceOrders_PageIndexChanging">
                    <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                    <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                    <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                    <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                    <Columns>
                        <asp:TemplateField HeaderText="CheckBox" HeaderStyle-Font-Size="Small">
                            <ItemTemplate>
                                <asp:CheckBox ID="check1" runat="server" />
                            </ItemTemplate>
                            <ControlStyle Width="20px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Order Id" DataField="OrderId" HeaderStyle-Font-Size="Small" />
                        <asp:TemplateField HeaderText="Image" HeaderStyle-Font-Size="Small">
                            <ItemTemplate>
                                <img alt="" src="<%#Getfoldername (DataBinder.Eval(Container,"DataItem.SmallImage").ToString()) %>" height="60" width="60" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Product Name" DataField="ProductName" HeaderStyle-Width="200px"
                            HeaderStyle-Font-Size="Small" />
                        <asp:BoundField HeaderText="Product Id" DataField="ProductId"
                            HeaderStyle-Font-Size="Small" />
                        <asp:BoundField HeaderText="Product Cost" DataField="netcost"
                            HeaderStyle-Font-Size="Small" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity"
                            HeaderStyle-Font-Size="Small" />
                        <asp:BoundField HeaderText="Order Value" DataField="TotalAmount"
                            HeaderStyle-Font-Size="Small" />
                    </Columns>
                    <PagerSettings PreviousPageImageUrl="~/Dashboard/ManageUSSubCategories.aspx.cs" />
                    <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                    <FooterStyle BackColor="" HorizontalAlign="Center" ForeColor="white" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

