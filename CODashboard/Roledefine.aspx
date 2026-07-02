<%@ Page Title="Roledefine" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Roledefine.aspx.cs" Inherits="CODashboard.Roledefine" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        input[type="checkbox"] {
            margin: 14px -55px -25px 90px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }

        .style1 {
            margin-left: 20px;
            margin-bottom: 7px;
            Width: 140px;
            Height: 25px;
            background-color: #21568c;
            border: none;
            color: white;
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
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 910px; margin: 0 auto; padding-top: 30px;">
        <script type="text/javascript">
            //-- To Validate CheckBoxList
            function ChequarSelecciondeTipoModificacion(source, args) {
                var chkListaTipoModificaciones = document.getElementById('<%= chkRoles.ClientID %>');
                var chkLista = chkListaTipoModificaciones.getElementsByTagName("input");
                for (var i = 0; i < chkLista.length; i++) {
                    if (chkLista[i].checked) {
                        args.IsValid = true;
                        return;
                    }
                }
                args.IsValid = false;
            }
        </script>
        <div align="center">
            <asp:Label ID="lblDefineRoles" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text="Define Roles"></asp:Label>
        </div>
        <table style="font: bold; width: 722px; color: #21568c; margin-left: 50px;" cellspacing="0px" cellpadding="18px">

            <tr>
                <td colspan="3" align="center" id="tdMessage" runat="server" style="color: Red; font-weight: bold">
                    <asp:CustomValidator ID="cv1" runat="server" ErrorMessage="Assign Atleast One." ClientValidationFunction="ChequarSelecciondeTipoModificacion"></asp:CustomValidator>
                </td>
            </tr>

            <tr>
                <td align="center" colspan="3">
                    <b>Select Role :</b>
                    <asp:DropDownList ID="ddlroles" runat="server" Height="25px" Width="145px" DataTextField="UserType" DataValueField="UserType">
                    </asp:DropDownList>
                    <asp:Button ID="btnShowAssignedRoles" runat="server" Text="Get Roles Assigned" OnClick="btnShowAssignedRoles_Click" class="style1"
                        CausesValidation="False" />
                </td>
            </tr>

            <tr style="font-style: italic">
                <td align="center" colspan="3">
                    <asp:CheckBoxList ID="chkRoles" Enabled="false" runat="server" RepeatColumns="3">
                        <asp:ListItem Text="Add Products" Value="ManageProducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="Add Vendor Products" Value="Vendor_ManageProducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="Associate" Value="Associate_Main.aspx"></asp:ListItem>
                        <asp:ListItem Text="Associate Contact Us" Value="Associate_ContactUs.aspx"></asp:ListItem>
                        <asp:ListItem Text="Associate Finance" Value="Associate_Finance.aspx"></asp:ListItem>
                        <asp:ListItem Text="Cake Sheet" Value="cakesheet.aspx"></asp:ListItem>
                        <asp:ListItem Text="Change Password" Value="AdminchangePassword.aspx"></asp:ListItem>
                        <asp:ListItem Text="Create User" Value="Newuser.aspx"></asp:ListItem>
                        <asp:ListItem Text="Create/Edit Role" Value="Userrole.aspx"></asp:ListItem>
                        <asp:ListItem Text="Customer Modify Order" Value="Customer_ModifyOrder.aspx"></asp:ListItem>
                        <asp:ListItem Text="Customer NewOrderDisplay" Value="Customer_newordersdisplay.aspx"></asp:ListItem>
                        <asp:ListItem Text="Customer OrderView" Value="OrderView.aspx"></asp:ListItem>
                        <asp:ListItem Text="Email Templates" Value="EmailTemplates.aspx"></asp:ListItem>
                        <asp:ListItem Text="Maintain Roles" Value="Roledefine.aspx"></asp:ListItem>
                        <asp:ListItem Text="Maintain Users" Value="Maintainusers.aspx"></asp:ListItem>
                        <asp:ListItem Text="Manage Categories" Value="ManageCategories.aspx"></asp:ListItem>
                        <asp:ListItem Text="Manage Sub Categories" Value="ManageSubCategories.aspx"></asp:ListItem>
                        <asp:ListItem Text="Manage Addonproducts" Value="ManageAddonProducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="Manage Customercare" Value="CUstomerCare_Main.aspx"></asp:ListItem>
                        <asp:ListItem Text="Manage Vendor" Value="Vendor_Main.aspx"></asp:ListItem>
                        <asp:ListItem Text="Search Customers" Value="Customerordersearch.aspx"></asp:ListItem>
                        <asp:ListItem Text="Search Add on Products" Value="SearchAddOnProducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="Send Mails" Value="Mailer.aspx"></asp:ListItem>
                        <asp:ListItem Text="Send Reminders" Value="reminder.aspx"></asp:ListItem>
                        <asp:ListItem Text="Search Products" Value="SearchProducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="News Letters" Value="newsletter.aspx"></asp:ListItem>
                        <asp:ListItem Text="Upload Products" Value="uploadproducts.aspx"></asp:ListItem>
                        <asp:ListItem Text="View Finance" Value="FinanceMain.aspx"></asp:ListItem>
                        <asp:ListItem Text="View Procurement" Value="Finance_Orders.aspx"></asp:ListItem>
                        <asp:ListItem Text="View Testimonials" Value="admin_Testimonials.aspx"></asp:ListItem>
                        <asp:ListItem Text="Vendor OrderView" Value="VendorOrderView.aspx"></asp:ListItem>
                        <asp:ListItem Text="VendorFinance" Value="Vendor_Main.aspx"></asp:ListItem>
                        <asp:ListItem Text="ManageCities" Value="ManageCities.aspx"></asp:ListItem>
                        <asp:ListItem Text="Associate_UpdateOrderStatus" Value="Associate_UpdateOrderStatus.aspx"></asp:ListItem>
                        <asp:ListItem Text="Reports" Value="Report.aspx"></asp:ListItem>
                        <asp:ListItem Text="Home Page Banners" Value="HomePage_Banners.aspx"></asp:ListItem>
                    </asp:CheckBoxList>
                </td>
            </tr>
            <tr>
                <td align="center" valign="top" colspan="3">
                    <asp:Button ID="btnRoleDefineAssign" class="style2" runat="server" Text="ASSIGN" OnClick="btnRoleDefineAssign_Click" Width="80px" Height="25px"
                        CausesValidation="False" />
                    <asp:Button ID="btnUpdateRoles" class="style2" runat="server" Visible="false" Text="UPDATE" OnClick="btnUpdateRoles_Click" Width="80px" Height="25px" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
