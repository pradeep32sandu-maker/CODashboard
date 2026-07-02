<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Dashboard.Master" CodeBehind="ViewSubCategoryContent.aspx.cs" Inherits="CODashboard.ViewSubCategoryContent" %>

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
            <asp:Label ID="Label1" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="View City Wise Sub Category Content"></asp:Label>
        </p>
        <p align="right">
            Sub Category :
            <asp:DropDownList ID="ddlSubCategroyName" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="Select Sub Category"
                ControlToValidate="ddlSubCategroyName" Display="Dynamic" ErrorMessage="Select Sub Category"
                ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>

        </p>

        <asp:TextBox ID="txtSubcategoryName" ReadOnly="true" Width="98%" runat="server"></asp:TextBox>
        <table id="tdProducts" runat="server" visible="false" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="3">
                    <b>Assigned Cities & Content:  </b>
                    <asp:GridView ID="gvCityWiseSubCategoryContent" runat="server" Width="100%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
                        AutoGenerateColumns="False" AllowPaging="false">
                        <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                        <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                        <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                        <Columns>
                            <asp:BoundField DataField="cityname" HeaderText="City Name">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Title" HeaderText="Title">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="MetaKeywords" HeaderText="Meta Keywords">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="MetaDescription" HeaderText="Meta Description">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="FooterDescription" HeaderText="Footer Description">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Classification" HeaderText="Classification">
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                        <FooterStyle BackColor="" ForeColor="white" />
                    </asp:GridView>
                </td>
            </tr>
        </table>

    </div>
</asp:Content>
