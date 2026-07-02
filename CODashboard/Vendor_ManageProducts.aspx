<%@ Page Title="Vendor_ManageProducts" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Vendor_ManageProducts.aspx.cs" Inherits="CODashboard.Vendor_ManageProducts" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server" title="ManageProducts ">
    <script type="text/javascript">
        function CheckItem1(checkBoxList) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var s1 = "";
            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerHTML;
                    s1 = s1 + ", " + options[i].value;

                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length);
                s1 = s1.substring(2, s1.length);
                //sacar la primer 'coma'
            }
            var TxtBox = document.getElementById("<%=txtProductOptn1.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidVal2.ClientID %>').value = s;
            document.getElementById('<%=hidValue2.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        //Script para incluir en el ComboBox1 cada item chekeado del chkListMateriales
        function CheckItem2(checkBoxList) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var s1 = "";
            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerHTML;
                    s1 = s1 + ", " + options[i].value;
                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length); //sacar la primer 'coma'
                s1 = s1.substring(2, s1.length);

            }
            var TxtBox = document.getElementById("<%=txtProductOptn2.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=Hidden1.ClientID %>').value = s;
            document.getElementById('<%=hidValue3.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        //Script para incluir en el ComboBox1 cada item chekeado del chkListMateriales
        function CheckItem3(checkBoxList) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var s1 = "";
            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerHTML;
                    s1 = s1 + ", " + options[i].value;
                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length); //sacar la primer 'coma'
                s1 = s1.substring(2, s1.length);
            }
            var TxtBox = document.getElementById("<%=txtProductOptn3.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=Hidden2.ClientID %>').value = s;
            document.getElementById('<%=hidValue4.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        //Script para incluir en el ComboBox1 cada item chekeado del chkListMateriales
        function CheckItem4(checkBoxList) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var s1 = "";
            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerHTML;
                    s1 = s1 + ", " + options[i].value;
                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length); //sacar la primer 'coma'
                s1 = s1.substring(2, s1.length);
            }
            var TxtBox = document.getElementById("<%=txtProductOptn4.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=Hidden3.ClientID %>').value = s;
            document.getElementById('<%=hidValue5.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        //Script para incluir en el ComboBox1 cada item chekeado del chkListMateriales
        function CheckItem5(checkBoxList) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var s1 = "";
            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerHTML;
                    s1 = s1 + ", " + options[i].value;
                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length); //sacar la primer 'coma'
                s1 = s1.substring(2, s1.length);
            }
            var TxtBox = document.getElementById("<%=txtProductOptn5.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=Hidden4.ClientID %>').value = s;
            document.getElementById('<%=hidValue6.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript" language="javascript">

        function ValidateFileUpload(Source, args) {
            var fuData = document.getElementById("<%= fluProductSmallImage.ClientID %>");
            var FileUploadPath = fuData.value;

            if (FileUploadPath == '') {
                // There is no file selected 
                args.IsValid = false;
            } else {
                var Extension = FileUploadPath.substring(FileUploadPath.lastIndexOf('.') + 1).toLowerCase();

                if (Extension == "gif" || Extension == ".GIF") {
                    args.IsValid = true; // Valid file type
                } else {
                    args.IsValid = false; // Not valid file type
                }
            }
        }

    </script>
    <style type="text/css">
        .style1 {
            width: 280px;
        }

        .style2 {
            width: 263px;
        }

        .style3 {
            width: 280px;
        }

        tr.spaceUnder > td {
            padding-bottom: 1em;
        }

        .FontforWaterMark {
            font-size: x-small;
        }
    </style>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <%--<script language="javascript" type="text/javascript">    
function validate(){
    if(document.mproducts.ddlSubSubCategroyName.value == ""){
        alert( "First Name cannot be empty" );
        document.form.ddlSubSubCategroyName.focus();
        return false;

    </script>--%>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManagermanageproducts" runat="server">
        </cc1:ToolkitScriptManager>
    <p align="center">
        <asp:Label ID="lblManageProducts" Font-Size="19px" align="center" runat="server"
            Text="Manage Products" Font-Bold="true"></asp:Label>
    </p>
    <p align="right">
        ProductID :<asp:TextBox ID="txtSearchProductId" runat="server"></asp:TextBox>

        <asp:Button ID="btnSearch" runat="server" ValidationGroup="Search"
            Height="22px" Text="SEARCH" OnClick="btnSearch_Click"
            EnableViewState="False" PostBackUrl="~/Admin/ManageProducts.aspx" /><br />
        <asp:RequiredFieldValidator ID="reqSearch" runat="server" ControlToValidate="txtSearchProductId"
            Display="Dynamic" ValidationGroup="Search" ErrorMessage="Enter ProductId to Search"
            ForeColor="Red"></asp:RequiredFieldValidator>

    </p>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSaveProduct" />
        </Triggers>
        <ContentTemplate>
            <table id="mproducts" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td colspan="4" align="center">
                        <asp:Label ID="lblMsg" ForeColor="Red" runat="server"></asp:Label>
                    </td>
                </tr>
                <caption>
                    <caption>
                        <br />
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span>SubCategoryName:
                            </td>
                            <td align="left" colspan="3">
                                <asp:DropDownList ID="ddlSubCategroyName" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="Select SubCategory"
                                    ControlToValidate="ddlSubCategroyName" Display="Dynamic" ErrorMessage="Select SubCategory"
                                    ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span> ProductID :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtProductId" runat="server" ReadOnly="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtProductId"
                                    Display="Dynamic" ErrorMessage="Enter ProductId" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span> VendorCode :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtVendorcode" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtVendorcode"
                                    Display="Dynamic" ErrorMessage="Enter Vendor Code" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span> ProductName :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtproductName" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtproductName"
                                    Display="Dynamic" ErrorMessage="Enter Product Name" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trMetakeywrds" runat="server">
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Meta KeyWords :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtKeyWords" runat="server" Height="50px" TextMode="MultiLine" Width="246px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtKeyWords"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="trMetadescription" runat="server">
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Meta Description :
                            </td>
                            <td align="left" colspan="3">
                                <asp:TextBox ID="txtMetaDescrptn" runat="server" TextMode="MultiLine" Width="400px"
                                    Height="71px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtMetaDescrptn"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Description :
                            </td>
                            <td align="left" colspan="3">
                                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Style="margin-top: 0px"
                                    Height="96px" Width="401px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtDescription"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span> Product Price :&nbsp;
                            </td>
                            <td align="left" colspan="3">
                                <asp:TextBox ID="txtProductprice" runat="server" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtProductprice"
                                    Display="Dynamic" ErrorMessage="Price Required" ForeColor="Red"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" ValidChars="."
                                    FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtProductprice">
                                </cc1:FilteredTextBoxExtender>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <span style="color: Red;">*</span> Brand :
                            </td>
                            <td align="left" colspan="3">
                                <asp:DropDownList ID="ddlBrands" runat="server">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Occasion :
                            </td>
                            <td align="left" colspan="3">
                                <asp:LinkButton ID="lnkSelectallgrnoccasion" runat="server" CausesValidation="False"
                                    Text="Select All" OnClick="lnkSelectallgrnoccasion_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnselectallgrnoccasion" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px" Text="UnSelect All" OnClick="lnkUnselectallgrnoccasion_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkProductoccasions" runat="server" RepeatDirection="Horizontal"
                                    RepeatColumns="3">
                                </asp:CheckBoxList>
                                <asp:CustomValidator ForeColor="Red" ID="cv1" runat="server" ErrorMessage="Please Select Employee"
                                    ClientValidationFunction="ChequarSelecciondeTipoModificacion"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Recipients :
                            </td>
                            <td align="left" colspan="3">
                                <asp:LinkButton ID="lnkSelectAllRecipients" runat="server" CausesValidation="False"
                                    Text="Select All" OnClick="lnkSelectAllRecipients_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnSelectAllRecipients" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px" Text="UnSelect All" OnClick="lnkUnSelectAllRecipients_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkPrdRecipients" runat="server" RepeatDirection="Horizontal"
                                    RepeatColumns="3">
                                </asp:CheckBoxList>
                                <asp:CustomValidator ID="CustomValidator3" runat="server" Display="Dynamic" ClientValidationFunction="ValidateCheckBox1"
                                    ForeColor="Red"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Relationships :
                            </td>
                            <td align="left" colspan="3">
                                <asp:LinkButton ID="lnkSelectAllRelationship" runat="server" CausesValidation="False"
                                    Text="Select All" OnClick="lnkSelectAllRelationship_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnSelectAllRelationship" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px" Text="UnSelect All" OnClick="lnkUnSelectAllRelationship_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkPrdrelationships" runat="server" RepeatDirection="Horizontal"
                                    RepeatColumns="3">
                                </asp:CheckBoxList>
                                <asp:CustomValidator ID="CustomValidator4" runat="server" Display="Dynamic" ClientValidationFunction="ValidateCheckBox2"
                                    ForeColor="Red"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Sunsigns :
                            </td>
                            <td align="left" colspan="3">
                                <asp:LinkButton ID="lnkSelectAllSunSigns" runat="server" CausesValidation="False"
                                    Text="Select All" OnClick="lnkSelectAllSunSigns_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnSelectAllSunSigns" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px" Text="UnSelect All" OnClick="lnkUnSelectAllSunSigns_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkPrdSunsigns" runat="server" RepeatDirection="Horizontal"
                                    RepeatColumns="3">
                                </asp:CheckBoxList>
                                <asp:CustomValidator ID="CustomValidator5" runat="server" Display="Dynamic" ClientValidationFunction="ValidateCheckBox3"
                                    ForeColor="Red"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label10" runat="server" ForeColor="red" Text="*"></asp:Label>
                                Delivery Information :&nbsp;
                            </td>
                            <td colspan="3">
                                <asp:DropDownList ID="ddlDeliveryInfo" runat="server" Style="margin-left: 0px">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="ddlDeliveryInfo"
                                    Display="Dynamic" ErrorMessage="Info Required" ForeColor="Red" InitialValue="Select DeliveryInfo"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <table id="Table1" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td class="auto-style3">Select Weight Clause :
                                </td>
                                <td style="text-align: left" class="style5">
                                    <br />
                                    <asp:TextBox ID="txtWeight" Width="30px" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlWeightClause" runat="server">
                                    </asp:DropDownList>
                                    &nbsp
                                   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtWeight" runat="server" ForeColor="Red" ErrorMessage="Provide the Weight of the Product If not with 0"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <caption>
                                <br />
                                <tr>
                                    <td class="auto-style3">Select Height Clause :
                                    </td>
                                    <td class="style5" style="text-align: left">
                                        <br />
                                        <asp:TextBox ID="txtHeight" Width="30px" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlHeight" runat="server">
                                        </asp:DropDownList>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style3">Select Length Clause :
                                    </td>
                                    <td style="text-align: left">
                                        <br />
                                        <asp:TextBox ID="txtLength" Width="30px" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlLength" runat="server">
                                        </asp:DropDownList>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <div>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <table width="100%">
                                                        <caption>
                                                            <p style="font-size: small" align="left">
                                                                Adding Values to Options Table
                                                            </p>
                                                            <tr>
                                                                <td align="left" class="style3" valign="top" width="100%">
                                                                    <table id="Table2" runat="server" width="100%">
                                                                        <tr>
                                                                            <td align="left" class="strongTxt" valign="top">
                                                                                <b>Product Options</b>
                                                                            </td>
                                                                            <td align="left" class="strongTxt" valign="top">
                                                                                <b>Product Option Values</b>
                                                                            </td>
                                                                            <td align="left" class="strongTxt" valign="top">Price for Options Selected Seperated By &#39;<span style="color: Red;">,</span>&#39;
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More" runat="server" valign="top">
                                                                            <td valign="top">
                                                                                <asp:DropDownList ID="ddlProductOptns1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptns1_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="Span2"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtProductOptn1" runat="server" Font-Size="X-Small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtProductOptn1"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="Select Options" />
                                                                                <cc1:PopupControlExtender ID="PopupControlExtender2" runat="server" PopupControlID="Panel1"
                                                                                    Position="Bottom" TargetControlID="txtProductOptn1">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidVal2" id="hidVal2" runat="server" />
                                                                                <input type="hidden" name="hidValue2" id="hidValue2" runat="server" />
                                                                                <asp:Panel ID="Panel1" runat="server" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="Vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chklstProductOpts1" runat="server" onclick="CheckItem1(this)"
                                                                                        SelectionMode="Multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtPrice1" runat="server"
                                                                                    Style="height: 22px"></asp:TextBox>
                                                                                <cc1:FilteredTextBoxExtender ID="ftxtextedTxtPrice1" runat="server" FilterType="Numbers" TargetControlID="txtPrice1" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                                <br />
                                                                            </td>
                                                                            <td valign="top">
                                                                                <asp:LinkButton ID="lnkMore" runat="server" CausesValidation="False" OnClick="lnkMore_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td visible="true">
                                                                                <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" OnClick="lnkDelete_Click"
                                                                                    Text="Remove"></asp:LinkButton>
                                                                                <img src="../images/exit1.png" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More1" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn2_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="Span3"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtProductOptn2" runat="server" Font-Size="X-Small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtProductOptn2"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="Select Options" />
                                                                                <cc1:PopupControlExtender ID="PopupControlExtender1" runat="server" PopupControlID="Panel2"
                                                                                    Position="Bottom" TargetControlID="txtProductOptn2">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidVal" id="Hidden1" runat="server" />
                                                                                <input type="hidden" name="hidValue3" id="hidValue3" runat="server" />
                                                                                <asp:Panel ID="Panel2" runat="server" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="Vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chklstProductOpts2" runat="server" onclick="CheckItem2(this)"
                                                                                        SelectionMode="Multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtPrice2" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td style="padding-right: 15px;" valign="top">
                                                                                <asp:LinkButton ID="LnkMore1" runat="server" CausesValidation="False" OnClick="LnkMore1_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkDelete1" runat="server" CausesValidation="False" OnClick="lnkDelete1_Click"
                                                                                    Text="Remove">Remove<img src="../images/exit1.png" /></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More2" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn3" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn3_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="Span4"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtProductOptn3" runat="server" Font-Size="X-Small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtProductOptn3"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="Select Options" />
                                                                                <cc1:PopupControlExtender ID="PopupControlExtender3" runat="server" PopupControlID="Panel3"
                                                                                    Position="Bottom" TargetControlID="txtProductOptn3">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidVal" id="Hidden2" runat="server" />
                                                                                <input type="hidden" name="hidValue4" id="hidValue4" runat="server" />
                                                                                <asp:Panel ID="Panel3" runat="server" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="Vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chklstProductOpts3" runat="server" onclick="CheckItem3(this)"
                                                                                        SelectionMode="Multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtPrice3" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="LnkMore2" runat="server" CausesValidation="False" OnClick="LnkMore2_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkDelete2" runat="server" CausesValidation="False" OnClick="lnkDelete2_Click"
                                                                                    Text="Remove">Remove<img src="../images/exit1.png" /></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More3" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn4" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn4_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="Span5"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtProductOptn4" runat="server" Font-Size="X-Small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtProductOptn4"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="Select Options" />
                                                                                <cc1:PopupControlExtender ID="PopupControlExtender4" runat="server" PopupControlID="Panel4"
                                                                                    Position="Bottom" TargetControlID="txtProductOptn4">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidVal" id="Hidden3" runat="server" />
                                                                                <input type="hidden" name="hidValue5" id="hidValue5" runat="server" />
                                                                                <asp:Panel ID="Panel4" runat="server" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="Vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chklstProductOpts4" runat="server" onclick="CheckItem4(this)"
                                                                                        SelectionMode="Multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtPrice4" runat="server"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                                <br />
                                                                            </td>
                                                                            <td class="style2">
                                                                                <asp:LinkButton ID="LnkMore3" runat="server" CausesValidation="False" OnClick="LnkMore3_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td class="style3">
                                                                                <asp:LinkButton ID="lnkDelete3" runat="server" CausesValidation="False" OnClick="lnkDelete3_Click"
                                                                                    Text="Remove">Remove<img src="../images/exit1.png" /></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More4" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn5" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn5_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="Span6"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtProductOptn5" runat="server" Font-Size="X-Small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtProductOptn5"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="Select Options" />
                                                                                <cc1:PopupControlExtender ID="PopupControlExtender5" runat="server" PopupControlID="Panel5"
                                                                                    Position="Bottom" TargetControlID="txtProductOptn5">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidVal" id="Hidden4" runat="server" />
                                                                                <input type="hidden" name="hidValue6" id="hidValue6" runat="server" />
                                                                                <asp:Panel ID="Panel5" runat="server" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="Vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chklstProductOpts5" runat="server" onclick="CheckItem5(this)"
                                                                                        SelectionMode="Multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtPrice5" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="LnkMore4" runat="server" CausesValidation="False" OnClick="LnkMore4_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>&nbsp;<asp:LinkButton ID="lnkDelete5" runat="server" CausesValidation="False" OnClick="lnkDelete4_Click"
                                                                                Text="Remove">Remove <img 
                                                                            src="../images/exit1.png" /></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </caption>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdateProgress ID="UpdateProgress2" runat="server">
                                                <ProgressTemplate>
                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                    </td>
                                </tr>
                                <caption>
                                    </td> </td>
                                    <tr>
                                        <td class="auto-style3">
                                            <asp:Label ID="Label8" runat="server" ForeColor="red" Text="*" Width="5px"></asp:Label>
                                            Product SmallImage :
                                        </td>
                                        <td align="left" class="style4">
                                            <br />
                                            <asp:FileUpload ID="fluProductSmallImage" runat="server" />

                                            <br />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style3">
                                            <asp:Label ID="Label9" runat="server" ForeColor="red" Text="*" Width="5px"></asp:Label>
                                            Product BigImage :
                                        </td>
                                        <td class="style3">
                                            <br />
                                            <asp:FileUpload ID="fluBigImg" runat="server" />
                                        </td>

                                    </tr>
                                    <tr id="trdiscount" runat="server">
                                        <td class="auto-style3">&nbsp; Discount :
                                        </td>
                                        <td class="style3">
                                            <asp:TextBox ID="txtDiscount" runat="server"></asp:TextBox>
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style3" colspan="2">

                                            <asp:Image ID="Image1" runat="server" Width="90px" Height="90px" />

                                            <br />
                                            <p align="center">
                                                <asp:Button ID="btnSaveProduct" runat="server" CausesValidation="true" OnClick="btnSaveProduct_Click1" Text="Save Product" />
                                                <asp:Button ID="btnReset" runat="server" CausesValidation="False" Height="26px" OnClick="btnReset_Click1" Text="Reset" Width="74px" />
                                            </p>
                                        </td>
                                    </tr>
                                </caption>
                        </table>
                    </caption>
                </caption>
                </caption>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

