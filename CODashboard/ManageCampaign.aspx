<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCampaign.aspx.cs" Inherits="CODashboard.ManageCampaign" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />
    <style type="text/css">
        .style1
        {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }
    </style>
    <style type="text/css">
        .style3
        {
            width: 38%;
            padding-bottom: 5px;
        }

        .style4
        {
            padding-left: 5px;
        }

        .auto-style1
        {
            width: 38%;
            height: auto;
        }

        .auto-style2
        {
            height: auto;
            padding-left: 5px;
        }

        .style5
        {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 80px;
            margin-bottom: 10px;
        }

        .style1
        {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }


        input[type="checkbox"]
        {
            margin: 14px -55px -24px 100px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div style="width: 910px; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageCampaign" Font-Size="20px" runat="server" Text="Manage Campaign Coupons" ForeColor="#21568c"></asp:Label>
        </p>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
        <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblCampaignName" runat="server" Text="Campaign Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtCampaignName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="CampaignName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtCampaignName" ErrorMessage="Enter Campaign Name" ToolTip="Select Campaign Name"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblCouponName" runat="server" Text="Coupon Code :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtCouponName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqCouponName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtCouponName" ErrorMessage="Enter Coupon Code" ToolTip="Enter Coupon Code"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="fltTxtBox" runat="server" TargetControlID="txtCouponName" FilterType="LowercaseLetters,Numbers" InvalidChars="<>" ValidChars="._-@">
                        </cc1:FilteredTextBoxExtender>
                </td>
            </tr>
            <tr>
                <td align="right">
                <span style="color: Red;">*</span>
                    <asp:Label ID="lblDiscount" runat="server" Text="Discount Percentage :"></asp:Label>

                </td>
                <td align="left">
                    <asp:TextBox ID="txtDiscount" runat="server"></asp:TextBox>
                    <%-- <asp:RequiredFieldValidator ID="reqdiscount" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtDiscount" ErrorMessage="Enter Discount Amount" ToolTip="Enter Discount Amount"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>--%>


                </td>

            </tr>
            <tr id="trFlatAmount" runat="server" visible="false">
                <td align="right">
                    <asp:Label ID="lblFlatAmount" runat="server" Text="Flat Amount :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtFlatAmount" runat="server"></asp:TextBox>


                </td>

            </tr>
            <tr>
                <td align="right">
                    
                    <asp:Label ID="lblStartDate" runat="server" Text="Select Start Date :"></asp:Label>
                </td>
                <td align="left">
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
                <td align="right">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblEndDate" runat="server" Text="Select End Date :"></asp:Label>
                </td>
                <td style="text-align: left">
                    <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgEndDate" CssClass="cal_Theme1"
                        TargetControlID="txtEndDate">
                    </cc1:CalendarExtender>
                    <asp:RegularExpressionValidator ID="regexpName1" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtEndDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                    <br />
                </td>
            </tr>
        
                    <tr>
                        <td align="right"><span style="color: red">*</span>Select Category:</td>

                        <td align="left" valign="top" class="auto-style2">
                            <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="True" Height="30px" Width="220px" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            </asp:DropDownList>
                            <br />
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divCake" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllCake" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllCake_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoCake" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoCake_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkCakeSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divFlower" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllFlower" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllFlower_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoFlower" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoFlower_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkFlowerSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divChocolate" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllChocolate" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllChocolate_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoChocolate" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoChocolate_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkChocolateSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divFruit" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllFruit" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllFruit_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoFruit" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoFruit_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkFruitSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divSweet" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllSweet" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllSweet_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoSweet" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoSweet_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkSweetSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td align="left" valign="top" class="auto-style2">
                            <div id="divGift" runat="server" visible="false" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllGift" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllGift_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoGift" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoGift_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkGiftSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>

                        <td id="divSnack" runat="server" visible="false" align="left" valign="top" class="auto-style2">
                            <div style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                                <asp:LinkButton ID="LnkAllSnack" runat="server" Style="color: red;" CausesValidation="False" OnClick="LnkAllSnack_Click">Select All</asp:LinkButton>
                                <asp:LinkButton ID="LnkNoSnack" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                                    OnClick="LnkNoSnack_Click">UnCheck All</asp:LinkButton>
                                <asp:CheckBoxList ID="chkSanckSubCategorylist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                                </asp:CheckBoxList>
                            </div>
                            <asp:Label ID="focusSnack" runat="server"></asp:Label>
                            <br />
                        </td>
                    </tr>
              </table>
                </ContentTemplate>
            </asp:UpdatePanel>

              <asp:UpdateProgress ID="UpdateProgress2" runat="server">


                                    <ProgressTemplate>
                                        <div id="WaitImage">
                                            Please Wait
                <br />
                                            <img src="/images/712.GIF" alt="Countryoven Page Load Icon" />
                                        </div>

                                    </ProgressTemplate>

                                </asp:UpdateProgress>
         <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">
            <tr align="center">
                <td style="padding-right: 25px" align="center" colspan="2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" class="style1" ValidationGroup="LoginUserValidationGroup" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="style1"
                        ValidationGroup="LoginUserValidationGroup" OnClick="btnUpdate_Click" Visible="false" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="style1"
                        OnClick="btnReset_Click" />
                </td>
            </tr>
        </table>
        <p style="width: 674px; height: 25px" align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="New Campaign Created Successfully"></asp:Label>
            <br />
        </p>
        <asp:GridView ID="gvCampaign" runat="server" Width="90%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
            AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvCampaign_RowCommand"
            OnPageIndexChanging="gvCampaign_PageIndexChanging"
            OnSelectedIndexChanged="gvCampaign_SelectedIndexChanged">
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
            <Columns>
                <asp:BoundField DataField="sno" HeaderText="ID">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                 <asp:BoundField DataField="CampaignName" ItemStyle-Width="10%" HeaderText="Campaign Name">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="CouponCode" HeaderText="Coupon Code">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="Discount" HeaderText="Dis">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <%--  <asp:BoundField DataField="SubcategoryId" ItemStyle-Width="10%" HeaderStyle-Width="10%" ItemStyle-Wrap="true" HeaderText="SubcategoryId">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>--%>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Valid period">
                    <ItemTemplate>
                        From:
                        <asp:Label ID="lblStartDate" runat="server" Text='<%# Bind("StartDate") %>'></asp:Label><br />
                        To:
                        <asp:Label ID="lblEndDate" runat="server" Text='<%# Bind("EndDate") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:TemplateField>
                <%--  <asp:BoundField DataField="CreatedBy" HeaderText="CreatedBy">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="CreatedDate" HeaderText="CreatedDate">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="EditDate" HeaderText="EditDate">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="EditedBy" HeaderText="EditedBy">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>--%>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("sno") %>'
                            Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("sno") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); " CommandName="DeleteRow" CommandArgument='<%#Eval("sno") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns>
            <PagerSettings PreviousPageImageUrl="~/Dashboard/ManageCampaign.aspx.cs" />
            <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
            <FooterStyle BackColor="" ForeColor="white" />
        </asp:GridView>
    </div>
</asp:Content>
