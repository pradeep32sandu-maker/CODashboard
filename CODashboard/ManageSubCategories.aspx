<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageSubCategories.aspx.cs" Inherits="CODashboard.ManageSubCategories" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="height: auto; width: 1000px;color: #21568c; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblmanagesubCategories" runat="server" Font-Size="20px" Text="Manage Sub Categories" ForeColor="#21568c"></asp:Label>
        </p>
        <table width="100%" align="center" cellpadding="2px" cellspacing="2px">
            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblCategoryName" runat="server" Text="Category Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlCategoryName" OnSelectedIndexChanged="ddlCategoryName_SelectedIndexChanged" Height="30px"
                        runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                    <br />
                    <asp:RequiredFieldValidator ID="reqSubCategoryname" runat="server" ControlToValidate="ddlCategoryName"
                        ErrorMessage="Select Category Name" InitialValue="Select CategoryName" CssClass="failureNotification"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblSubCategoryName" runat="server" Text="SubCategory Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtSubCategoryName" runat="server" ValidationGroup="LoginUserValidationGroup"
                        CausesValidation="false"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="reqTxtSubCategory" runat="server" ControlToValidate="txtSubCategoryName"
                        CssClass="failureNotification" ErrorMessage="Select SubCategoryName" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblSubCategoryImage" runat="server" Text="SubCategory Image :"></asp:Label>
                </td>
                <td align="left" style="padding-bottom:10px;">
                    <asp:FileUpload ID="fupSubCategoryImage" runat="server" />
                </td>

            </tr>
            <tr>
                <td align="right">
                       <span style="color: Red">*</span>
                    <asp:Label ID="lblSEOSubCategoryName" runat="server" Text="SEOSubCategoryName  :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtSEOSubCategoryName" runat="server" ValidationGroup="LoginUserValidationGroup"
                        CausesValidation="false" ></asp:TextBox>
                     <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSEOSubCategoryName"
                        CssClass="failureNotification" ErrorMessage="Select SEOSubCategoryName" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>

            </tr>
            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                    <asp:Button ID="btnAddSubCategory" runat="server" class="style1" Text="Add SubCategory" OnClick="btnAddSubCategory_Click" />
                    <asp:Button ID="btnReset" runat="server" class="style2" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" />
                </td>
            </tr>

            <tr>
                <td style="text-align: center;" class="style5" colspan="2">
                <p> <span style="color: Red">*</span>Please update associate percentage for the new subcategory added for all the associates</p>
                    </td>
            </tr>
        </table>
        <p align="center" style="margin-bottom: 25px;">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
        </p>

        <asp:GridView ID="gvSubCategories" runat="server" Width="90%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
            AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvSubCategories_RowCommand"
            OnPageIndexChanging="gvSubCategories_PageIndexChanging">
            <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            <Columns>
                <asp:BoundField DataField="SubCategoryId" HeaderText="SubCategoryId">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px"
                            ImageUrl='<%#Bind("ImageNameUrl") %>'></asp:Image>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SubCategoryName">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkCategoryName" runat="server" CommandArgument='<%#Eval("SubCategoryId") %>'
                            CommandName="ViewSubCategories" Text='<%#Bind("SubCategoryName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:BoundField DataField="SEOSubCategoryName" HeaderText="SEOSubCategoryName">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="CreatedBy" HeaderText="CreatedBy">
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
                </asp:BoundField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("SubCategoryId") %>'
                            Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("SubCategoryId") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                            CommandName="DeleteRow" CommandArgument='<%#Eval("SubCategoryId") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns>
            <PagerSettings PreviousPageImageUrl="~/Admin/ManageUSSubCategories.aspx.cs" />
            <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
            <FooterStyle BackColor="" ForeColor="white" />
        </asp:GridView>
    </div>
</asp:Content>
<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .style5 {
            padding-left: 24px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 135px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 80px;
        }
    </style>
</asp:Content>
