<%@ Page Title="Associate Percentage" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AssociatePercentage.aspx.cs" Inherits="CODashboard.AssociatePercentage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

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
            /*margin: 14px -55px -24px 100px;*/
            margin: 9px -75px -24px 102px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }
        .auto-style3 {
            margin-left: 58px;
        }
        .auto-style4 {
            width: 85%;
        }
    </style>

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
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <div style="width: 90%; margin: 0 auto; padding-top: 30px;">

        <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>

        <table width="100%" cellpadding="0" style="color: #21568c;" cellspacing="0" border="0" align="center">

            <p align="center">
                <asp:Label ID="lblAssociatePercentage" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                    Text="Associate Percentage"></asp:Label>
            </p>

            <tr>
                <td>&nbsp;</td>
                <td>
                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label></td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label1" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Select Associate :
                </td>
                <td height="25" align="left" class="style4">
                    <asp:DropDownList ID="ddlAssociate" runat="server" Width="220px" Height="33px" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlAssociate_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="lblassociate" runat="server" ForeColor="Red" Text="Please Select Associate" Visible="false"></asp:Label>
                </td>
            </tr>


            <tr>
                <td height="25" align="right" valign="top" class="style3">
                    <asp:Label ID="Label3" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    SubCategory Name:
                </td>
                <td colspan="2" valign="top" class="style4">
                    <asp:TextBox ID="txtSubCategoryName" runat="server" Visible="false" CssClass="auto-style3" OnTextChanged="txtSubCategoryName_TextChanged"></asp:TextBox>
                    <asp:CustomValidator ForeColor="Red" ID="cv1" runat="server" ErrorMessage="Select atleast one Subcatagory" ClientValidationFunction="ChequarSelecciondeTipoModificacion"></asp:CustomValidator>
                </td>
            </tr>

            <tr>
                <td class="auto-style1"></td>

                <td align="left" valign="top" class="auto-style2">
                    <div id="subcategorychck" visible="true" runat="server" style="height: auto; border: solid 1px; width: auto; padding: 10px 10px 20px 10px">
                        <asp:CheckBoxList ID="chkblist" runat="server" CellPadding="2" RepeatColumns="4" CellSpacing="2">
                        </asp:CheckBoxList>

                    </div>
                </td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label6" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    Percentage :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtPercentage" runat="server" MaxLength="3"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqpercentage" runat="server" Display="Dynamic" ControlToValidate="txtPercentage" ForeColor="Red" ErrorMessage="Percentage Required"></asp:RequiredFieldValidator>
                    <cc1:FilteredTextBoxExtender ID="E3" runat="server" TargetControlID="txtPercentage" FilterType="Numbers">
                    </cc1:FilteredTextBoxExtender>
                </td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label2" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    From Date :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtStartDate" runat="server" ></asp:TextBox>
                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    (view in MM/dd/yyyy)
                                              
                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                    <br />
                    <asp:Label ID="lblstartdate" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label>
                </td>
            </tr>

            <tr>
                <td height="25" align="right" class="style3">
                    <asp:Label ID="Label4" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                    To Date :
                </td>
                <td height="25" align="left" style="padding: 5px 0px 0px 5px;">
                    <asp:TextBox ID="txtEndDate" runat="server" ></asp:TextBox>
                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                        AlternateText="Click here to display Calender" />
                    (view in MM/dd/yyyy)
                                              
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgEndDate" CssClass="cal_Theme1"
                            TargetControlID="txtEndDate">
                        </cc1:CalendarExtender>
                    <br />
                    <asp:Label ID="lblenddate" runat="server" ForeColor="Red" Text="" Visible="false"></asp:Label>
                </td>
            </tr>

            <tr>
                <td></td>
                <td align="left" style="padding-left: 5px;">

                    <asp:Button ID="btnAdd" class="style1" runat="server" Text="ADD" Display="Dynamic" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnreset" class="style1" runat="server" Text="RESET" Display="Dynamic" CausesValidation="false" OnClick="btnreset_Click" />
                </td>
            </tr>
        </table>
        <p align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
        </p>
        <br />
        
        <div id="grdvw" style="margin: 0 auto; padding-top: 10px; color: #21568c;" class="auto-style4"> 
            <asp:Label ID="lblCityName" runat="server" ForeColor="Red" ></asp:Label>
            <asp:GridView ID="gvSubCategories" runat="server" Width="100%" CellPadding="4" GridLines="None" OnRowCommand="gvSubCategories_RowCommand"
                AutoGenerateColumns="False">

                <RowStyle BackColor="#eaeff7" ForeColor="Black" Height="40px" Font-Size="12px" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="1px" BorderColor="#012C5F" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />

                <Columns>
                    <asp:BoundField DataField="AssociateName" HeaderText="Associate Name" ItemStyle-Height="40px">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SubCategoryId" HeaderText="SubCategoryId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SubCategoryName" HeaderText="SubCategory Name">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Percentage" HeaderText="Percentage">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="FromDate" HeaderText="From Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="ToDate" HeaderText="To Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="EditedDate" HeaderText="Edited Date">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="EditedBy" HeaderText="Edited By">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("Sno") %>'
                                CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>

                    <%-- <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("SubCategoryId") %>'
                                Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>--%>

                    <%--<asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                            CommandName="DeleteRow" CommandArgument='<%#Eval("SubCategoryId") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>--%>
                </Columns>
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                <FooterStyle BackColor="" ForeColor="white" />
            </asp:GridView>
            <br />
            <br />
        </div>
    </div>
</asp:Content>

