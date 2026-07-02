<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageSpecialContent.aspx.cs" Inherits="CODashboard.ManageSpecialContent" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            height: 25px;
            width: 100px;
        }
    </style>
    <style type="text/css">
        body {
            font-family: arial;
            font-size: 10pt;
        }

        table {
            border: 1px solid #ccc;
            border-collapse: collapse;
            background-color: #fff;
        }

            table th {
                background-color: #b8dbfd;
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
                // allow: backspace, delete, tab, escape, enter and .
                if ($.inarray(e.keycode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
                    // allow: ctrl+a, command+a
                    (e.keycode == 65 && (e.ctrlkey === true || e.metakey === true)) ||
                    // allow: home, end, left, right, down, up
                    (e.keycode >= 35 && e.keycode <= 40)) {
                    // let it happen, don't do anything
                    return;
                }
                // ensure that it is a number and stop the keypress
                if ((e.shiftkey || (e.keycode < 48 || e.keycode > 57)) && (e.keycode < 96 || e.keycode > 105)) {
                    e.preventdefault();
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
                var Title = $("#MainContent_SpecialPageRepeater_txtTitle_0").val();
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
                var MetaKeywords = $("#MainContent_SpecialPageRepeater_txtMetaKeywords_0").val();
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
                var MetaDescription = $("#MainContent_SpecialPageRepeater_txtMetaDescription_0").val();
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
                var FooterDescription = $("#MainContent_SpecialPageRepeater_txtFooterDescription_0").val();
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
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:scriptmanager runat="server" id="scriptmanager" />
    <div style="width: 95%; margin: 0 auto; padding-top: 30px;">
        <p align="center">
            <asp:label id="lblmanageproducts" font-size="20px" runat="server" forecolor="#21568c" style="font-family: arial; font-weight: bold;"
                text="Manage Special Page Content"></asp:label>
        </p>
        <p align="left">
            New Page Name: <asp:TextBox ID="txtPageName" runat="server"></asp:TextBox>
            
            <asp:Button ID="ButtonAdd" runat="server" class="style1" Text="Add New Page" OnClick="ButtonAdd_Click"  />
             <asp:Label ID="lblMsg1" runat="server" ForeColor="Red" Font-Bold="true" Font-Size="Medium" Visible="false"  Text="PageName created"></asp:Label>
       </p>
        
       
         <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Font-Bold="true" Font-Size="Medium" Visible="false" Text="Please Enter PageName"></asp:Label>
         <p align="center">
         
            <asp:button id="Button1" text="Save"  class="style1" OnClick="Save" runat="server" />
        </p>

        <p align="right">
            PageName :
            <asp:DropDownList ID="ddlSpecialPages" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlSpecialPages_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="Select  Page"
                ControlToValidate="ddlSpecialPages" Display="Dynamic" ErrorMessage="Select  Page"
                ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
 </p>
     <asp:Repeater ID="SpecialPageRepeater" runat="server">
        

             <HeaderTemplate>
                <table id="tblCustomers" border="0" align="Center" width="90%" cellpadding="0" cellspacing="0" >
                    <thead>
                        <tr>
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
                    <td style="width: 10px;text-align:center">
                        <asp:CheckBox ID="chkCityName" runat="server" />
                        <asp:Label ID="lblCityName" Text='<%# Eval("CityName") %>' runat="server" /></td>
                    <td>
                        <asp:TextBox ID="txtTitle" TextMode="MultiLine"  Text='<%# Eval("Title") %>' Placeholder="Title" Width="90%" Height="60px" runat="server"/>
                       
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

         <p align="center">
            <asp:button id="Button2" text="Save"  class="style1" OnClick="Save" runat="server" />
        </p>
</asp:Content>
