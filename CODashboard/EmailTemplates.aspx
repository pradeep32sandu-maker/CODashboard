<%@ Page Title="EmailTemplates" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="EmailTemplates.aspx.cs" Inherits="CODashboard.EmailTemplates"  ValidateRequest="false"  %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .style1 {
           background-color:#21568c; 
           border:none; 
           color:white;
           Height:25px;
           Width:100px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <div style="width: 1000px; margin: 0 auto; padding-top: 30px;">
       <%-- <p align="left" style="padding-left: 27px;">
            <asp:Label ID="lblEmailTemplates" Font-Size="20px" runat="server" ForeColor="#004A80" Font-Italic="true"
                Text="Email Templates" Font-Bold="true"></asp:Label>
        </p>--%>
        <table width="100%">
            <tr>
                <td></td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 25px;">
                    <asp:ImageButton ID="imgbtnAddNewTemplate" runat="server" ImageUrl="~/images/Add-Template.gif" Height="30px" Width="120px"
                        OnClick="imgbtnAddNewTemplate_Click" />
                </td>
            </tr>
            <tr>
                <td align="center">
                    <p align="center">
                        <asp:Label ID="lblManageMails" Font-Size="20px" align="center" runat="server" ForeColor="#004A80"
                            Text="Email Templates" Font-Bold="true"></asp:Label>
                    </p>
                </td>
            </tr>
        </table>
    </div>
    <div id="divGridView" runat="server" align="center">
        <asp:GridView ID="grdvwEmailTemplates" runat="server" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" BorderStyle="Ridge"
            AutoGenerateColumns="False" AllowPaging="True" OnRowCommand="grdvwEmailTemplates_RowCommand" Font-Size="14px"
            OnPageIndexChanging="grdvwEmailTemplates_PageIndexChanging" Font-Names="verdana"
            Width="60%">
            <FooterStyle BackColor="#012c5f" ForeColor="#ffffff" />
            <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" HeaderStyle-Font-Size="Smaller">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="Subject" HeaderText="Subject" HeaderStyle-Font-Size="Smaller">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Edit" HeaderStyle-Font-Size="Smaller">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("sno") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete" HeaderStyle-Font-Size="Smaller">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" Text="Delete"
                            CommandArgument='<%#Eval("sno") %>' CausesValidation="False" OnClientClick=" return confirm('Are you sure you want delete'); "></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Justify" />
                </asp:TemplateField>
            </Columns>
            <PagerStyle ForeColor="White" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
        </asp:GridView>
    </div>
    <div align="center" id="divMessage" runat="server" visible="false" style="color: #FF0000">
        * Fields are Mandatory
    </div>
    <div  id="divEdit" runat="server" visible="false" align="center" style="color: #000080">
        <fieldset style="background-color: #E5E5E5; width:70%;">
            <legend>TEMPLATE DETAILS</legend>
            <table width="100%" align="center">
                <tr>
                    <td align="right" style="font-size: 14px;">
                        <span style="color: red">*</span> Title
                    </td>
                    <td align="center">:
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="color: #191970; font-size: 14px;">
                        <span style="color: red">*</span> Subject
                    </td>
                    <td align="center">:
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtSubject" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="color: #191970; font-size: 14px;">
                        <span style="color: red">*</span> Body
                    </td>
                    <td align="center">:
                    </td>
                    <td align="left">
                        <asp:TextBox ID="TextBox1" runat="server" TextMode="MultiLine" Height="345px" Width="520px"></asp:TextBox>
                        <cc1:HtmlEditorExtender ID="editorhtml1" Enabled="true" runat="server" TargetControlID="TextBox1"
                            DisplaySourceTab="true">
                            <Toolbar>
                                <cc1:Undo />
                                <cc1:Redo />
                                <cc1:Bold />
                                <cc1:Italic />
                                <cc1:Underline />
                                <cc1:StrikeThrough />
                                <cc1:Subscript />
                                <cc1:Superscript />
                                <cc1:JustifyLeft />
                                <cc1:JustifyCenter />
                                <cc1:JustifyRight />
                                <cc1:JustifyFull />
                                <cc1:InsertOrderedList />
                                <cc1:InsertUnorderedList />
                                <cc1:CreateLink />
                                <cc1:UnLink />
                                <cc1:RemoveFormat />
                                <cc1:SelectAll />
                                <cc1:UnSelect />
                                <cc1:Delete />
                                <cc1:Cut />
                                <cc1:Copy />
                                <cc1:Paste />
                                <cc1:BackgroundColorSelector />
                                <cc1:ForeColorSelector />
                                <cc1:FontNameSelector />
                                <cc1:FontSizeSelector />
                                <cc1:Indent />
                                <cc1:Outdent />
                                <cc1:InsertHorizontalRule />
                                <cc1:HorizontalSeparator />
                                <cc1:InsertImage />
                            </Toolbar>
                        </cc1:HtmlEditorExtender>
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
    <div id="divSubmit" runat="server" visible="false" align="center">
        <asp:Button ID="btnSubmit" class="style1" runat="server" Text="Submit" OnClick="btnSubmit_Click"  />
        <asp:Button ID="btnReset" class="style1" runat="server" Text="Reset" OnClick="btnReset_Click" />
    </div>
</asp:Content>
