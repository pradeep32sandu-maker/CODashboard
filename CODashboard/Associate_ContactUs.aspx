<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Associate_ContactUs.aspx.cs" Inherits="CODashboard.Associate_ContactUs" %>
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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <cc1:ToolkitScriptManager ID="ToolkitScriptManagerasscontactus" runat="server">
        </cc1:ToolkitScriptManager>
    <div align="center" style="width: 45%; margin: 0 auto; color: #21568c; padding-top: 10px;">
        <fieldset class="login">
            <legend style="color: #21568c; text-align:center; margin-bottom:0px;"><b>CONTACT US</b></legend>
            <table width="500px" align="center">
                <tr>
                    <td align="right" style="padding-left:100px;">
                        <b>To</b>
                    </td>
                    <td width="10px">
                        <b>:</b>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblToMailId" runat="server" Text="contact@Country Oven" Font-Bold="True"
                                   Font-Italic="True" Font-Size="Medium"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lbl1" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                        <b>From</b>
                    </td>
                    <td width="10px">
                        <b>:</b>
                    </td>
                    <td align="left"">
                        <asp:TextBox ID="txtFromMailId" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ErrorMessage="Enter Email ID" Display="Dynamic" ID="reqfldvldtr" runat="server"
                                                        ControlToValidate="txtFromMailId" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" ID="rglrexpvldtr" runat="server" 
                                                        ControlToValidate="txtFromMailId" ErrorMessage="Invalid MailId" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                        ForeColor="Red"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="Label1" runat="server" Text="*" ForeColor="red" Width="5px"></asp:Label>
                        <b>Subject</b>
                    </td>
                    <td width="10px">
                        <b>:</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtSubject" MaxLength="50" runat="server"></asp:TextBox>
                        <cc1:filteredtextboxextender id="FilteredTextBoxExtender7" FilterMode="InvalidChars" InvalidChars="0123456789" FilterType="Custom" runat="server" targetcontrolid="txtSubject"></cc1:filteredtextboxextender>
                        <%--<asp:RegularExpressionValidator ID="revtxtSubject" ControlToValidate="txtSubject" ValidationExpression="^[a-zA-Z]+$" runat="server" ErrorMessage="Enter Alphabets in Subject"></asp:RegularExpressionValidator>--%>
                        <asp:RequiredFieldValidator ID="requiredtxtSubject" runat="server" ControlToValidate="txtSubject"
                                                    ForeColor="Red" ErrorMessage="Subject Cannot be Empty"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" valign="top">
                        <b>Message</b>
                    </td>
                    <td width="10px" valign="top">
                        <b>:</b>
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Width="300px" Height="150px"
                                     MaxLength="250"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="3" align="center" style="padding-left:50px;">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="style1" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Cancel" class="style1" OnClick="btnReset_Click"/>
                    </td>
                </tr>
                <tr>
                    <td id="tdMessage" runat="server" visible="false" colspan="3" align="center" style="color: #FF0000; font-family: Verdana; font-size: 12px; font-weight: bold;">
                    </td>
                </tr>
            </table>
        </fieldset>
    </div>
</asp:Content>