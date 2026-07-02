<%@ Page Title="FinanceMain" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="FinanceMain.aspx.cs" Inherits="CODashboard.FinanceMain" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <script lang="javascript" type="text/javascript">
        function validation() {
            //debugger;
            var str = "";
            if (Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txtStartDate").value) > Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txttodate").value)) {
                str = str + ", End Date Must Be Greater Start From Date";
            }
            if (str != "") {
                alert("" + str.substring(1) + ".");
                return false;
            }
            return false;
        }
    </script>

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
            margin: 2px;
            font-size:13px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div align="center" style="width: 100%; margin: 0 auto; padding-top: 10px; color: #21568c;">
        <%--<p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text="Finance Main"></asp:Label>
        </p>--%>

        <fieldset style="width: 600px;">
            <legend style="color: #21568c; text-align: center;"><b>FINANCE MAIN</b></legend>
            <div style="width: 100%;">
                <%--<div style="text-align: center; padding-top: 15px; padding-left: 140px;">--%>
                <div style="text-align: center; font-size: x-small;">
                    <asp:Label ID="lblfromdate" runat="server" Text="Start Date :" Font-Size="11px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>

                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    &nbsp; {MM/DD/YYYY}

                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                    <br />
                    <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate" Font-Size="Small"
                        ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="regexpName" runat="server"
                        ErrorMessage="This Format does not validate." ForeColor="Red" Font-Size="Small"
                        ControlToValidate="txtStartDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                </div>
                <div style="text-align: center;font-size: x-small;">
                    <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="11px" Font-Bold="true"></asp:Label>
                    <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    &nbsp; {MM/DD/YYYY}

                        <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                            PopupButtonID="imgEndDate">
                        </cc1:CalendarExtender>
                    <%--<asp:CompareValidator ID="CompareValidatordf1" runat="server" ErrorMessage="Value is not allowed"
                                Type="Date" ControlToValidate="txttodate" Operator="GreaterThan"></asp:CompareValidator>--%>
                </div>
                <%--</div>--%>
                <div style="padding-top: 25px; text-align: center; color:red;">
                    <asp:RadioButton ID="rdbtnDeliverdOrders" runat="server" Text="Delivery Date" Font-Bold="False"
                        Font-Size="11px" GroupName="Recived" />
                    <asp:RadioButton ID="rdbtnRecivedOrders" runat="server" Text="Ordered Date" Font-Bold="False"
                        Font-Size="11px" GroupName="Recived" />
                </div>
                <div style="padding-top: 14px; text-align: center;">
                    <asp:Label ID="Label1" runat="server" Text="Select A Particular Associate To Get His Particular Orders"
                        Font-Bold="true" Font-Size="11px"></asp:Label><br />
                    <asp:DropDownList ID="ddlassociates" runat="server" Height="30px" Width="220px" AppendDataBoundItems="True">
                        <asp:ListItem Selected="1">All</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div style="padding-top: 11px; text-align: center;">
                    <asp:Button ID="btnsubmit" runat="server" Text="Summary" OnClick="btnsubmit_click" class="style1"
                        OnClientClick=" return validation(); " />
                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Search Orders" class="style1"
                        OnClientClick=" return validation(); " />
                </div>

            </div>
        </fieldset>

        <div style="width: 100%;">
            <div id="associateorders" runat="server" style="clear: both; padding-top: 17px;">
                <div style="text-align: center">
                    <div id="divtoplbls" runat="server">
                        <asp:Label ID="Label2" Visible="false" Font-Bold="true" runat="server" Font-Size="12px"
                            Text="Search Based On :"></asp:Label>
                        <asp:Label ID="srch" runat="server" Font-Size="12px" ForeColor="#8B4513"></asp:Label>&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Label3" runat="server" Font-Bold="true" Visible="false" Font-Size="12px"
                                Text="No Of Orders:"></asp:Label>
                        <asp:Label ID="nooford" runat="server" Font-Size="12px" ForeColor="#8B4513"></asp:Label>&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Label4" runat="server" Font-Bold="true" Visible="false" Font-Size="12px"
                                Text="TotalAmount:"></asp:Label>
                        <asp:Label ID="lblttlamnt" runat="server" Font-Size="12px" ForeColor="#8B4513"></asp:Label>
                    </div>
                    <asp:Label ID="lblmsg" runat="server" Visible="false" Text="No Orders Related To Your Search"
                        ForeColor="#A0522D" Font-Bold="true" Font-Size="12px"></asp:Label>
                    <br />
                      <p><b style="color:Red">Note:</b> Refund amount is deducted automatically from the finance interface</p>
                    <%--  <asp:GridView ID="GVAssociate" runat="server" Width="226px" AllowSorting="false"
                            AutoGenerateColumns="False" BorderWidth="0px" CellPadding="4" BorderStyle="Ridge"
                            CellSpacing="0" GridLines="none" HorizontalAlign="Left" Font-Names="Tahoma" Style="margin-top: 0px">
                            <RowStyle BackColor="#ffffff" Width="100%" Height="29px" Font-Size="12px" Font-Bold="false"
                                HorizontalAlign="Center" />
                            <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                            <HeaderStyle BackColor="MidnightBlue" ForeColor="White" />
                            <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                            <Columns>
                               
                            </Columns>
                            <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="center" />
                        </asp:GridView>--%>
                </div>
                <div align="center">
                    <asp:GridView ID="GVOrders" runat="server" Width="90%" AllowSorting="false" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana"
                        BorderWidth="0px" CellPadding="4" BorderStyle="Ridge" CellSpacing="0" GridLines="none"
                        HorizontalAlign="center">
                        <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" HorizontalAlign="Left" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                        <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                        <Columns>
                            <asp:BoundField HeaderText="Associate Name" DataField="AssociateName" />
                            <asp:BoundField HeaderText="Location" DataField="RecipientCityName" />
                            <asp:BoundField HeaderText="No Of Orders" DataField="Orders" />
                            <asp:BoundField HeaderText="Order Amount" DataField="Totalamount" />
                            <asp:BoundField HeaderText="Shipping Amount" DataField="ShippingCost" />
                            <asp:BoundField HeaderText="DeliveryTimingRate" DataField="DeliveryTimingRate" />
                        </Columns>
                        <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Right" />
                    </asp:GridView>
                </div>
            </div>
            <br />
            <div id="totals" runat="server" style="clear: both; border: 1px;">
                <br />
                <div style="float: left; width: 462px; height: 15px;">
                    <asp:Label ID="lbltotal" runat="server" Text="Total" ForeColor="Red" Font-Bold="true"
                        Visible="false" Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: center; height: 21px; width: 97px;">
                    <asp:Label ID="lblorders" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: center; margin-left: 81px; height: 21px; width: 103px;">
                    <asp:Label ID="ttlamnt" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: left; margin-left: 60px; text-align: center; width: 99px;">
                    <asp:Label ID="ttlshpngamnt" runat="server" Font-Bold="true" ForeColor="Red"
                        Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: left; margin-left: 100px; text-align: center; width: 130px;">
                    <asp:Label ID="lbldeltimingrate" runat="server" Font-Bold="true" ForeColor="Red"
                        Font-Size="14px"></asp:Label>
                </div>
                &nbsp;
            </div>
            <div id="orders" runat="server" style="text-align: center;">
                <asp:Label ID="lblserch1" Visible="false" Font-Bold="true" runat="server" Font-Size="12px"
                    Text="Search Based On :"></asp:Label>
                <asp:Label ID="lbldte" runat="server" Font-Size="12px" ForeColor="#8B4513"></asp:Label>
                &nbsp;
                <asp:Label ID="Label5" runat="server" Visible="false" Text="No of Orders :"
                        Font-Bold="true" Font-Size="12px"></asp:Label>
                    <asp:Label ID="lblmsg1" runat="server" Visible="false" Font-Size="12px" ForeColor="Red"></asp:Label>
                <br /><br />
                <asp:GridView ID="GVOrderDetails" runat="server" Width="90%" AllowSorting="true" Font-Size="12px" Font-Names="verdana"
                    AutoGenerateColumns="False" PageSize="200" BorderWidth="0px" AllowPaging="True"
                    CellPadding="4" BorderStyle="Ridge" CellSpacing="1" GridLines="Both" HorizontalAlign="center"
                    OnSorting="GridView3_Sorting" OnPageIndexChanging="GVOrderDetails_PageIndexChanging">
                    <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="11px" />
                    <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" HorizontalAlign="Left" />
                    <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                    <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                    <Columns>
                        <asp:TemplateField HeaderText="Order Id" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                &nbsp;<a class="mediumbluelink" href="javascript:details_window=window.open('../Cust_orderdetails.aspx?ord=<%#DataBinder.Eval(Container, "DataItem.OrderId") %>','details_window','height=400,width=450,top=200,left=250,scrollbars=1,resizable=1,toolbar=1,location=1,menubar=1');details_window.focus()">
                                    <%#DataBinder.Eval(Container, "DataItem.OrderId") %></a>&nbsp;
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Transaction Id" DataField="TransactionId" />
                        <asp:BoundField HeaderText="City" DataField="RecipientCityName" />
                        <asp:BoundField HeaderText="Delivery Date" DataField="DeliveryDate" />
                        <asp:BoundField HeaderText="Delivery Time" DataField="deliverytiming1" />
                        <asp:BoundField HeaderText="price" DataField="price" />
                        <asp:BoundField HeaderText="Qty" DataField="Quantity" />
                        <asp:BoundField HeaderText="S.Cost" DataField="ShippingCost" />
                        <asp:TemplateField HeaderText="Total Amount" HeaderStyle-HorizontalAlign="Left">
                            <ItemStyle ForeColor="Red" HorizontalAlign="Left" Font-Size="11px" />
                            <ItemTemplate>
                                ₹&nbsp<%# DataBinder.Eval(Container.DataItem, "TotalAmount") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Order Status" DataField="OrderStatus" />
                        <asp:TemplateField HeaderText="Order History" HeaderStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                                <asp:Label ID="lblOrderHistory" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle BackColor="#012c5f" ForeColor="White" HorizontalAlign="center" />
                </asp:GridView>
                <input id="hidSortKey" type="hidden" runat="server">
                <input id="hidOrderKey" type="hidden" runat="server">
            </div>
        </div>
        </center>
    </div>
</asp:Content>

