<%@ Page Title="SearchProducts" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SearchProducts.aspx.cs" Inherits="CODashboard.SearchProducts" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 25%;
        }

        .auto-style2 {
            width: 24%;
        }

        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px;
            margin: 0px 0px 4px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManagersearch" runat="server">
    </cc1:ToolkitScriptManager>
    <div align="center" style="width: 100%; color: #21568c; padding-top: 30px;">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <table id="sproducts" width="80%" align="center">
                    <p align="center">
                        <asp:Label ID="lblSearchProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                            Text="Search Products"></asp:Label>
                    </p>
                 
                    <tr>
                        <td align="center" colspan="2" style="padding-bottom: 5px; padding-top:10px;">Search Product :
                        <asp:TextBox ID="txtSearchProduct" runat="server" Style="margin-bottom: 4px"></asp:TextBox>
                            <asp:HiddenField ID="hdftxtid" runat="server" />
                            <asp:Button ID="btnSeachProduct" runat="server" class="style5" OnClick="btnSeachProduct_Click1" Text="Search" />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" id="txtsort" runat="server" align="center" style="padding-right : 138px;">Sort By :
                            <asp:DropDownList ID="ddlsort" runat="server" AutoPostBack="True" Height="30px" Width="130px" OnSelectedIndexChanged="ddlsort_SelectedIndexChanged">
                                <asp:ListItem>Select Status</asp:ListItem>
                                <asp:ListItem>Active</asp:ListItem>
                                <asp:ListItem>Inactive</asp:ListItem>
                            </asp:DropDownList>
                            <br />

                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2" style="padding-right: 120px;">
                            <asp:Label ID="lbl1" runat="server" ForeColor="red" Text="*"></asp:Label>
                            SubCategoryName :
                            <asp:DropDownList ID="ddlSubCategroyName" runat="server" AutoPostBack="True" Height="30px" Width="223px" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged">
                            </asp:DropDownList>
                            <br />
                            <br />

                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <asp:GridView ID="GVProducts" runat="server" AllowPaging="false" AutoGenerateColumns="False" CellPadding="4" Font-Size="12px" Font-Names="verdana"
                                RowStyle-BorderColor="White" GridLines="Both" OnPageIndexChanging="GVProducts_PageIndexChanging"
                                OnRowCommand="GVProducts_RowCommand1" Style="margin-right: 10px">
                                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Image">
                                        <ItemTemplate>
                                            <asp:Image ID="imgButton" runat="server" Height="60px" ImageUrl='<%#Bind("smallImageUrl") %>' Width="60px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ProductId" HeaderText="ProductID">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ProductName" HeaderText="ProductName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Price" HeaderText="Price($)">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CreatedDate" HeaderText="CreatedDate">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="EditedBy" HeaderText="EditedBy">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="EditedDate" HeaderText="EditedDate">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkStatus" runat="server" CommandArgument='<%#Eval("ProductId") %>' CommandName="Status" Text='<%#Bind("ActiveStatus") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%#Eval("ProductId") %>' CommandName="EditRow" Text="Edit"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandArgument='<%#Eval("ProductId") %>' CommandName="DeleteRow" OnClientClick=" return confirm('Are you sure you want delete'); " Text="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Justify" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerSettings PreviousPageImageUrl="~/Admin/ManageSubCategories.aspx.cs" />
                                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                                <FooterStyle BackColor="" ForeColor="white" />
                            </asp:GridView>

                            <asp:GridView ID="GDAllProducts" runat="server" AllowPaging="false" AutoGenerateColumns="False" CellPadding="4" Font-Size="12px" Font-Names="verdana"
                                RowStyle-BorderColor="White" GridLines="Both" OnPageIndexChanging="GVProducts_PageIndexChanging"
                                OnRowCommand="GVProducts_RowCommand1" Style="margin-right: 10px">
                                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Small Image">
                                        <ItemTemplate>
                                            <asp:Image ID="imgButton" runat="server" Height="60px" ImageUrl='<%#Bind("smallImageUrl") %>' Width="60px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Big Image">
                                        <ItemTemplate>
                                            <asp:Image ID="imgButton" runat="server" Height="100px" ImageUrl='<%#Bind("bigImageUrl") %>' Width="100px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ProductId" HeaderText="ProductID">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ProductName" HeaderText="ProductName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkStatus" runat="server" CommandArgument='<%#Eval("ProductId") %>' CommandName="Status" Text='<%#Bind("ActiveStatus") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%#Eval("ProductId") %>' CommandName="EditRow" Text="Edit"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandArgument='<%#Eval("ProductId") %>' CommandName="DeleteRow" OnClientClick=" return confirm('Are you sure you want delete'); " Text="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Justify" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerSettings PreviousPageImageUrl="~/Admin/ManageSubCategories.aspx.cs" />
                                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                                <FooterStyle BackColor="" ForeColor="white" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:GridView ID="gdvViewProductsByInv" runat="server" AllowPaging="false" AutoGenerateColumns="False" CellPadding="4" RowStyle-BorderColor="White"
                                GridLines="Both" OnPageIndexChanging="gdvViewProductsByInv_PageIndexChanging" OnRowCommand="gdvViewProductsByInv_RowCommand" Width="100%">
                                <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Image ID="imgButton" runat="server" Height="40px" ImageUrl='<%# Bind("smallImageUrl") %>' Width="40px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ProductId" HeaderText="ProductID">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ProductName" HeaderText="ProductName">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Price" HeaderText="ProductPrice($)">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CreatedDate1" HeaderText="CreatedDate">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="EditedBy" HeaderText="EditedBy">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="EditedDate1" HeaderText="EditedDate">
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("ProductId") %>' CommandName="EditRow" Text="Edit"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
