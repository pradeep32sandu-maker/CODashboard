<%@ Page Title="Associate_Main" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Associate_Main.aspx.cs" Inherits="CODashboard.Associate_Main" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="head">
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
            var gridView = document.getElementById("<%=gvNewOrders.ClientID %>");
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
                    <td align="right" style="color: #21568c; padding-left: 20px;">
                        <%--<b>Search Based on :</b>--%>
                        <asp:Label ID="lblSearchBased" runat="server" Text="Search Based on :" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="color: Red;" align="left">
                        <asp:RadioButton ID="rdbtnDeliveryDate" runat="server" Text="Delivery Date" Font-Bold="true" Style="margin: 0px; padding: 0px;"
                            GroupName="Recived" Checked="True" />
                        <asp:RadioButton ID="rdbtnRecivedDate" runat="server" Text="Received Date" Font-Bold="true" Style="margin: 0px; padding: 0px;"
                            GroupName="Recived" />
                    </td>
                </tr>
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
        </fieldset>

        <div id="recievedcount" runat="server" visible="false" style="color:white;background-color:red;width:19px;margin-bottom:13px;position:fixed;top:304px;right:46px"> <asp:Label ID="lblrecievedcount" runat="server"></asp:Label></div>
    </div>
    <div id="light" runat="server" visible="false" class="white_content">
        <table align="center">
            <tr>
                <td align="right" style="font-weight: bold">Order Id's:</td>
                <td align="left" style="font-weight: bold">
                    <asp:TextBox ID="txtorderid" Width="618" Height="129" Placeholder="Enter Invoice Numbers" runat="server" TextMode="MultiLine" class="frmfield"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right" style="font-weight: bold">OrderStatus :
                </td>
                <td align="left" style="font-weight: bold">
                    <asp:DropDownList ID="ddlOrderStatus" Width="619" Height="31" runat="server">
                    </asp:DropDownList>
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
                                <asp:Button ID="btnsendmail" Width="87" Height="28" runat="server" Text="Submit" OnClick="btnsendmail_Click" />

                            </td>
                            <td><a href="javascript:void(0)" onclick="document.getElementById('MainContent_light').style.display='none';">
                                <img id="img2" width="72px" height="20px" src="/images/statusclose.jpg" /></a>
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



    <div id="routeorders" runat="server" visible="false" class="white_content">
        <table align="center">
            <tr>
                <td align="right" style="font-weight: bold">Order Id's:</td>
                <td align="left" style="font-weight: bold">
                    <asp:TextBox ID="txtrouteorders" Width="618" Height="129" Placeholder="Enter Invoice Numbers" runat="server" TextMode="MultiLine" class="frmfield"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right" style="font-weight: bold">Route To :
                </td>
                <td align="left" style="font-weight: bold">
                    <asp:DropDownList ID="ddlbakeryassociates" Width="619" Height="31" runat="server">
                         <asp:ListItem Value="SELECT">---SELECT BAKERY--- </asp:ListItem>
                        <asp:ListItem Value="AMEERPET">AMEERPET BAKERY</asp:ListItem>
                        <asp:ListItem Value="KUKATPALLY">KUKATPALLY BAKERY</asp:ListItem>
                        <asp:ListItem Value="MADHAPUR">MADHAPUR BAKERY</asp:ListItem>
                        
                         
                       
                    </asp:DropDownList>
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
                                <asp:Button ID="btnroutesubmit" Width="87" Height="28" runat="server" Text="Submit" OnClick="btnroutesubmit_Click" />

                            </td>
                            <td><a href="javascript:void(0)" onclick="document.getElementById('MainContent_routeorders').style.display='none';">
                                <img id="img3" width="72px" height="20px" src="/images/statusclose.jpg" /></a>
                            </td>
                        </tr>
                    </table>
                </td>

            </tr>

            <tr>
                <td colspan="2" align="center" style="color: black; font-weight: bold">
                    <asp:Label runat="server" ID="lblordersrouted"></asp:Label></td>
            </tr>

        </table>

       

    </div>





    <div>
        <table style="color: #003399; height: 28px; width: 88%;">
            <tr>
                <td align="left">
                    <asp:Button ID="btnUpdate" Visible="false" runat="server" Text="UPDATE" class="style3" OnClick="btnUpdate_Click" />
                </td>
                <td>
                    <asp:Button ID="btnForward" runat="server" Text="FORWARD" Visible="false" class="style4" OnClick="btnForward_Click" ValidationGroup="GridviewButtons" />
                </td>
                <td align="left">
                    <asp:Button ID="btnYellowPagePrint" runat="server" Text="Print Acknowledgement " class="style2" OnClick="btnYellowPagePrint_Click" ValidationGroup="GridviewButtons" />
                </td>
                <td align="left">
                    <asp:Button ID="btnGreetings" runat="server" Text="Print Greetings Card " class="style2" OnClick="btnGreetings_Click" ValidationGroup="GridviewButtons" />
                </td>
                <td align="center">
                    <asp:Label ID="lblFutureOrders" runat="server" Visible="false"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblCount" runat="server" ForeColor="Red"></asp:Label>
                    <%--<asp:Label ID="lblStartDate" runat="server" ForeColor="Red"></asp:Label>
                    <asp:Label ID="lblEndDate" runat="server" ForeColor="Red"></asp:Label>--%>
                </td>

                <td align="right">
                    <asp:Button ID="btndeliveredstatus" Text="Change Status" class="style3" runat="server" OnClick="btndeliveredstatus_Click" />
                </td>
                 <td align="right">
                    <asp:Button ID="btnrouteorders" Text="Route Orders" class="style3" runat="server" OnClick="btnrouteorders_Click" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center">
        <asp:GridView Visible="false" ID="gvNewOrders" runat="server" CellPadding="4" Width="90%" Font-Names="verdana" Font-Size="12px"
            GridLines="Both" AutoGenerateColumns="False" AllowPaging="false" RowStyle-BorderColor="White"
            PageSize="100" OnPageIndexChanging="gvNewOrders_PageIndexChanging" OnRowCommand="gvNewOrders_RowCommand">
            <FooterStyle BackColor="" ForeColor="white" />
            <RowStyle BackColor="#6f91b7" ForeColor="#000" HorizontalAlign="left" />
            <Columns>
                <%--<asp:TemplateField>
                    <ItemTemplate>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <%--<asp:TemplateField HeaderText="S.NO">
                    <ItemTemplate>
                        <asp:Label ID="lblSerialNo" runat="server" Text='<%# Bind("SerialNo") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Ord.No">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                        <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("OrderID") %>' />
                        <asp:HiddenField ID="HiddenField3" runat="server" Value='<%#Eval("sno") %>' />
                        <asp:LinkButton ID="lnkOrderId" runat="server" CommandName="ViewOrder"
                            CommandArgument='<%#Eval("OrderID") %>' Text='<%#Bind("OrderID") %>' CausesValidation="false"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Invoice No">
                    <ItemTemplate>
                        <asp:Label ID="lblInvoice" runat="server" Text='<%#Eval("sno")%>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Sender">
                    <ItemTemplate>
                        <asp:Label ID="lblSender" runat="server" Text='<%#Eval("CustomerFirstName") +" "+ Eval("CustomerLastName") %>'></asp:Label>
                        <br />
                        <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Deli.City">
                    <ItemTemplate>
                        <asp:Label ID="lblDeliveryCity" runat="server" Text='<%#Eval("RecipientCityName")%>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Rcipnt">
                    <ItemTemplate>
                        <asp:Label ID="lblRecipient" runat="server" Text='<%#Eval("RecipientFirstName")+" "+ Eval("RecipientLastName") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="100px"/>
                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="GiftItms">
                    <ItemTemplate>
                        <asp:PlaceHolder ID="placeholdgiftitems" runat="server"></asp:PlaceHolder>
                        <br />
                        Shipping :<asp:Label ID="lblshippingcost" runat="server" Text='<%#Bind("ShippingCost") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" Width="500px" />
                    <ItemStyle HorizontalAlign="Left" Width="500px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="OrderFwdEmail">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderFwdEmail" runat="server" Text='<%#Eval("OrderForwardedEmail")%>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Left" Width="200px" />
                    <ItemStyle HorizontalAlign="Left" />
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

