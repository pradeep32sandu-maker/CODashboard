<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageDeliveryPerson.aspx.cs" Inherits="CODashboard.ManageDeliveryPerson" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="head">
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
            Width: 160px;
            margin: 0px 0px 8px 68px;
        }

        .style3 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 23px;
            Width: 110px;
            margin: 0px 0px 8px 68px;
        }

        .style4 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 23px;
            Width: 110px;
            margin: 0px 0px 8px 8px;
        }

        label {
            /*display: block;*/
            margin-bottom: 5px;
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
            width: 54%;
            height: 50%;
            padding: 16px;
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

        .auto-style3 {
            width: 326px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <script type="text/javascript">
        var blink = function () {
            $('#MainContent_recievedcount').toggle();
        };
        $(document).ready(function () {
            setInterval(blink, 500);
        });
    </script>


    <script type="text/javascript">
        function Validate(sender, args) {
            var gridView = document.getElementById("<%=gvOrdersdelivered.ClientID %>");
            var checkBoxes = gridView.getElementsByTagName("input");
            for (var i = 0; i < checkBoxes.length; i++) {
                if (checkBoxes[i].type == "checkbox" && checkBoxes[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
    </script>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 10px;">
        <fieldset style="width: 600px">
            <legend style="color: #21568c;"><b>SEARCH CRITERIA</b></legend>
            <table align="center">
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>Order No :</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtOrderNo" runat="server" Width="206px"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="btnSearchOrderNo" Text="Search" runat="server" OnClick="btnSearchOrderNo_Click" class="style1" />
                        <asp:Label ID="lblMsg" ForeColor="red" Visible="False" Text="Provide an Order No."
                            runat="server"></asp:Label>

                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>StartDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtStartDate" runat="server" Width="206px"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;" />
                        &nbsp;{MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate"
                            Font-Size="Small" ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="regexpName" runat="server" ErrorMessage="This Format does not validate."
                            ForeColor="Red" Font-Size="Small" ControlToValidate="txtStartDate" Display="Dynamic"
                            ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    </td>
                </tr>
                <tr>
                    <td style="color: #21568c;" align="right">
                        <b>EndDate :</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtEndDate" runat="server" Width="206px"></asp:TextBox>
                    </td>
                    <td valign="middle" style="font-size: x-small">
                        <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;" />
                        &nbsp;{MM/DD/YYYY}
                        <cc1:CalendarExtender ID="ccCalendar2" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEndDate"
                            Font-Size="Small" ForeColor="Red" ErrorMessage="End Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="This Format does not validate."
                            ForeColor="Red" Font-Size="Small" ControlToValidate="txtEndDate" Display="Dynamic"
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
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" class="style1" />
                    </td>
                </tr>

            </table>

            <asp:Label ID="Label3" runat="server" Text="Total orders:"></asp:Label>

            <asp:Label ID="lblTotalOrders" runat="server" ForeColor="Red"></asp:Label>

            <asp:Label ID="lblFutureOrders" runat="server" Visible="false"></asp:Label>
        </fieldset>

        <div id="recievedcount" runat="server" visible="false" style="color: white; background-color: red; width: 116px; margin-bottom: 13px; position: fixed; top: 209px; right: 46px">
            <asp:Label ID="lblrecievedcount" runat="server"></asp:Label></div>
    </div>


    <div id="closeimage">
        <a href="javascript:void(0)" onclick="document.getElementById('MainContent_light').style.display='none';">
            <img id="img1" src="/images/close.png" /></a>
    </div>


    <div align="center">
        <asp:GridView Visible="false" ID="gvOrdersdelivered" runat="server" CellPadding="4" Width="90%" Font-Names="verdana" Font-Size="12px"
            GridLines="Both" AutoGenerateColumns="False" AllowPaging="false" RowStyle-BorderColor="White"
            PageSize="100" OnRowCommand="gvOrdersdelivered_RowCommand">
            <FooterStyle BackColor="" ForeColor="white" />
            <RowStyle BackColor="#6f91b7" ForeColor="#000" HorizontalAlign="left" />
            <Columns>
                <asp:TemplateField HeaderText="Ord.No">
                    <ItemTemplate>
                        <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("OrderID") %>' />
                        <asp:HiddenField ID="HiddenField3" runat="server" Value='<%#Eval("sno") %>' />
                        <asp:LinkButton ID="lnkOrderId" runat="server" CommandName="ViewOrder"
                            CommandArgument='<%#Eval("OrderID") %>' Text='<%#Bind("sno") %>' CausesValidation="false"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>

                <%--<asp:TemplateField HeaderText="Invoice No">
                    <ItemTemplate>
                        <asp:Label ID="lblInvoice" runat="server" Text='<%#Eval("sno")%>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>--%>


                <asp:TemplateField HeaderText="SenderName">
                    <ItemTemplate>
                        <asp:Label ID="lblSender" runat="server" Text='<%#Eval("CustomerFirstName") +" "+ Eval("CustomerLastName") %>'></asp:Label>
                        <br />
                        <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Recipient Name" HeaderStyle-HorizontalAlign="Left">
                    <ItemTemplate>
                        <p>
                            <b>Name:</b>
                            <asp:Label ID="lblRecpName" runat="server" Text='<%#Eval("RecipientFirstName")+" "+ Eval("RecipientLastName") %>'></asp:Label>
                        </p>
                         <p>
                            <b>Phone:</b>
                            <asp:Label ID="lblReceipientPhoneNumber" runat="server" Text='<%#Eval("RecipientMobilePhone")%>'></asp:Label>
                        </p>
                        
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" Width="200px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Recipient Address">
                    <ItemTemplate>
                         <p>
                            <b>Address:</b>
                            <asp:Label ID="lblAddress" runat="server" Text='<%# Bind("RecipientAddress1") %>'></asp:Label>
                        </p>
                         <p>
                            <b>Land Mark:</b>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("RecipientLandMark") %>'></asp:Label>
                        </p>
                        
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                    <ItemStyle HorizontalAlign="Left" Width="200px" />
                </asp:TemplateField>

                <asp:BoundField DataField="DeliveryDate" HeaderText="DlvryDate" />
                <asp:TemplateField HeaderText="DlvryTime">
                    <ItemTemplate>
                        <asp:Label ID="lblDeliveryTime" runat="server" Text='<%#Bind("DeliveryTiming") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkOrderStatus" runat="server" CommandName="OrderStatus" CommandArgument='<%#Eval("OrderID") %>'
                            Text='<%#Bind("OrderStatus") %>'></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
            </Columns>
            <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
            <HeaderStyle BackColor="#012C5F" ForeColor="White" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
        </asp:GridView>
    </div>
</asp:Content>

