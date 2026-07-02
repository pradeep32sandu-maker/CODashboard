<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="DeliveryTimingBlock.aspx.cs" Inherits="CODashboard.DeliveryTimingBlock" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 90px;
            margin: 0px 0px 10px 10px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 100px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div align="center" style="padding-top: 30px; color: #21568c; width: 100%;">
            <p align="center">
                <asp:Label ID="lblManageCities" Font-Size="20px" align="center" ForeColor="#21568c"
                    runat="server" Text="DeliveryTiming Block"></asp:Label>
            </p>
            <table width="100%" align="center" class="style3">
            <tr>
                <td  align="right" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblPlace" runat="server" Text="Place :" Font-Bold="True"></asp:Label><br />
                </td>
                <td  align="left" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblPlace1" runat="server" Font-Bold="True"></asp:Label><br />
                </td>
            </tr>
            <tr>
                <td  align="right" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblRemarks" runat="server" Text="Select Block Time :" Font-Bold="True"></asp:Label>
                                    </td>
                <td  align="left">
                    <asp:DropDownList ID="DdlTime" runat="server" Height="30px" Width="163px">
                        <asp:ListItem Enabled="true" Text="Choose Block Time" Value="-1"></asp:ListItem>
                       
                       <asp:ListItem Text="6:00 am" Value="6"></asp:ListItem>
                         <asp:ListItem Text="7:00 am" Value="7"></asp:ListItem>
                         <asp:ListItem Text="8:00 am" Value="8"></asp:ListItem>


                        <asp:ListItem Text="9:00 am" Value="9"></asp:ListItem>
                        <asp:ListItem Text="10:00 am " Value="10"></asp:ListItem>
                        <asp:ListItem Text="11:00 am" Value="11"></asp:ListItem>
                        <asp:ListItem Text="12:00 Noon" Value="12"></asp:ListItem>
                        <asp:ListItem Text="1:00 pm" Value="13"></asp:ListItem>
                        <asp:ListItem Text="2:00 pm" Value="14"></asp:ListItem>
                        <asp:ListItem Text="3:00 pm" Value="15"></asp:ListItem>
                        <asp:ListItem Text="4:00 pm" Value="16"></asp:ListItem>
                        <asp:ListItem Text="5:00 pm" Value="17"></asp:ListItem>
                        <asp:ListItem Text="6:00 pm" Value="18"></asp:ListItem>
                        <asp:ListItem Text="7:00 pm" Value="19"></asp:ListItem>
                        <asp:ListItem Text="8:00 pm" Value="20"></asp:ListItem>
                        <%--<asp:ListItem Text="21" Value="21"></asp:ListItem>
                        <asp:ListItem Text="22" Value="22"></asp:ListItem>
                        <asp:ListItem Text="23" Value="23"></asp:ListItem>
                        <asp:ListItem Text="24" Value="24"></asp:ListItem>--%>
                    </asp:DropDownList>
                </td>

            </tr>
                 <tr>
                <td  align="right" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblReasonName" runat="server" Text="Reason :" Font-Bold="True"></asp:Label><br />
                </td>
                <td  align="left" style="padding-right: 9px;" class="style6">
                    <asp:TextBox ID="txtBlockReason" TextMode="MultiLine" runat="server" Visible="false"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqReason" ValidationGroup="vgUpdateTime" runat="server" ErrorMessage="Please Enter Reason" ForeColor="Red" ControlToValidate="txtBlockReason"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Button ID="btnUpdateTime" ValidationGroup="vgUpdateTime" runat="server" Text="Update Time" OnClick="btnUpdateTime_Click" class="style2"
                        Visible="false" />
                    
                    </td>
            </tr>
            <tr>
                
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label><br />
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:GridView ID="GvSameDayTime" runat="server" Width="90%" CellPadding="4" ForeColor="#333333"
                        AutoGenerateColumns="False" Height="30px" OnRowCommand="GvSameDayTime_RowCommand"
                        RowStyle-Wrap="true" OnSelectedIndexChanged="GvSameDayTime_SelectedIndexChanged">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="" ForeColor="#333333" />
                        <Columns>
                            <asp:TemplateField HeaderText="City Id">
                                <ItemTemplate>
                                    <asp:Label ID="lblSno" runat="server" Text='<%#Bind("CityId") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="City Name">
                                <ItemTemplate>
                                    <b><asp:Label ID="lblPlace" runat="server" Text='<%#Bind("CityName") %>' ForeColor="#CC0000"></asp:Label></b>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Associate Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblPlace1" runat="server" Text='<%#Bind("AssociateName") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sameday Delivery ">
                                <ItemTemplate>
                                    <asp:Label ID="lblTime" runat="server" Text='<%#Bind("BlockTime") %>' ForeColor="#CC0000"></asp:Label>
                                    <asp:LinkButton ID="lnkEditForTimingBlock" runat="server" CommandName="EditRow" Text="&nbsp;&nbsp;Edit" CommandArgument='<%#Eval("CityId") %>'
                                        CausesValidation="False"></asp:LinkButton>
                                    <%-- <asp:Label ID="lbl24Hours" Text="(24&nbsp;Hours&nbsp;Format)" runat="server"></asp:Label>--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Mid Night Delivery">
                                <ItemTemplate>
                                    <%--<asp:Label ID="lblMidnight" runat="server" Text='<%#Bind("midnight") %>' ForeColor="#CC0000"></asp:Label>--%>
                             <asp:LinkButton ID="lnkDeliverytime" runat="server" CommandName="Midnight" CommandArgument='<%#Eval("CityId") %>'
                                Text='<%#Bind("Midnight") %>' CausesValidation="False">                          
                            </asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Modified Date & Time">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedDate" runat="server" Text='<%#Bind("UpdatedDate") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
