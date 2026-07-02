<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageProductPricebyCity.aspx.cs" Inherits="CODashboard.ManageProductPricebyCity" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }
    </style>
    <style type="text/css">
        body {
            font-family: Arial;
            font-size: 10pt;
        }

        table {
            border: 1px solid #ccc;
            border-collapse: collapse;
            background-color: #fff;
        }

            table th {
                background-color: #B8DBFD;
                color: #333;
                font-weight: bold;
            }

            table th, table td {
                padding: 5px;
                border: 1px solid #ccc;
            }

            table, table table td {
                border: 0px solid #ccc;
            }
        .auto-style1 {
            width: 910px;
        }
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".numeric").keydown(function (e) {
                // Allow: backspace, delete, tab, escape, enter and .
                if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
                    // Allow: Ctrl+A, Command+A
                    (e.keyCode == 65 && (e.ctrlKey === true || e.metaKey === true)) ||
                    // Allow: home, end, left, right, down, up
                    (e.keyCode >= 35 && e.keyCode <= 40)) {
                    // let it happen, don't do anything
                    return;
                }
                // Ensure that it is a number and stop the keypress
                if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
                    e.preventDefault();
                }
            });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $("#tblCustomers [id*=chkHeader]").click(function () {
                if ($(this).is(":checked")) {
                    var INRvalue = $("#MainContent_Repeater1_ind").val();
                    var USDvalue = $("#MainContent_Repeater1_usd").val();
                    var Leadvalue = $("#MainContent_Repeater1_Leadtime").val();


                    $("#tblCustomers [id*=chkCityName]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtINR]").val(INRvalue);
                    $("#tblCustomers [id*=txtUSD]").val(USDvalue);
                    $("#tblCustomers [id*=txtLeadTime]").val(Leadvalue);
                } else {
                    $("#tblCustomers [id*=chkCityName]").removeAttr("checked");
                    //                    $("#tblCustomers [id*=txtINR]").val("");
                    //                    $("#tblCustomers [id*=txtUSD]").val("");
                }
            });
            $("#tblCustomers [id*=chkCityName]").click(function () {
                var INRvalue = $("#MainContent_Repeater1_ind").val();
                var USDvalue = $("#MainContent_Repeater1_usd").val();
               var Leadvalue = $("#MainContent_Repeater1_Leadtime").val();
                //                $("#tblCustomers [id*=txtINR]").val(INRvalue);
                //                $("#tblCustomers [id*=txtUSD]").val(USDvalue);
                if ($("#tblCustomers [id*=chkCityName]").length == $("#tblCustomers [id*=chkCityName]:checked").length) {
                    $("#tblCustomers [id*=chkHeader]").attr("checked", "checked");

                } else {
                    $("#tblCustomers [id*=chkHeader]").removeAttr("checked");
                    //$("#tblCustomers [id*=txtINR]").val("");
                    //$("#tblCustomers [id*=txtUSD]").val("");
                }
            });
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager runat="server" ID="scriptManager" />
    <div style="margin: 0 auto; padding-top: 30px;" class="auto-style1">
        <p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Assign lead time and price"></asp:Label>
        </p>
        <p align="right">
            ProductID :<asp:TextBox ID="txtSearchProductId" Style="margin-left: 5px;" Height="17px" Width="125px" runat="server"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server" ValidationGroup="Search" class="style1" Text="Search" OnClick="btnSearch_Click" /><br />
            <asp:RequiredFieldValidator ID="reqSearch" runat="server" ControlToValidate="txtSearchProductId"
                Display="Dynamic" ValidationGroup="Search" ErrorMessage="Enter ProductId to Search"
                ForeColor="Red"></asp:RequiredFieldValidator>

        </p>
        <p>
            <strong>
                <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label></strong>
        </p>

        <asp:Image ID="imgProduct" Height="100px" runat="server" />
        <asp:TextBox ID="txtProductId" ReadOnly="true" runat="server"></asp:TextBox>

        <asp:Repeater ID="Repeater1" runat="server">
            <HeaderTemplate>
                <table id="tblCustomers" border="0" cellpadding="0" cellspacing="0">
                    <thead>
                        <tr>
                            <th style="width: 25px">
                                <asp:CheckBox ID="chkHeader" runat="server" />Check City</th>
                            <th>City Name</th>
                            <th>INR Price<asp:TextBox ID="ind" runat="server" CssClass="numeric"></asp:TextBox>
                            </th>
                            <th>USD Price<asp:TextBox ID="usd" runat="server" CssClass="numeric"></asp:TextBox>
                            </th>
                            <th>LeadTime<asp:TextBox ID="Leadtime" runat="server" CssClass="numeric"></asp:TextBox>
                            </th>
                        </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>

                <tr>
                    <td>
                        <asp:CheckBox ID="chkCityName" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblCityName" Text='<%# Eval("CityName") %>' runat="server" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtINR" Placeholder="INR" Width="75px" CssClass="numeric" runat="server" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtUSD" Placeholder="USD" Width="75px" CssClass="numeric" runat="server" />
                    </td>
                      <td>
                        <asp:TextBox ID="txtLeadTime" Placeholder="Hours" Width="75px" CssClass="numeric" runat="server" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
        <%--<asp:Button ID="btnAdd" runat="server" Text="Add" class="style1" OnClick="btnAdd_Click" />--%>
        <p align="center">
            <asp:Button ID="Button1" Text="Save" OnClick="Save" class="style1" runat="server" />
        </p>
    </div>
</asp:Content>
