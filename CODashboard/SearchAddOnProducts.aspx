<%@ Page Title="SearchAddOnProducts" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SearchAddOnProducts.aspx.cs" Inherits="CODashboard.SearchAddOnProducts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="width: 100%; color: #21568c; padding-top: 30px;">
        <table style="margin-right: 0px; width: 730px;">
            <p align="center">
                <asp:Label ID="lblSearchAddonProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                    Text="Search Addon Products"></asp:Label>
            </p>
            <tr>
                <td align="center" colspan="2" style="padding-bottom: 5px; padding-top:10px;">Search Product :
                                <asp:TextBox ID="txtSearchProduct" runat="server"></asp:TextBox>
                    <asp:Button ID="btnSeachProduct" class="style5" runat="server" Text="Search" OnClick="btnSeachProduct_Click" />
                </td>
            </tr>

            <tr>
                <td align="left" colspan="2" style="padding-left: 141px;">
                    SubCategoryName :
                    <asp:DropDownList ID="ddlSubCategroyName" runat="server" ValidationGroup="dropdown" Height="30px" Width="220px"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged" CausesValidation="True">
                    </asp:DropDownList>
                    <br />
                </td>
            </tr>
        </table>
        <div>
            <asp:GridView ID="GVProducts" runat="server" AutoGenerateColumns="False" Font-Size="12px" Font-Names="verdana"
                CellPadding="4" GridLines="Both" OnPageIndexChanging="GVProducts_PageIndexChanging" RowStyle-BorderColor="White"
                OnSelectedIndexChanged="GVProducts_SelectedIndexChanged"
                OnRowCommand="GVProducts_RowCommand1" Style="margin-top: 15px">
                <FooterStyle BackColor="MidnightBlue" Font-Bold="True" ForeColor="White" />
                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                <Columns>
                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="imgButton" runat="server" Height="60px" ImageUrl='<%#Bind("ImageUrl") %>'
                                Width="60px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AddOnProductId" HeaderText="AddOnProID">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="ProductName" HeaderText="ProductName">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="SubCategoryName" HeaderText="SubCatName">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Price" HeaderText="Price$">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Cityid" HeaderText="City Id">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CreatedDate" HeaderText="CrtdDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CreatedBy" HeaderText="CrtdBy">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="EditedBy" HeaderText="EditdBy">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <%-- <asp:BoundField DataField="EditedDate" HeaderText="EditdDate">
                            <HeaderStyle HorizontalAlign="Left" />
                        </asp:BoundField>--%>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandArgument='<%#Eval("AddOnProductId") %>'
                                CommandName="Status" ValidationGroup="dropdown" CausesValidation="true" Text='<%#Bind("ActiveStatus") %>'></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%#Eval("AddOnProductId") + ";" +Eval("SubCategoryName")%>'
                                CommandName="EditRow" ValidationGroup="dropdown" CausesValidation="true" Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                CommandArgument='<%#Eval("AddOnProductId")%>' ValidationGroup="dropdown" CausesValidation="true" OnClientClick=" return confirm('Are you sure you want delete'); "></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Justify" />
                    </asp:TemplateField>
                </Columns>
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                
            </asp:GridView>
        </div>
    </div>
</asp:Content>