<%--                            <asp:TemplateField HeaderText="Updated&nbsp;By">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedBy" runat="server" Text='<%#Bind("UpdatedBy") %>' ForeColor="#CC0000"></asp:Label><br />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Timing Exclusive Dates">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRowForTimingBlock" Text="Edit" CommandArgument='<%#Eval("CityId") %>'
                                        PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'  CausesValidation ="False"  ></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Stop Exclusive Dates">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditStopDelivery" runat="server" CommandName="StopDeliveryDates" Text="Edit" CommandArgument='<%#Eval("CityId") %>'
                                    PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'  CausesValidation="False"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" />
                        <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
       
        <table id="Scroll" width="100%" align="center" class="style3">
            <p align="center" style="padding-top: 30px;">
                <asp:Label ID="lblHeaderName" Font-Size="20px" align="center" ForeColor="#21568c"
                    runat="server" Text="Timing Delivery Block Date List"></asp:Label>
            </p>
            <tr align="center">
                <td  align="right" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblCityName" runat="server" Text="City Name: " Font-Bold="True"></asp:Label><br />
                </td>
                <td  align="left" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblcityNames" runat="server" Font-Bold="True"></asp:Label><br />
                </td>
            </tr>
            <tr>
                <td  align="right">
                    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
                    <asp:Label ID="lblfromdate" runat="server" Text="Select Date :" Font-Size="13px" Font-Bold="true"></asp:Label>
                </td>
                <td  align="left">
                    <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>

                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                  
                    <asp:RegularExpressionValidator ID="regexpName" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtStartDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    <br />
                </td>

            </tr>
            <tr>
                <td  align="right">
                    <asp:Label ID="lblReason" runat="server" Text="Reason :" Font-Bold="True"></asp:Label>
                </td>
                <td  align="left"">
                    <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" ValidationGroup="LoginUserValidationGroup"
                        CausesValidation="false" Height="53px" Width="238px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                      <asp:Button ID="btnAddDate" runat="server" Text="Add Date" OnClick="btnAddDate_Click" class="style1" />
                    <asp:Button ID="btnUpdateDate" runat="server" Text="Update Date" OnClick="btnUpdateDate_Click" CausesValidation="False" class="style1" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" class="style1" />
                    
                </td>
            </tr>
            <tr>
                <td></td>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Label ID="Label4" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Label ID="lblMsg1" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label><br /><br />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:GridView ID="gvTimingDelivery" runat="server" Width="98%" CellPadding="4" ForeColor="#333333"
                        AutoGenerateColumns="False" Height="30px" OnRowCommand="gvTimingDelivery_RowCommand"
                        RowStyle-Wrap="true">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="" ForeColor="#333333" />
                        <Columns>
                            <asp:TemplateField HeaderText="SL&nbsp;No.">
                                <ItemTemplate>
                                    <asp:Label ID="lblSno" runat="server" Text='<%#Bind("SNo") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="City&nbsp;Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblName" runat="server" Text='<%#Bind("CityName") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Blocking&nbsp;Date">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#Bind("Date1") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reason">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedDate" runat="server" Text='<%#Bind("reason") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Updated&nbsp;By">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedBy" runat="server" Text='<%#Bind("UpdatedBy") %>' ForeColor="#CC0000"></asp:Label><br /><br />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("SNo") %>'
                                        PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'  CausesValidation="False"></asp:LinkButton>&nbsp;&nbsp;
                                    <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                                    CommandName="DeleteRow" CommandArgument='<%#Eval("SNo") %>' PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'    CausesValidation="False">Delete</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" />
                        <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                    </asp:GridView>
                </td>
            </tr>
        </table>



        <%--<table id="tblStopDelivery" width="100%" align="center" class="style3">
            <p align="center" style="padding-top: 30px;">
                <asp:Label ID="lblStopDelivery" Font-Size="20px" align="center" ForeColor="#21568c"
                    runat="server" Text="Stop Delivery Dates List"></asp:Label>
            </p>
            <tr align="center">
                <td  align="right" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblStopDeliveryCityLabel" runat="server" Text="City Name: " Font-Bold="True"></asp:Label><br />
                </td>
                <td  align="left" style="padding-right: 9px;" class="style6">
                    <asp:Label ID="lblStopDeliveryCityName" runat="server" Font-Bold="True"></asp:Label><br />
                </td>
            </tr>
            <tr>
                <td  align="right">
                    <cc1:ToolkitScriptManager ID="ToolkitScriptManager2" runat="server"></cc1:ToolkitScriptManager>
                    <asp:Label ID="lblStopDeliveryDate" runat="server" Text="Select Date :" Font-Size="13px" Font-Bold="true"></asp:Label>
                </td>
                <td  align="left">
                    <asp:TextBox ID="txtStopDeliveryDate" runat="server"></asp:TextBox>

                    <asp:Image ID="Image1" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                  
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtStartDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    <br />
                </td>

            </tr>
            <tr>
                <td  align="right">
                    <asp:Label ID="Label7" runat="server" Text="Reason :" Font-Bold="True"></asp:Label>
                </td>
                <td  align="left"">
                    <asp:TextBox ID="txtStopDeliveryReason" runat="server" TextMode="MultiLine" ValidationGroup="LoginUserValidationGroup"
                        CausesValidation="false" Height="53px" Width="238px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                      <asp:Button ID="btnStopDeliveryAddDate" runat="server" Text="Add Date" class="style1" OnClick="lblStopDeliveryAddDate_Click" />
                    <asp:Button ID="btnStopDeliveryUpdateDate" runat="server" Text="Update Date"  CausesValidation="False" class="style1" OnClick="lblStopDeliveryUpdateDate_Click" />
                    
                </td>
            </tr>
            <tr>
                <td></td>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Label ID="lblStopDeliveryMessage" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Label ID="lblStopDeliveryMessage1" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label><br /><br />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:GridView ID="GVStopDelivery" runat="server" Width="98%" CellPadding="4" ForeColor="#333333"
                        AutoGenerateColumns="False" Height="30px" OnRowCommand="GVStopDelivery_RowCommand"
                        RowStyle-Wrap="true">
                        <FooterStyle BackColor="" ForeColor="#333333" />
                        <RowStyle BackColor="" ForeColor="#333333" />
                        <Columns>
                            <asp:TemplateField HeaderText="SL&nbsp;No.">
                                <ItemTemplate>
                                    <asp:Label ID="lblSno" runat="server" Text='<%#Bind("SNo") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Blocking&nbsp;Date">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#Bind("Date1") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reason">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedDate" runat="server" Text='<%#Bind("reason") %>' ForeColor="#CC0000"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Updated&nbsp;By">
                                <ItemTemplate>
                                    <asp:Label ID="lblUpdatedBy" runat="server" Text='<%#Bind("UpdatedBy") %>' ForeColor="#CC0000"></asp:Label><br /><br />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit Date" CommandArgument='<%#Eval("SNo") %>'
                                        CausesValidation="False"></asp:LinkButton>&nbsp;&nbsp;
                                    <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                                    CommandName="DeleteRow" CommandArgument='<%#Eval("SNo") %>' CausesValidation="False">Remove&nbsp;Date</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle ForeColor="#333333" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" />
                        <AlternatingRowStyle ForeColor="Black" BackColor="Lavender" />
                    </asp:GridView>
                </td>
            </tr>
        </table>--%>
         

    </div>


</asp:Content>


