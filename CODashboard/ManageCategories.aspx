<%@ Page Title="ManageCategories" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCategories.aspx.cs" Inherits="CODashboard.ManageCategories" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="height: auto; width: 1000px; color: #21568c; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageCategories" Font-Size="20px" runat="server" Text="Manage Categories" ForeColor="#21568c"></asp:Label>
        </p>
        <table width="50%" align="center" cellpadding="2px" cellspacing="2px">
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblCategoryName" runat="server" Text="Category Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtCategoryName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="CategoryName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtCategoryName" ErrorMessage="Enter Category Name" ToolTip="Select Category Name"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblCategoryImage" runat="server" Text="Category Image :"></asp:Label>
                </td>
                <td align="left" style="padding-right: 70px; padding-bottom: 10px;">
                    <asp:FileUpload ID="fupCategoryImage" runat="server" />
                    <br />
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblDescription" runat="server" Text="Seo Category Name:"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtSeoCategoryName" runat="server" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="SeoCategoryName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtSeoCategoryName" ErrorMessage="Enter SeoCategory Name" ToolTip="Select SeoCategory Name"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>

            </tr>
            
            
            <tr align="center">
                <td style="padding-right: 25px" align="center" colspan="2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" class="style1"
                        ValidationGroup="LoginUserValidationGroup" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="style1"
                        ValidationGroup="LoginUserValidationGroup" Visible="false" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="style1"
                        OnClick="btnReset_Click" />
                </td>
            </tr>
     </table>
        <p style="width: 674px; height: 25px" align="center">
            <asp:Label ID="lblMsg1" runat="server" ForeColor="Red" Visible="false" Text="Category Cannot be deleted"></asp:Label>
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="New Category Created Successfully"></asp:Label>
            <br />
        </p>   
        <asp:GridView ID="gvCategories" runat="server" Width="90%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
            AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvCategories_RowCommand"
            OnPageIndexChanging="gvCategories_PageIndexChanging"
            OnSelectedIndexChanged="gvCategories_SelectedIndexChanged">
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
            <Columns>
                <asp:BoundField DataField="CategoryId" HeaderText="CategoryId">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px"
                            ImageUrl='<%#Bind("ImageNameUrl") %>'></asp:Image>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="CategoryName">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkCategoryName" runat="server" CommandArgument='<%#Eval("CategoryId") %>'
                            CommandName="ViewSubCategories" Text='<%#Bind("CategoryName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:TemplateField>
                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SeoCategoryName">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSeoCategoryName" runat="server" CommandArgument='<%#Eval("CategoryId") %>'
                            CommandName="ViewSubCategories" Text='<%#Bind("SEOCategoryName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:TemplateField>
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
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("CategoryId") %>'
                            Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">

                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("CategoryId") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); " CommandName="DeleteRow" CommandArgument='<%#Eval("CategoryId") %>' CausesValidation="False">Delete</asp:LinkButton>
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

