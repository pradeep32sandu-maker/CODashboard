<%@ Page Title="ManageAddonProduct" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageAddonProduct.aspx.cs" Inherits="CODashboard.ManageAddonProduct" ValidateRequest="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="width: 910px; margin: 0 auto; padding-top: 30px;">
        <script type="text/javascript">
            //-- To Validate CheckBoxList
            function ChequarSelecciondeTipoModificacion(source, args) {
                var chkListaTipoModificaciones = document.getElementById('<%= chkblist.ClientID %>');
                var chkLista = chkListaTipoModificaciones.getElementsByTagName("input");
                for (var i = 0; i < chkLista.length; i++) {
                    if (chkLista[i].checked) {
                        args.IsValid = true;
                        return;
                    }
                }
                args.IsValid = false;
            }
            function ChequarCitySelecciondeTipoModificacion(source, args) {
                var chkListaCityTipoModificaciones = document.getElementById('<%= chkCityList.ClientID %>');
                var chkLista = chkListaCityTipoModificaciones.getElementsByTagName("input");
                for (var i = 0; i < chkLista.length; i++) {
                    if (chkLista[i].checked) {
                        args.IsValid = true;
                        return;
                    }
                }
                args.IsValid = false;
            }

            function ValidateFileUpload(Source, args) {
                var fuData = document.getElementById("<%= ImageUpload.ClientID %>");
                var FileUploadPath = fuData.value;

                if (FileUploadPath == '') {
                    // There is no file selected 
                    args.IsValid = "Please Select Image";
                } else {
                    var Extension = FileUploadPath.substring(FileUploadPath.lastIndexOf('.') + 1).toLowerCase();

                    if (Extension == "gif" || Extension == ".GIF") {
                        args.IsValid = true; // Valid file type
                    } else {
                        args.IsValid = "Please Select Image File !"; // Not valid file type
                    }
                }
            }
        </script>
        <cc1:ToolkitScriptManager ID="ToolkitScriptManageraddonproducts" runat="server">
        </cc1:ToolkitScriptManager>
        <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">

            <p align="center">
                <asp:Label ID="lblManageAddonProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                    Text="Manage Addon Products"></asp:Label>
            </p>
            <tr>
                <td></td>
                <td style="height: 50px;" align="right" valign="Middle" width="35%">Product ID :
                    <asp:TextBox ID="txtSearchProductId" runat="server" size="10" Style="margin-left: 5px;" Height="17px" Width="125px"></asp:TextBox>
                    <asp:Button ID="btnsearch" runat="server" class="style5" Text="Search" CausesValidation="False" OnClick="btnsearch_Click" />
                </td>
            </tr>
            <tr>
                <td></td>
                <td align="center">
                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label1" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Product ID :
                </td>
                <td height="25" align="left" class="style4">
                    <asp:TextBox ID="txtProductid" runat="server" ReadOnly="True"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="ReqProductId" runat="server" ControlToValidate="txtProductid" ErrorMessage="ProductId Required" ForeColor="Red"></asp:RequiredFieldValidator>
                     </td>
            </tr>
            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label2" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Product Name :
                </td>
                <td width="80%" height="25" align="left" class="style4">
                    <asp:TextBox ID="txtProductName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ReqProductName" runat="server" ControlToValidate="txtProductName"
                        ForeColor="Red" Display="Dynamic" ErrorMessage="Product Name Required"></asp:RequiredFieldValidator>
                </td>
            </tr>
             <%-- <tr>
                <td align="right" class="style3">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblCategoryName" runat="server" Text="Category Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlCategoryName" Height="30px"
                        runat="server">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="reqSubCategoryname" runat="server" ControlToValidate="ddlCategoryName"
                        ErrorMessage="Select Category Name" InitialValue="Select Category Name" CssClass="failureNotification"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>--%>
             <tr>
                <td height="25" align="right" valign="top" class="style3">
                    <asp:Label ID="Label4" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Description :
                </td>
                <td width="50%" height="90px" align="left" valign="top" class="style4">
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Height="120px"
                        Width="444px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtDescription"
                        ForeColor="Red" Display="Dynamic" ErrorMessage="Required"></asp:RequiredFieldValidator>
                    <asp:Image ID="Image1" runat="server" Width="100px" />
                </td>
            </tr>
           
            <tr>
                <td align="right" class="auto-style3">
                    <asp:Label ID="Label6" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Price :
                </td>
                <td align="left" style="padding: 5px 0px 0px 5px;" class="auto-style4">
                    <asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtprice"
                        ForeColor="Red" Display="Dynamic" ErrorMessage="Price Required"></asp:RequiredFieldValidator>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPrice"
                        FilterType="Custom,Numbers" ValidChars=".">
                    </cc1:FilteredTextBoxExtender>
                </td>
            </tr>
            <tr>
                <td height="25" align="right" valign="top" class="style3">
                    <asp:Label ID="Label3" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    SubCategory Name:
                </td>
                <td colspan="2" valign="top" class="style4">
                    <asp:LinkButton ID="LinkButton1" runat="server" Style="color: red;" CausesValidation="False" OnClick="LinkButton1_Click">Select All</asp:LinkButton>
                    <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                        OnClick="LinkButton2_Click">UnCheck All</asp:LinkButton>
                    <asp:CustomValidator ForeColor="Red" ID="cv1" runat="server" ErrorMessage="Select atleast one Subcatagory" ClientValidationFunction="ChequarSelecciondeTipoModificacion"></asp:CustomValidator>
                </td>
            </tr>

            <tr>
                <td class="auto-style1"></td>

                <td align="left" valign="top" class="auto-style2">
                    <div style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                        <asp:CheckBoxList ID="chkblist" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                        </asp:CheckBoxList>

                    </div>
                </td>

            </tr>
            <tr>
                <td height="25" align="right" valign="top" class="style3">
                    <asp:Label ID="lblCity" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    City Name:
                </td>
                <td colspan="2" valign="top" class="style4">
                    <asp:LinkButton ID="lnkAllCity" runat="server" Style="color: red;" CausesValidation="False" OnClick="lnkAllCity_Click">Select All</asp:LinkButton>
                    <asp:LinkButton ID="lnkRemoveCity" runat="server" CausesValidation="False" Visible="false" Style="color: red;"
                        OnClick="lnkRemoveCity_Click">UnCheck All</asp:LinkButton>
                    <asp:CustomValidator ForeColor="Red" ID="CustomValidator1" runat="server" ErrorMessage="Select atleast one City" ClientValidationFunction="ChequarCitySelecciondeTipoModificacion"></asp:CustomValidator>
                </td>
            </tr>

            <tr>
                <td class="auto-style1"></td>

                <td align="left" valign="top" class="auto-style2">
                    <div style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                        <asp:CheckBoxList ID="chkCityList" runat="server" CellPadding="0" RepeatColumns="3" CellSpacing="0">
                        </asp:CheckBoxList>

                    </div>
                    <br />
              </tr>
            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label5" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Image :
                </td>
                <td class="style4">
                    <asp:FileUpload ID="ImageUpload" runat="server" />
                    <asp:Label ID="lblUplImg" runat="server" Visible="false"></asp:Label>
                   <asp:RequiredFieldValidator ID="reqImgupload" runat="server" ControlToValidate="ImageUpload" Enabled="false" ForeColor="Red" ErrorMessage="Image Required"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblstatus" runat="server" Text="" ForeColor="Red"></asp:Label>
                    <br />
                    <br />
                </td>
                 
            </tr>
          
            <tr>
                
            <br />
                <td></td>
                <td align="left" style="padding-left: 5px;">
                    <asp:Button ID="btnAdd" class="style1" runat="server" Text="ADD" Display="Dynamic" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" class="style1" runat="server" Text="UPDATE" Display="Dynamic" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnreset" class="style1" runat="server" Text="RESET" Display="Dynamic" CausesValidation="false" OnClick="btnCancel_Click" />

                    <br />
                    <br />
                                  </td>


            </tr>

        </table>
    </div>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .style3 {
            width: 38%;
            padding-bottom: 5px;
        }

        .style4 {
            padding-left: 5px;
        }

        .auto-style1 {
            width: 38%;
            height: auto;
        }

        .auto-style2 {
            height: auto;
            padding-left: 5px;
        }

        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 80px;
            margin-bottom: 10px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 100px;
        }


        input[type="checkbox"] {
            margin: 14px -55px -24px 100px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }
        .auto-style3 {
            width: 38%;
            padding-bottom: 5px;
            height: 25px;
        }
        .auto-style4 {
            height: 25px;
        }
    </style>
</asp:Content>
