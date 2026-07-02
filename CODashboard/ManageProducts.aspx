<%@ Page Title="ManageProducts" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageProducts.aspx.cs" Inherits="CODashboard.ManageProducts" ValidateRequest="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" title="ManageProducts ">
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

                if (Extension == "jpg" || Extension == ".JPG") {
                    args.IsValid = true; // Valid file type
                } else {
                    args.IsValid = false; // Not valid file type
                }
            }
        }

    </script>
    <script type="text/javascript">
        function validateCheckbox(source, args) {
            var chkListModules = document.getElementById('<%= chkPrdrelationships.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
    </script>
    <script type="text/javascript">
        function validateCheckbox1(source, args) {
            var chkListModules = document.getElementById('<%= chkProductoccasions.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
    </script>
    <%--For Attribute Table--%>
    <script type="text/javascript">
        function checkitematt1(checkBoxList) {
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
            var TxtBox = document.getElementById("<%=txtattribute1.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidatt1.ClientID %>').value = s;
            document.getElementById('<%=hidatt2.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        function checkitematt2(checkBoxList) {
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
            var TxtBox = document.getElementById("<%=txtattribute2.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidatt3.ClientID %>').value = s;
            document.getElementById('<%=hidatt4.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        function checkitematt3(checkBoxList) {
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
            var TxtBox = document.getElementById("<%=txtattribute3.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidatt5.ClientID %>').value = s;
            document.getElementById('<%=hidatt6.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        function checkitematt4(checkBoxList) {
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
            var TxtBox = document.getElementById("<%=txtattribute4.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidatt7.ClientID %>').value = s;
            document.getElementById('<%=hidatt8.ClientID %>').value = s1;
        }
    </script>
    <script type="text/javascript">
        function checkitematt5(checkBoxList) {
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
            var TxtBox = document.getElementById("<%=txtattribute5.ClientID%>");
            TxtBox.value = s;
            document.getElementById('<%=hidatt9.ClientID %>').value = s;
            document.getElementById('<%=hidatt10.ClientID %>').value = s1;
        }
    </script>

    <script type="text/javascript">

        function OneTextToOther() {

            var first = document.getElementById('<%= txtproductName.ClientID %>').value;

            document.getElementById('<%= txtimagename.ClientID %>').value = first;

        }

    </script>

    <style type="text/css">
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

        input[type="checkbox"] {
            margin: 14px -55px -12px 10px;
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
    <div style="width: 1000px; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageProducts" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text="Manage Products"></asp:Label>
        </p>
        <p align="right">
            ProductID :<asp:TextBox ID="txtSearchProductId" Style="margin-left: 5px;" Height="17px" Width="125px" runat="server"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server" ValidationGroup="Search" class="style5" Text="Search" OnClick="btnSearch_Click" /><br />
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
                        <br />
                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span>SubCategoryName :
                            </td>
                            <td align="left" colspan="3" style="padding-left: 5px;">
                                <asp:DropDownList ID="ddlSubCategroyName" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategroyName_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="Select SubCategory"
                                    ControlToValidate="ddlSubCategroyName" Display="Dynamic" ErrorMessage="Select SubCategory"
                                    ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> ProductID :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtProductId" runat="server" ReadOnly="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtProductId"
                                    Display="Dynamic" ErrorMessage="Enter ProductId" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> VendorCode :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtVendorcode" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtVendorcode"
                                    Display="Dynamic" ErrorMessage="Enter Vendor Code" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> ProductName :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtproductName" runat="server" onkeyup="OneTextToOther()"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtproductName"
                                    Display="Dynamic" ErrorMessage="Enter Product Name" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Meta KeyWords :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtKeyWords" runat="server" Height="50px" TextMode="MultiLine" Width="246px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtKeyWords"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Meta Description :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtMetaDescrptn" runat="server" TextMode="MultiLine" Width="400px"
                                    Height="71px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtMetaDescrptn"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <span style="color: Red;">*</span> Product Description :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Style="margin-top: 0px"
                                    Height="96px" Width="401px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtDescription"
                                    Display="Dynamic" ErrorMessage="Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Alt Image :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtaltimage" runat="server" Width="300px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtaltimage"
                                    Display="Dynamic" ErrorMessage="Enter Alt" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Image Name :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtimagename" runat="server" Width="300px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtimagename"
                                    Display="Dynamic" ErrorMessage="Enter Image Name" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td align="center" colspan="4" class="style3">
                                <asp:Label ID="lblerrormsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Product Price :&nbsp;
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtProductprice" runat="server" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtProductprice"
                                    Display="Dynamic" ErrorMessage="Price Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" ValidChars="."
                                    FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtProductprice">
                                </cc1:FilteredTextBoxExtender>
                                &nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Half Price :&nbsp;
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txthalfprice" runat="server" AutoPostBack="True"></asp:TextBox>
                               
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txthalfprice"
                                    Display="Dynamic" ErrorMessage="Half Price Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" ValidChars="."
                                    FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txthalfprice">
                                </cc1:FilteredTextBoxExtender>
                                &nbsp;
                            </td>
                            
                        </tr>
                        <tr>
                            <td align="right" style="padding-bottom: 5px;"></td>
                            <td align="left" style="padding-bottom: 5px;">update half of the price if min weight is 1 kg or else update full price</td></tr>

                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Bakery Price :&nbsp;
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:TextBox ID="txtbakeryprice" runat="server" AutoPostBack="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtbakeryprice"
                                    Display="Dynamic" ErrorMessage="Bakery Price Required" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" ValidChars="."
                                    FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtbakeryprice">
                                </cc1:FilteredTextBoxExtender>
                                &nbsp;
                            </td>
                        </tr>







                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Brand :
                            </td>

                            <td align="left" colspan="3" class="style3">
                                <asp:UpdatePanel ID="updtpanelDeliverydetails" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlBrands" runat="server" Height="30px">
                                        </asp:DropDownList><asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" InitialValue="Select Brand" ControlToValidate="ddlBrands"
                                            Display="Dynamic" ErrorMessage="Select Brand" ForeColor="Red" ValidationGroup="Save">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Product Occasion :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:LinkButton ID="lnkSelectallgrnoccasion" runat="server" CausesValidation="False" Style="color: red;"
                                    Text="Select All" OnClick="lnkSelectallgrnoccasion_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnselectallgrnoccasion" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px; color: red;" Text="UnSelect All" OnClick="lnkUnselectallgrnoccasion_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkProductoccasions" runat="server" RepeatDirection="Horizontal" RepeatColumns="4">
                                </asp:CheckBoxList>
                                <asp:CustomValidator runat="server" ID="CustomValidator1" ForeColor="Red"
                                    ClientValidationFunction="validateCheckbox1"
                                    ErrorMessage="Please select atleast one option"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span> Product Relationships :
                            </td>
                            <td align="left" colspan="3" class="style3">
                                <asp:LinkButton ID="lnkSelectAllRelationship" runat="server" CausesValidation="False" Style="color: red;"
                                    Text="Select All" OnClick="lnkSelectAllRelationship_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lnkUnSelectAllRelationship" runat="server" CausesValidation="False"
                                    Style="padding-left: 10px; color: red;" Text="UnSelect All" OnClick="lnkUnSelectAllRelationship_Click"></asp:LinkButton>
                                <asp:CheckBoxList ID="chkPrdrelationships" runat="server" RepeatDirection="Horizontal" RepeatColumns="4">
                                </asp:CheckBoxList>
                                <asp:CustomValidator runat="server" ID="cvmodulelist" ForeColor="Red"
                                    ClientValidationFunction="validateCheckbox"
                                    ErrorMessage="Please select atleast one option"></asp:CustomValidator>
                            </td>
                        </tr>

                        <tr>
                            <td align="right" style="padding-bottom: 5px;">
                                <span style="color: Red;">*</span>Select Weight Clause :
                            </td>
                            <td colspan="3" class="style3">
                                <br />
                                <asp:TextBox ID="txtWeight" Width="30px" Height="20px" runat="server"></asp:TextBox>
                                <asp:DropDownList ID="ddlWeightClause" runat="server" Height="30px">
                                </asp:DropDownList>
                                &nbsp<br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ControlToValidate="txtWeight" runat="server" ForeColor="Red" ErrorMessage="Provide the Weight of the Product If not with 0" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <table id="Table1" cellpadding="0" cellspacing="0" width="100%">
                            <%-- <tr>
                                    <td><span style="color: Red;">*</span>Select Weight Clause :
                                    </td>
                                    <td style="text-align: left" align="left" colspan="2">
                                        <br />
                                        <asp:TextBox ID="txtWeight" Width="30px" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlWeightClause" runat="server">
                                        </asp:DropDownList>
                                        &nbsp<br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtWeight" runat="server" ForeColor="Red" ErrorMessage="Provide the Weight of the Product If not with 0" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>--%>
                            <caption>
                                <br />
                                <tr>
                                    <td style="border: 1px thin" colspan="2">
                                        <div>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <table style="border-top: 2px solid" width="100%">
                                                        <caption>
                                                            <p style="font-size: small;" align="left">
                                                                Adding Values to Options Table
                                                            </p>
                                                            <tr>
                                                                <td align="left" class="style3" valign="top" width="100%">
                                                                    <table id="Table2" runat="server" width="100%">
                                                                        <tr>
                                                                            <td align="left" valign="top">
                                                                                <b>Product Options</b>
                                                                            </td>
                                                                            <td align="left" valign="top">
                                                                                <b>Product Option Values</b>
                                                                            </td>
                                                                            <td align="left" valign="top">Price for Options Selected Seperated By &#39;<span style="color: Red;">,</span>&#39;
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More" runat="server" valign="top">
                                                                            <td valign="top">
                                                                                <asp:DropDownList ID="ddlProductOptns1" runat="server" AutoPostBack="True" Height="30px" OnSelectedIndexChanged="ddlProductOptns1_SelectedIndexChanged">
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
                                                                                <cc1:FilteredTextBoxExtender ID="ftxtextedTxtPrice1" runat="server" FilterType="Numbers,Custom" TargetControlID="txtPrice1" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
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
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More1" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn2" runat="server" Height="30px" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn2_SelectedIndexChanged">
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
                                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers,Custom" TargetControlID="txtPrice2" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td style="padding-right: 15px;" valign="top">
                                                                                <asp:LinkButton ID="LnkMore1" runat="server" CausesValidation="False" OnClick="LnkMore1_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkDelete1" runat="server" CausesValidation="False" OnClick="lnkDelete1_Click"
                                                                                    Text="Remove">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More2" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn3" runat="server" Height="30px" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn3_SelectedIndexChanged">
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
                                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers,Custom" TargetControlID="txtPrice3" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="LnkMore2" runat="server" CausesValidation="False" OnClick="LnkMore2_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkDelete2" runat="server" CausesValidation="False" OnClick="lnkDelete2_Click"
                                                                                    Text="Remove">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More3" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn4" runat="server" AutoPostBack="True" Height="30px" OnSelectedIndexChanged="ddlProductOptn4_SelectedIndexChanged">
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
                                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers,Custom" TargetControlID="txtPrice4" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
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
                                                                                    Text="Remove">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="More4" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlProductOptn5" runat="server" Height="30px" AutoPostBack="True" OnSelectedIndexChanged="ddlProductOptn5_SelectedIndexChanged">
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
                                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers,Custom" TargetControlID="txtPrice5" FilterMode="ValidChars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtPrice1"
                                                                                    WatermarkCssClass="FontforWaterMark" WatermarkText="Price for Options Values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="LnkMore4" runat="server" CausesValidation="False" OnClick="LnkMore4_Click"
                                                                                    Text="Add More"></asp:LinkButton>
                                                                            </td>
                                                                            <td>&nbsp;<asp:LinkButton ID="lnkDelete5" runat="server" CausesValidation="False" OnClick="lnkDelete4_Click"
                                                                                Text="Remove">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </caption>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdatePanel ID="updatepanel3" runat="server">
                                                <ContentTemplate>
                                                    <table style="border-top: 2px solid" width="100%">
                                                        <caption>
                                                            <p style="font-size: small;" align="left">
                                                                Adding Values to Attribute Table
                                                            </p>
                                                            <tr>
                                                                <td align="left" class="style3" valign="top" width="100%">
                                                                    <table id="table3" runat="server" width="100%">
                                                                        <tr>
                                                                            <td align="left" valign="top">
                                                                                <b>Product Attribute</b>
                                                                            </td>
                                                                            <td align="left" valign="top">
                                                                                <b>Product Attribute Values</b>
                                                                            </td>
                                                                            <td align="left" valign="top">Price for Attribute if any Selected Seperated by &#39;<span style="color: red;">,</span>&#39;
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="AttMore1" runat="server" valign="top">
                                                                            <td valign="top">
                                                                                <asp:DropDownList ID="ddlattribute1" runat="server" Height="30px" AutoPostBack="true" OnSelectedIndexChanged="ddlattribute1_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="span1"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattribute1" runat="server" Font-Size="x-small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender11" runat="server" TargetControlID="txtattribute1"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="select attributes" />
                                                                                <cc1:PopupControlExtender ID="popupcontrolextender6" runat="server" PopupControlID="panel1"
                                                                                    Position="bottom" TargetControlID="txtattribute1">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidAtt1" id="hidatt1" runat="server" />
                                                                                <input type="hidden" name="hidAtt2" id="hidatt2" runat="server" />
                                                                                <cc1:HoverMenuExtender ID="hovermenuextender1" runat="server" TargetControlID="txtattribute1" PopupControlID="panel6" PopupPosition="bottom">
                                                                                </cc1:HoverMenuExtender>
                                                                                <asp:Panel ID="panel6" runat="server" CssClass="panelcss" BackColor="aliceblue" BorderColor="gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chkattribute1" runat="server" onclick="checkitematt1(this)"
                                                                                        selectionmode="multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattrprice1" runat="server"
                                                                                    Style="height: 22px"></asp:TextBox>
                                                                                <cc1:FilteredTextBoxExtender ID="filteredtextboxextender6" runat="server" FilterType="numbers,custom" TargetControlID="txtattrprice1" FilterMode="validchars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender12" runat="server" TargetControlID="txtattrprice1"
                                                                                    WatermarkCssClass="fontforwatermark" WatermarkText="price for attribute values" />
                                                                                <br />
                                                                            </td>
                                                                            <td valign="top">
                                                                                <asp:LinkButton ID="lnkbtnAttAdd1" runat="server" CausesValidation="false"
                                                                                    Text="Add More" OnClick="lnkbtnAttAdd1_Click"></asp:LinkButton>
                                                                            </td>
                                                                            <td visible="true">
                                                                                <asp:LinkButton ID="lnkbtnAttRem1" runat="server" CausesValidation="false"
                                                                                    Text="Remove" OnClick="lnkbtnAttRem1_Click"></asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="AttMore2" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlattribute2" runat="server" AutoPostBack="true" Height="30px" OnSelectedIndexChanged="ddlattribute2_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="span7"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattribute2" runat="server" Font-Size="x-small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>

                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender13" runat="server" TargetControlID="txtattribute2"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="select attributes" />
                                                                                <cc1:PopupControlExtender ID="popupcontrolextender7" runat="server" PopupControlID="panel2"
                                                                                    Position="bottom" TargetControlID="txtattribute2">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidAtt3" id="hidatt3" runat="server" />
                                                                                <input type="hidden" name="hidAtt4" id="hidatt4" runat="server" />
                                                                                <asp:Panel ID="panel7" runat="server" BackColor="aliceblue" BorderColor="gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chkattribute2" runat="server" onclick="checkitematt2(this)"
                                                                                        selectionmode="multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattrprice2" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:FilteredTextBoxExtender ID="filteredtextboxextender7" runat="server" FilterType="numbers,custom" TargetControlID="txtattrprice2" FilterMode="validchars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender14" runat="server" TargetControlID="txtattrprice2"
                                                                                    WatermarkCssClass="fontforwatermark" WatermarkText="price for attribute values" />
                                                                            </td>
                                                                            <td style="padding-right: 15px;" valign="top">
                                                                                <asp:LinkButton ID="lnkbtnAttAdd2" runat="server" CausesValidation="false"
                                                                                    Text="Add More" OnClick="lnkbtnAttAdd2_Click"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkbtnAttRem2" runat="server" CausesValidation="false"
                                                                                    Text="remove" OnClick="lnkbtnAttRem2_Click">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="AttMore3" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlattribute3" runat="server" AutoPostBack="true" Height="30px" OnSelectedIndexChanged="ddlattribute3_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="span8"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattribute3" runat="server" Font-Size="x-small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender15" runat="server" TargetControlID="txtattribute3"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="select attributes" />
                                                                                <cc1:PopupControlExtender ID="popupcontrolextender8" runat="server" PopupControlID="panel3"
                                                                                    Position="bottom" TargetControlID="txtattribute3">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidAtt5" id="hidatt5" runat="server" />
                                                                                <input type="hidden" name="hidAtt6" id="hidatt6" runat="server" />
                                                                                <asp:Panel ID="panel8" runat="server" BackColor="aliceblue" BorderColor="gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chkattribute3" runat="server" onclick="checkitematt3(this)"
                                                                                        selectionmode="multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattrprice3" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:FilteredTextBoxExtender ID="filteredtextboxextender8" runat="server" FilterType="numbers,custom" TargetControlID="txtattrprice3" FilterMode="validchars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender16" runat="server" TargetControlID="txtattrprice3"
                                                                                    WatermarkCssClass="fontforwatermark" WatermarkText="price for attribute values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkbtnAttAdd3" runat="server" CausesValidation="false"
                                                                                    Text="Add More" OnClick="lnkbtnAttAdd3_Click"></asp:LinkButton>
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkbtnAttRem3" runat="server" CausesValidation="false"
                                                                                    Text="Remove" OnClick="lnkbtnAttRem3_Click">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="AttMore4" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlattribute4" runat="server" Height="30px" AutoPostBack="true" OnSelectedIndexChanged="ddlattribute4_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="span9"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattribute4" runat="server" Font-Size="x-small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender17" runat="server" TargetControlID="txtattribute4"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="select attributes" />
                                                                                <cc1:PopupControlExtender ID="popupcontrolextender9" runat="server" PopupControlID="panel4"
                                                                                    Position="bottom" TargetControlID="txtattribute4">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidAtt7" id="hidatt7" runat="server" />
                                                                                <input type="hidden" name="hidAtt8" id="hidatt8" runat="server" />
                                                                                <asp:Panel ID="panel9" runat="server" BackColor="aliceblue" BorderColor="gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chkattribute4" runat="server" onclick="checkitematt4(this)"
                                                                                        selectionmode="multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattrprice4" runat="server"></asp:TextBox>
                                                                                <cc1:FilteredTextBoxExtender ID="filteredtextboxextender9" runat="server" FilterType="numbers,custom" TargetControlID="txtattrprice4" FilterMode="validchars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender18" runat="server" TargetControlID="txtattrprice4"
                                                                                    WatermarkCssClass="fontforwatermark" WatermarkText="price for attribute values" />
                                                                                <br />
                                                                            </td>
                                                                            <td class="style2">
                                                                                <asp:LinkButton ID="lnkbtnAttAdd4" runat="server" CausesValidation="false"
                                                                                    Text="Add More" OnClick="lnkbtnAttAdd4_Click"></asp:LinkButton>
                                                                            </td>
                                                                            <td class="style3">
                                                                                <asp:LinkButton ID="lnkbtnAttRem4" runat="server" CausesValidation="false"
                                                                                    Text="Remove" OnClick="lnkbtnAttRem4_Click">Remove</asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="AttMore5" runat="server" valign="top">
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlattribute5" runat="server" Height="30px" AutoPostBack="true" OnSelectedIndexChanged="ddlattribute5_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                                <span id="span10"></span>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattribute5" runat="server" Font-Size="x-small" ReadOnly="true"
                                                                                    Width="250"></asp:TextBox>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender19" runat="server" TargetControlID="txtattribute5"
                                                                                    WatermarkCssClass="watermarked" WatermarkText="select attribute" />
                                                                                <cc1:PopupControlExtender ID="popupcontrolextender10" runat="server" PopupControlID="panel5"
                                                                                    Position="bottom" TargetControlID="txtattribute5">
                                                                                </cc1:PopupControlExtender>
                                                                                <input type="hidden" name="hidAtt9" id="hidatt9" runat="server" />
                                                                                <input type="hidden" name="hidAtt10" id="hidatt10" runat="server" />
                                                                                <asp:Panel ID="panel10" runat="server" BackColor="aliceblue" BorderColor="gray" BorderWidth="1"
                                                                                    Height="150" ScrollBars="vertical" Width="250">
                                                                                    <asp:CheckBoxList ID="chkattribute5" runat="server" onclick="checkitematt5(this)"
                                                                                        selectionmode="multiple">
                                                                                    </asp:CheckBoxList>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtattrprice5" runat="server"></asp:TextBox>
                                                                                <br />
                                                                                <cc1:FilteredTextBoxExtender ID="filteredtextboxextender10" runat="server" FilterType="numbers,custom" TargetControlID="txtattrprice5" FilterMode="validchars" ValidChars=",."></cc1:FilteredTextBoxExtender>
                                                                                <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender20" runat="server" TargetControlID="txtattrprice5"
                                                                                    WatermarkCssClass="fontforwatermark" WatermarkText="price for attribute values" />
                                                                            </td>
                                                                            <td>
                                                                                <asp:LinkButton ID="lnkbtnAttAdd5" runat="server" CausesValidation="false"
                                                                                    Text="Add More" OnClick="lnkbtnAttAdd5_Click"></asp:LinkButton>
                                                                            </td>
                                                                            <td>&nbsp;<asp:LinkButton ID="lnkbtnAttRem5" runat="server" CausesValidation="false"
                                                                                Text="Remove" OnClick="lnkbtnAttRem5_Click">Remove</asp:LinkButton>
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
                                        <td style="width: 50px; padding-top: 20px;">
                                            <asp:Label ID="Label8" runat="server" ForeColor="red" Text="*" Width="5px"></asp:Label>
                                            Product SmallImage :
                                        </td>
                                        <td style="padding-left: 5px;">
                                            <br />
                                            <asp:FileUpload ID="fluProductSmallImage" runat="server" />

                                            <br />

                                            <asp:CustomValidator ID="ui_revFuUpload" Display="Dynamic" runat="server" ClientValidationFunction="ValidateFileUpload"
                                                ErrorMessage="Select only .jpg or .JPG image" ForeColor="Red" ControlToValidate="fluProductSmallImage"></asp:CustomValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" Display="Dynamic" ControlToValidate="fluProductSmallImage" runat="server" ForeColor="Red" ErrorMessage="Please Select Image"></asp:RequiredFieldValidator>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 50px; padding-top: 20px;">
                                            <asp:Label ID="Label9" runat="server" ForeColor="red" Text="*" Width="5px"></asp:Label>
                                            Product BigImage :
                                        </td>
                                        <td style="padding-left: 5px;">
                                            <br />
                                            <asp:FileUpload ID="fluBigImg" runat="server" />
                                            <br />
                                            <asp:CustomValidator ID="CustomValidator2" Display="Dynamic" runat="server" ClientValidationFunction="ValidateFileUpload1"
                                                ErrorMessage="Select only .jpg or .JPEG image" ForeColor="Red" ControlToValidate="fluBigImg"></asp:CustomValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" Display="Dynamic" ControlToValidate="fluBigImg" runat="server" ForeColor="Red" ErrorMessage="Please Select Image"></asp:RequiredFieldValidator>
                                    </tr>
                                    <tr>
                                        <td class="auto-style4" style="padding-bottom: 10px;">&nbsp; Discount :
                                        </td>
                                        <td class="style3">
                                            <asp:TextBox ID="txtDiscount" Style="margin-top: 15px;" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RequiredFieldValidator ID="reqDiscount" ValidationGroup="Save" ForeColor="Red" ControlToValidate="txtDiscount" runat="server" ErrorMessage="Enter discount Amount IF not with '0' "></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style3" colspan="2">

                                            <asp:Image ID="Image1" runat="server" Width="90px" Height="90px" />

                                            <br />
                                            <p align="center">
                                                <asp:Button ID="btnSaveProduct" runat="server" class="style4" CausesValidation="true" OnClick="btnSaveProduct_Click1" Text="Save Product" ValidationGroup="Save" />
                                                <asp:Button ID="btnReset" runat="server" class="style4" CausesValidation="False" OnClick="btnReset_Click1" Text="Reset" />
                                            </p>
                                        </td>
                                    </tr>
                                </caption>
                        </table>
                    </caption>
                    </caption>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

