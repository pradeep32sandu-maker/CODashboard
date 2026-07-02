<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCityContent.aspx.cs" Inherits="CODashboard.ManageCityContent" ValidateRequest="false"   %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
         <asp:ScriptManager runat="server" ID="scriptManager" />
    <div style="width: 95%; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Manage City Wise Content"></asp:Label>
        </p>

        
         <p align ="right">
             city:
             <asp:DropDownList ID="ddlCityContent" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlCityContent_SelectedIndexChanged">
            </asp:DropDownList>
             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="Select City"
                  ControlToValidate="ddlCityContent" Display="Dynamic" ErrorMessage="Select City"
                  ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
         </p>
         
        </div>
               <asp:Repeater ID="CityRepeater" runat="server" >
             <HeaderTemplate>
                <table id="tblCustomers" align="center" width="80%" >
                    <thead>
                        <tr>
                           <th>Title</th>
                            <th>Meta Keywords</th>
                            <th>Meta Description</th>
                            <th>Footer Description</th>
                            </tr>
                    </thead>
             </HeaderTemplate>
             <ItemTemplate>
                 <tr style="height: 90px; width:"40%">
                   
                    <td>
                        <asp:TextBox ID="txtTitle" TextMode="MultiLine" Text='<%# Eval("Title") %>' Placeholder="Title" Width="90%" Height="60px" runat="server"/>
                       
                    </td>
                    <td>
                        <asp:TextBox ID="txtMetaKeywords" TextMode="MultiLine" Text='<%# Eval("Metakeywords") %>' Placeholder="Meta Keywords" Width="90%" Height="60px" runat="server" />
                        
                    </td>
                    <td>
                        <asp:TextBox ID="txtMetaDescription" TextMode="MultiLine" Text='<%# Eval("MetaDescription") %>' Placeholder="Meta Description" Width="90%" Height="60px" runat="server"  />
                       
                    </td>
                    <td>
                        <asp:TextBox ID="txtFooterDescription" TextMode="MultiLine" Text='<%# Eval("FooterDescription") %>' Placeholder="Footer Description" Width="90%" Height="60px" runat="server"  />
                    </td>
                 </tr>
             </ItemTemplate>
             <FooterTemplate>
                 </table>
             </FooterTemplate>
         </asp:Repeater>
     <br />
      <p align ="Center">
        <asp:Button ID="Button1"  class="style1" OnClick="Save"  runat="server" Text="Save" />
     </p>
 
    </asp:Content>
