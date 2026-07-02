<%@ Page Title="HomePage Banners" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="HomePage_Banners.aspx.cs" Inherits="CODashboard.HomePage_Banners" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        
        .auto-style2 {
            width: 257px;
            height: 88px;
        }

        .auto-style4 {
            text-align: left;
            width: 416px;
            height: 46px;
        }

        .auto-style5 {
            width: 169px;
            height: 34px;
        }

        .auto-style7 {
            text-align: left;
            height: 28px;
            width: 416px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 90px;
            margin-bottom: 10px;
        }
        .auto-style8 {
            height: 12px;
        }
        .auto-style9 {
            height: 88px;
        }
         input[type="checkbox"] {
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
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div align:"center" style="padding-top: 30px; color: #21568c; width: 100%;  ">
        <p  align="center">
            <asp:Label ID="lblHomePageBanner" Font-Size="20px" align="center" runat="server" Text="Manage Home Page Banners" ForeColor="#21568c"></asp:Label>
        </p>
        <table  width:"100%" cellpadding:"0px" style="color: #21568c;" cellspacing="0" border="0" align="center">
            <tr>
                <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblImageName" runat="server" Text="Banner Name :"></asp:Label></td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtBannerName" runat="server" Style="text-align: left" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ImageName" runat="server" ControlToValidate="txtBannerName" CssClass="failureNotification" ErrorMessage="Enter Image Name"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblBannerImage" runat="server" Text="Banner Image :"></asp:Label>
                    <br />
                </td>
                <td align:"left" style="padding-right: 70px">
                    <asp:FileUpload ID="fupBannerImage" runat="server" />
                    <asp:RequiredFieldValidator ID="BannerImage" runat="server" CssClass="failureNotification" ErrorMessage="Select The Image" ControlToValidate="fupBannerImage"></asp:RequiredFieldValidator>
                    <br />
                </td>
            </tr>
            <tr>
                <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblAltImage" runat="server" Text="Alt Image :"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="txtAltImage" runat="server" TextMode="MultiLine" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="AltImage" runat="server" CssClass="failureNotification" ErrorMessage="Enter Alt of  Image" Style="text-align: center" ControlToValidate="txtAltImage"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblImageLink" runat="server" Text="Image Link :"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="txtImageLink" runat="server" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ImageLink" runat="server" CssClass="failureNotification" ErrorMessage="Enter Image Link" Style="text-align: center" ControlToValidate="txtAltImage"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblPriority" runat="server" Text="Priority :"></asp:Label>
                </td>
                <td class="auto-style7">
                    <asp:DropDownList ID="ddlPriority" runat="server" Height="30px" Width="185px">
                        <asp:ListItem>------Select Priority------</asp:ListItem>
                        <asp:ListItem>1</asp:ListItem>
                        <asp:ListItem>2</asp:ListItem>
                        <asp:ListItem>3</asp:ListItem>
                        <asp:ListItem>4</asp:ListItem>
                        <asp:ListItem>5</asp:ListItem>
                        <asp:ListItem>6</asp:ListItem>
                        <asp:ListItem>7</asp:ListItem>
                        <asp:ListItem>8</asp:ListItem>
                        <asp:ListItem>9</asp:ListItem>
                        <asp:ListItem>10</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlPriority" ErrorMessage="Select Priority" InitialValue="------Select Priority------" CssClass="failureNotification"></asp:RequiredFieldValidator>
                </td>
            </tr>
                <tr>
                <td align:"right" valign:"top" class="auto-style8">
                    <asp:Label ID="lblCity" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    City Name:
                </td>
                <td colspan="2" valign:"top" class="auto-style8">
                    <asp:LinkButton ID="lnkAllCity" runat="server" Style="color: red;" CausesValidation="False" OnClick="lnkAllCity_Click">Select All</asp:LinkButton>
                    <asp:LinkButton ID="lnkRemoveCity" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                        OnClick="lnkRemoveCity_Click">UnCheck All</asp:LinkButton>
                    <asp:CustomValidator ForeColor="Red" ID="CustomValidator1" runat="server" ErrorMessage="Select atleast one City" ClientValidationFunction="ChequarCitySelecciondeTipoModificacion"></asp:CustomValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style9"></td>

                <td align="left" valign="top" class="auto-style2">
                    <div style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                        <asp:CheckBoxList ID="chkCityList" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                        </asp:CheckBoxList>

                    </div>
                </td>

            </tr>
              <td></td>
            <tr>
                <td align="center" style="padding-right: 57px;" colspan="2">
                    <asp:Button ID="btnAdd" class="style1" runat="server" Text="Add" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" class="style1" runat="server" Text="Update" Visible="false" OnClick="btnUpdate_Click" CausesValidation="false" />
                    <asp:Button ID="btnReset" class="style1" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="false" />
                </td>
            </tr>
        </table>
        <p style="width: 670px; text-align: center;">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="New Banner Created Successfully" Style="text-align: center"></asp:Label>
        </p>
    </div>
    <div id="homebanners" style="clear: both; width: 85%; text-align: center; padding: 40px 0px 0px 130px; margin: 0 auto;">
        <asp:GridView ID="gvHomeBanner" runat="server" Width="1000px" AutoGenerateColumns="False" BackColor="White" BorderColor="#cccccc"
            BorderStyle="None" BorderWidth="1px" CellPadding="4"  OnPageIndexChanging="gvHomeBanner_PageIndexChanging" OnRowCommand="gvHomeBanner_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <asp:Image ID="imgButton" runat="server" Height="100px" Width="100px" ImageUrl='<%# Bind("ImageNameUrl") %>' />
                    </ItemTemplate>

                </asp:TemplateField>
                <asp:TemplateField HeaderText="Image Link">
                    <ItemTemplate>
                        <table>
                            <tr>
                                <td style="width: 20px">
                                    <asp:LinkButton ID="lnkImage" runat="server" Text='<%# Eval("imageLink") %>'></asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Banner Name">
                    <ItemTemplate>
                        <asp:Label ID="lblBannerName" runat="server" Text='<%# Eval("imageTitle") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Alt Image Name ">
                    <ItemTemplate>
                        <asp:Label ID="lblAltImageName" runat="server" Text='<%# Eval("altImageTitle") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Priority">
                    <ItemTemplate>
                        <asp:Label ID="lblPriority" runat="server" Text='<%# Eval("priority") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" Text='<%# Bind("ActiveStatus") %>' CommandArgument='<%# Eval("promotionID") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("promotionId") %>'
                            CausesValidation="False">Edit</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); " CommandName="DeleteRow" CommandArgument='<%#Eval("promotionId") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
            <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="center" />
            <RowStyle BackColor="White" ForeColor="#003399" />
            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
            <SortedAscendingCellStyle BackColor="#EDF6F6" />
            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
            <SortedDescendingCellStyle BackColor="#D6DFDF" />
            <SortedDescendingHeaderStyle BackColor="#002876" />
        </asp:GridView>
    </div>
</asp:Content>

