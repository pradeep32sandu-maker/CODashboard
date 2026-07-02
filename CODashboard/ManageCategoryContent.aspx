<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCategoryContent.aspx.cs" Inherits="CODashboard.ManageCategoryContent" ValidateRequest="false"  %>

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
                    var INRvalue = $("#MainContent_Repeater1_Title").val();
                    var USDvalue = $("#MainContent_Repeater1_FooterDescription").val();
                    $("#tblCustomers [id*=chkCityName]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtINR]").val(INRvalue);
                    $("#tblCustomers [id*=txtUSD]").val(USDvalue);
                } else {
                    $("#tblCustomers [id*=chkCityName]").removeAttr("checked");
                    //                    $("#tblCustomers [id*=txtINR]").val("");
                    //                    $("#tblCustomers [id*=txtUSD]").val("");
                }
            });
            $("#tblCustomers [id*=chkCityName]").click(function () {
                var INRvalue = $("#MainContent_Repeater1_Title").val();
                var USDvalue = $("#MainContent_Repeater1_FooterDescription").val();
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


    <script type="text/javascript">
        $(function () {
            
            $("#tblCustomers [id*=ChkTitle]").click(function () {
                var Title = $("#MainContent_Repeater1_txtTitle_0").val();
                if ($(this).is(":checked")) {
                    $("#tblCustomers [id*=ChkTitle]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtTitle]").val(Title);
                   
                } else {
                    $("#tblCustomers [id*=ChkTitle]").removeAttr("checked");
                    $("#tblCustomers [id*=txtTitle]").val('');
                }
            });
            
        });
    </script>

      <script type="text/javascript">
        $(function () {
            $("#tblCustomers [id*=ChkKeywords]").click(function () {
                var MetaKeywords = $("#MainContent_Repeater1_txtMetaKeywords_0").val();
                if ($(this).is(":checked")) {
                    $("#tblCustomers [id*=ChkKeywords]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtMetaKeywords]").val(MetaKeywords);
                   
                } else {
                    $("#tblCustomers [id*=ChkKeywords]").removeAttr("checked");
                    $("#tblCustomers [id*=txtMetaKeywords]").val('');
                }
            });
            
        });
    </script>

      <script type="text/javascript">
        $(function () {
            $("#tblCustomers [id*=ChkDesc]").click(function () {
                var MetaDescription = $("#MainContent_Repeater1_txtMetaDescription_0").val();
                if ($(this).is(":checked")) {
                    $("#tblCustomers [id*=ChkDesc]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtMetaDescription]").val(MetaDescription);
                   
                } else {
                    $("#tblCustomers [id*=ChkDesc]").removeAttr("checked");
                    $("#tblCustomers [id*=txtMetaDescription]").val('');
                }
            });
            
        });
    </script>

    <script type="text/javascript">
        $(function () {
            $("#tblCustomers [id*=ChkFDesc]").click(function () {
                var FooterDescription = $("#MainContent_Repeater1_txtFooterDescription_0").val();
                if ($(this).is(":checked")) {
                    $("#tblCustomers [id*=ChkFDesc]").attr("checked", "checked");
                    $("#tblCustomers [id*=txtFooterDescription]").val(FooterDescription);
                   
                } else {
                    $("#tblCustomers [id*=ChkFDesc]").removeAttr("checked");
                    $("#tblCustomers [id*=txtFooterDescription]").val('');
                }
            });
            
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager runat="server" ID="scriptManager" />
    <div style="width: 95%; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Manage City Wise Category Content"></asp:Label>
        </p>

        <p align="center">
            <asp:button id="button2" text="Save" onclick="Save" class="style1" runat="server" />
        </p>
        <p align="right">
            Category :
            <asp:DropDownList ID="ddlSubCategroyName" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="Select  Category"
                ControlToValidate="ddlSubCategroyName" Display="Dynamic" ErrorMessage="Select  Category"
                ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
        </p>
        <p>
            <strong>
                <asp:Label ID="lblMsg" runat="server" ForeColor="red" Visible="false"></asp:Label></strong>
        </p>

         <asp:Repeater ID="Repeater1" runat="server" >
            <HeaderTemplate >
                <table id="tblCustomers" border="0" align="Center" width="90%" cellpadding="100" cellspacing="50">
                    <thead>
                        <tr width="100%" height="30Px">
                            <th>
                             <asp:CheckBox ID="chkHeader" runat="server" />Check All</th>
                            <th><asp:CheckBox ID="ChkTitle" runat="server" />Title</th>
                            <th><asp:CheckBox ID="ChkKeywords" runat="server" />Meta Keywords</th>
                            <th><asp:CheckBox ID="ChkDesc" runat="server" />Meta Description</th>
                            <th><asp:CheckBox ID="ChkFDesc" runat="server" />Footer Description</th>
                           </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>

                <tr style="height: 70px;">
                    <td style="width: 50px; text-align:center">
                        <asp:CheckBox ID="chkCityName" runat="server" />
                        <asp:Label ID="lblCityName" Text='<%# Eval("CityName") %>' runat="server" /></td>
                    <td>
                        <asp:TextBox ID="txtTitle" TextMode="MultiLine"  Text='<%# Eval("Title") %>' Placeholder="Title" Width="90%" Height="60px" runat="server"/>
                       
                    </td>
                    <td>
                        <asp:TextBox ID="txtMetaKeywords" TextMode="MultiLine" Text='<%# Eval("Metakeywords") %>' Placeholder="Meta Keywords" Width="90%" Height="60px" runat="server" />
                        
                    </td>
                    <td>
                        <asp:TextBox ID="txtMetaDescription" TextMode="MultiLine"  Text='<%# Eval("MetaDescription") %>' Placeholder="Meta Description" Width="90%" Height="60px" runat="server"  />
                       
                    </td>
                    <td>
                        <asp:TextBox ID="txtFooterDescription" TextMode="MultiLine"  Text='<%# Eval("FooterDescription") %>' Placeholder="Footer Description" Width="90%" Height="60px" runat="server"  />
                    </td>
                   <%-- <td>
                        <asp:textbox id="txtclassification" TextMode="MultiLine"  placeholder="classification" width="90%" height="60px" runat="server"  />
                      
                    </td>--%>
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

