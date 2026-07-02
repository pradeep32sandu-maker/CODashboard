<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ReviewProducts.aspx.cs" Inherits="CODashboard.ReviewProducts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        table {
            border: 1px solid #ccc;
            border-collapse: collapse;
            background-color: #fff;
        }

            table th, table td {
                padding: 5px;
                border: 1px solid #ccc;
            }


        .style1 {
            width: 280px;
        }

        .style2 {
            width: 263px;
        }

        .PanelCSS {
            visibility: hidden;
        }

        .style3 {
            width: 280px;
            padding-left: 5px;
        }

        tr.spaceUnder > td {
            padding-bottom: 1em;
        }

        .FontforWaterMark {
            font-size: x-small;
        }

        .style4 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 115px;
        }

        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 80px;
            margin-bottom: 10px;
        }

        .style6 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            margin-bottom: 10px;
        }

        input[type="checkbox"] {
            margin: 14px 30px -12px 10px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }

        label {
            display: block;
            margin-bottom: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:ScriptManager runat="server" ID="scriptManager" />
    <div style="width: 1000px; margin: 0 auto; padding-top: 30px; color: #21568c; font-size: 16px; font-family: sans-serif;">
        <p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text=" Products Review Before Going Live"></asp:Label>
        </p>
        <p align="left">
            ProductID :<asp:TextBox ID="txtSearchProductId" Style="margin-left: 5px;" Height="17px" Width="125px" runat="server"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server" ValidationGroup="Search" class="style5" Text="Search" OnClick="btnSearch_Click" /><br />
            <asp:RequiredFieldValidator ID="reqSearch" runat="server" ControlToValidate="txtSearchProductId"
                Display="Dynamic" ValidationGroup="Search" ErrorMessage="Enter ProductId to Search"
                ForeColor="Red"></asp:RequiredFieldValidator>

        </p>
        <table id="tdProducts" runat="server" visible="false" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td><b>Product Id: </b>
                    <asp:Label ID="lblProductId" runat="server"></asp:Label></td>
                <td><b>Vendore Code: </b>
                    <asp:Label ID="lblVendorCode" runat="server"></asp:Label></td>
                <td><b>Product Name: </b>
                    <asp:Label ID="lblProductName" runat="server"></asp:Label></td>
            </tr>
             <tr>
                <td align="center">
                    <br />
                    <asp:Image ID="Image1" runat="server" Width="150px" Height="150px" /><br />
                    <b>Alt Image: </b>
                    <asp:Label ID="lblAltImage" runat="server"></asp:Label><br />
                    <b>Image Name: </b>
                    <asp:Label ID="lblImageName" runat="server"></asp:Label>
                </td>

                <td><b>SubCategory Name: </b>
                    <asp:Label ID="lblSubcategoryName" runat="server"></asp:Label><br />
                    <b>Vendore Name: </b>
                    <asp:Label ID="lblVendoreName" runat="server"></asp:Label><br />
                    <b>Discount: </b>
                    <asp:Label ID="lblDiscount" runat="server"></asp:Label>
                </td>
                <td>
                    <b>Status: </b>
                    <asp:Label ID="lblStatus" runat="server"></asp:Label><br />
                    <b>Updated By: </b>
                    <asp:Label ID="lblUpdatedBy" runat="server"></asp:Label><br />
                    <b>Updated Date: </b>
                    <asp:Label ID="lblUpdatedDate" runat="server"></asp:Label><br />
                </td>
            </tr>
            <tr>
                <td><b>Meta KeyWords: </b>
                    <asp:Label ID="lblmetakeyword" runat="server"></asp:Label></td>
                <td><b>Meta Description: </b>
                    <asp:Label ID="lblmetaDescription" runat="server"></asp:Label></td>
                <td><b>Product Description: </b>
                    <asp:Label ID="lblDescription" runat="server"></asp:Label></td>
            </tr>
           
            <tr>
                <td colspan="3"><b>Assigned Relation:  </b>
                    <asp:CheckBoxList ID="chkPrdrelationships" runat="server" Enabled="false" RepeatDirection="Horizontal" RepeatColumns="4">
                    </asp:CheckBoxList>
                </td>
            </tr>
            <tr>
                <td colspan="3"><b>Assigned Occasion: </b>
                    <asp:CheckBoxList ID="chkProductoccasions" runat="server" Enabled="false" RepeatDirection="Horizontal" RepeatColumns="4">
                    </asp:CheckBoxList>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <b>Assigned Cities & Price:  </b>
                    <asp:GridView ID="gvReviewProducts" runat="server" Width="100%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
                        AutoGenerateColumns="False" AllowPaging="false" OnRowCommand="gvReviewProducts_RowCommand">
                        <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                        <Columns>
                            <asp:BoundField DataField="cityname" HeaderText="City Name">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="IndiaPrice" HeaderText="Indian Customer Price">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="USAPrice" HeaderText="Non-Indian Customer Price">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                             <asp:BoundField DataField="LeadTime" HeaderText="LeadTime">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" Text='<%# Bind("CityBasestatus") %>' CommandArgument='<%# Eval("sno") %>' CausesValidation="False"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                        <FooterStyle BackColor="" ForeColor="white" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <asp:Button ID="btnStatus" Text="Change Status" class="style6" runat="server" OnClick="btnStatus_Click" />
                </td>
            </tr>
        </table>

    </div>
</asp:Content>
