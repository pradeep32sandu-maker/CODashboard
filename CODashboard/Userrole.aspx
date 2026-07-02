<%@ Page Title="Userrole" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Userrole.aspx.cs" Inherits="CODashboard.Userrole" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
           background-color:#21568c; 
           border:none; 
           color:white;
           Height:25px;
           Width:100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="height: auto; width: 1000px; color: #21568c; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageRoles" Font-Size="20px" runat="server" ForeColor="#21568c"
                Text="Manage Roles"></asp:Label>
        </p>

        <table width="50%" align="center" cellpadding="10px" cellspacing="2px">
            <tr>
                <td align="center" colspan="3">
                    <b>Add Role :</b>
                    <asp:TextBox ID="txtRole" Style="padding-top: 10px;" runat="server" CausesValidation="True"></asp:TextBox>
                    <asp:Label ID="lblmessage" Visible="False" runat="server" ForeColor="Red"></asp:Label>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtRole"
                        ErrorMessage="Only Alphabetic" ValidationExpression="^[a-zA-Z]+$" ValidationGroup="Roles"
                        Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3">
                    <asp:Button ID="btnAddRole" class="style1" runat="server" Text="ADD" OnClick="btnAddRole_Click" ValidationGroup="Roles" />
                    <asp:Button ID="btnRoleUpdate" class="style1" runat="server" Text="UPDATE" Visible="false" OnClick="btnRoleUpdate_Click" ValidationGroup="Roles" />
                </td>
            </tr>
            <tr>
                <td colspan="3" width="80%" align="center">
                    <asp:GridView ID="grdvRole" runat="server" Width="100%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" BorderStyle="Ridge"
                        AutoGenerateColumns="False" OnRowCommand="grdvRole_RowCommand" Font-Names="verdana" Font-Size="14px"
                        AllowPaging="True" PageSize="20" OnPageIndexChanging="grdvRole_PageIndexChanging">
                        <FooterStyle BackColor="#012c5f" ForeColor="#ffffff" />
                       <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                        <Columns>
                            <asp:BoundField DataField="UsertypeId" HeaderText="User TypeId" HeaderStyle-Font-Size="Smaller">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Usertype" HeaderText="User Type" HeaderStyle-Font-Size="Smaller">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Edit" HeaderStyle-Font-Size="Smaller">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("Usertypeid") %>'
                                        CausesValidation="False"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete" HeaderStyle-Font-Size="Smaller">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                                        CommandArgument='<%#Eval("Usertypeid") %>' CausesValidation="False" OnClientClick=" return confirm('Are you sure you want delete'); "></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Justify" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
