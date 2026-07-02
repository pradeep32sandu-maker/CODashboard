<%@ Page Title="Delivery Registration form" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="DeliveryRegistrationform.aspx.cs" Inherits="CODashboard.DeliveryRegistrationform" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <script lang="javascript" type="text/javascript">
        function validation() {
            //debugger;
            var str = "";
            if (Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txtDOB").value) > Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txttodate").value)) {
                str = str + ", End Date Must Be Greater Start From Date";
            }
            if (str != "") {
                alert("" + str.substring(1) + ".");
                return false;
            }
        }
    </script>
    <script lang="javascript" type="text/javascript">
        function myFunction() {
            alert("Please Enter Valid Employee ID");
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

        .auto-style1 {
            width: 430px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div style="width: 74%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblManageDeliveryteam" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                Text="Manage Delivery Team"></asp:Label>
        </p>
        <p align="right">
            Employee ID :<asp:TextBox ID="txtSearchDeliveryEmp" Style="margin-left: 5px;" Height="17px" Width="125px" runat="server"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server" class="style5" Text="Search" OnClick="btnSearch_Click" /><br />
            <%-- <asp:RequiredFieldValidator ID="reqSearch" runat="server" ControlToValidate="txtSearchDeliveryEmp"
                 ErrorMessage="Enter Employee ID to Search"
                ForeColor="Red"></asp:RequiredFieldValidator>--%>
        </p>

        <%--        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSaveEmp" />
            </Triggers>
            <ContentTemplate>--%>
        <table>
            <tr>
                <td align="left" class="auto-style1">
                    <asp:Button ID="btnRegistration" Text="New Employee Registration" OnClick="btnRegistration_Click" runat="server" Height="36px" Width="210px" />
                </td>
                <td align="right"></td>
            </tr>
        </table>
        <div id="empdiv" runat="server" style="clear: both; width: 100%; text-align: center; padding: 40px 0px 0px 0px; margin: 0 auto;">
            <asp:GridView ID="gvEmpreg" runat="server" Width="1000px" AutoGenerateColumns="False" BackColor="White" BorderColor="#cccccc"
                BorderStyle="None" BorderWidth="1px" CellPadding="4">
                <Columns>
                    <asp:TemplateField HeaderText="Profile Pic">
                        <ItemTemplate>
                            <asp:Image ID="imgButton" runat="server" Height="100px" Width="100px" ImageUrl='<%# Bind("ImageNameUrl") %>' /><br />
                            <b>Employee ID:</b>
                            <asp:Label ID="lblEmpID" runat="server" Text='<%# Eval("EmployeeID") %>'></asp:Label>
                        </ItemTemplate>

                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Name">
                        <ItemTemplate>

                            <b>Name :</b>
                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>'></asp:Label><br />
                            <b>Nick Name :</b><asp:Label ID="lblNickName" runat="server" Text='<%# Eval("EmpNickName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Mobile No.">
                        <ItemTemplate>
                            <b>Mobile No1 :</b>
                            <asp:Label ID="lblMobileNo" runat="server" Text='<%# Eval("MobileNo1") %>'></asp:Label><br />
                            <b>Mobile No2  :</b>
                            <asp:Label ID="lblMobileNo2" runat="server" Text='<%# Eval("MobileNo2") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Misc">
                        <ItemTemplate>
                            <%--<asp:Label ID="lblAltImageName" runat="server" Text='<%# Eval("altImageTitle") %>'></asp:Label>--%>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                <HeaderStyle BackColor="#012C5F" ForeColor="#FFFFFF" />
                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="center" />
                <RowStyle BackColor="White" ForeColor="#003399" />
                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                <SortedAscendingCellStyle BackColor="#EDF6F6" />
                <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                <SortedDescendingCellStyle BackColor="#D6DFDF" />
                <SortedDescendingHeaderStyle BackColor="#002876" />
            </asp:GridView>
        </div>
        <table id="mproducts" runat="server" visible="false" style="width: auto" cellpadding="0" cellspacing="0">
            <tr>
                <td style="text-align: left; padding: 10px 0px 0px 10px;" colspan="2">
                    <asp:Image ID="Image" runat="server" Height="160px" Width="150px" />
                </td>
            </tr>
            <tr>
                <td align="right" class="auto-style1">
                    <asp:Label ID="lblMsg" ForeColor="Red" runat="server"></asp:Label>

                </td>
                <td align="right"></td>
            </tr>
            <tr align="right">
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Employee ID :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtEmpID" runat="server" ReadOnly="True" Width="225px"></asp:TextBox><asp:Label ID="lblempid" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">
                    <span style="color: Red;">*</span> Employee Full Name :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtEmpName" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblName" runat="server" Visible="false"></asp:Label>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtEmpName"
                        Display="Dynamic" ErrorMessage="Enter Employee Full Name" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">
                    <span style="color: Red;">*</span> Employee Nick Name :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtEmpNickName" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblNickName" runat="server" Visible="false"></asp:Label>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmpNickName" ValidationGroup="save"
                        Display="Dynamic" ErrorMessage="Enter Employee Nick Name" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" class="auto-style1">
                    <span style="color: Red;">*</span> Mobile No 1. :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtMobileNo1" runat="server" Width="225px"></asp:TextBox>
                    <asp:Label ID="lblNMobile1" runat="server" Visible="false"></asp:Label>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtMobileNo1"
                        Display="Dynamic" ErrorMessage="Please Enter Mobile No" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" class="auto-style1">Mobile No 2.  :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtMobileNo2" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblMobile2" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" class="auto-style1">Phone No :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtPhoneNo" runat="server" Style="margin-top: 0px" Width="225px"></asp:TextBox><asp:Label ID="lblPhone" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" class="auto-style1">Email ID :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtEmail" runat="server" Style="margin-top: 0px" Width="225px"></asp:TextBox><asp:Label ID="Label1" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>

            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Address :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Width="225px" Height="52px"></asp:TextBox><asp:Label ID="lblAddress" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>

            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Qualification :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtQualification" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblQualification" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Date of Birth :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtDOB" runat="server"></asp:TextBox><asp:Label ID="lblDOB" runat="server" Visible="false"></asp:Label>
                    <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Width="25px" Height="25px" Style="margin: 0px 0px 11px 2px;" CausesValidation="false" />
                    <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                        TargetControlID="txtDOB">
                    </cc1:CalendarExtender>
                    <asp:RegularExpressionValidator ID="regexpName" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtDOB" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Date of Joining :
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtDOJ" runat="server"></asp:TextBox><asp:Label ID="lblDOJ" runat="server" Visible="false"></asp:Label>
                    <asp:ImageButton ID="imgbtnCalender1" runat="server" ImageUrl="~/images/Calender.jpg" Width="25px" Height="25px" Style="margin: 0px 0px 11px 2px;" CausesValidation="false" />
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender1" CssClass="cal_Theme1"
                        TargetControlID="txtDOJ">
                    </cc1:CalendarExtender>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtDOJ" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4" class="style3">&nbsp;</td>
            </tr>

            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">Bike No :&nbsp;
                </td>
                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtBikeNo" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblBikeNO" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">&nbsp;Car No :
                </td>

                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtCarNo" runat="server" Width="225px"></asp:TextBox><asp:Label ID="lblCarNO" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-bottom: 5px;" class="auto-style1">&nbsp;Description :
                </td>

                <td align="left" colspan="3" class="style3">
                    <asp:TextBox ID="txtDesc" runat="server" Width="225px" TextMode="MultiLine"></asp:TextBox><asp:Label ID="lblDesc" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" style="padding-bottom: 5px;" class="auto-style1">Employee Image :</td>
                <td align="left" colspan="3" class="style3">
                    <asp:FileUpload ID="fluEmpImage" runat="server" ValidationGroup="save" /><asp:Image ID="imgEmp" runat="server" Visible="false" />
                    <asp:CustomValidator ID="ui_revFuUpload" runat="server" ClientValidationFunction="ValidateFileUpload" ControlToValidate="fluEmpImage" Display="Dynamic" ErrorMessage="Select only .jpg or .JPG image" ForeColor="Red"></asp:CustomValidator>
                </td>
            </tr>
            <tr>
                <td align="right" valign="top" style="padding-bottom: 5px;" class="auto-style1">&nbsp;</td>
                <td align="left" colspan="3" class="style3">&nbsp;</td>
            </tr>

            <tr>
                <td colspan="1">&nbsp;</td>

                <td colspan="3" style="text-align: left">

                    <asp:Button ID="btnSaveEmp" runat="server" class="style4" ValidationGroup="save" OnClick="btnSaveEmp_Click" Text="Save" CausesValidation="true" />
                    &nbsp;
                    <asp:Button ID="btnReset" runat="server" CausesValidation="False" class="style4" OnClick="btnReset_Click" Text="Reset" />

                </td>
            </tr>

        </table>
        <%-- </ContentTemplate>
        </asp:UpdatePanel>--%>
    </div>
</asp:Content>
