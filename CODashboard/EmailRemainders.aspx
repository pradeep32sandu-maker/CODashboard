<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="EmailRemainders.aspx.cs" Inherits="CODashboard.EmailRemainders"  ValidateRequest="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
         <table width="100%">
           <tr>
             <td  align="right" style="padding-right: 25px;">
                 <asp:TextBox ID="txtsql"  TextMode="MultiLine" runat="server" Height="187px" Width="320px"></asp:TextBox>
            </td>
               </tr>
             <tr>
            <td align="right" style="padding-right: 25px;">
           <asp:Button ID="btnShowDetails" CssClass="style1" runat="server" Text="Show Details" OnClick="btnShowDetails_Click" />
           </td>
          </tr>
             <tr>
              <td align="center">
                    <p align="center">
              <asp:Label ID="lblRemainders" Font-Size="20px" align="center"  runat="server"
                  ForeColor="#004A80" Font-Bold="true" Text="Email Reminders"></asp:Label>
              </td>
           </tr>
        </table>

   </div>
     <div  id="divEdit" runat="server" visible="true" align="center" style="color: #000080">
        <fieldset style="background-color: #E5E5E5; width:70%;">
            <legend>SEND REMINDERS</legend>
            <table width="100%" align="center">
                <tr>
                    <td align="right" style="font-size: 14px;">
                        <span style="color: red"></span>Test Email
                    </td>
                    <td align="center">:
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtTestEmail" runat="server"></asp:TextBox>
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
                         <asp:RequiredFieldValidator ID="SubjectRequired" runat="server" ControlToValidate="txtSubject"
                            CssClass="failureNotification" ErrorMessage="Subject is required." ToolTip="Subject is required."
                            ValidationGroup="submitValidation"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="color: #191970; font-size: 14px;">
                        <span style="color: red">*</span> Body
                    </td>
                    <td align="center">:
                    </td>
                    <td align="left">
                        <asp:TextBox ID="txtemailbody" runat="server" TextMode="MultiLine" Height="345px" Width="520px"></asp:TextBox>
                         <asp:RequiredFieldValidator ID="Bodyrequired" runat="server" ControlToValidate="txtEmailbody"
                            CssClass="failureNotification" ErrorMessage="Body is required" ToolTip="Body is required"
                            ValidationGroup="submitValidation"></asp:RequiredFieldValidator>
                        <%--<cc1:HtmlEditorExtender ID="editorhtml1" Enabled="true" runat="server" TargetControlID="txtemailbody"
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
                        </cc1:HtmlEditorExtender>--%>
                        
                    </td>
                </tr>
            </table>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </fieldset>
         </div>
    
    <div  id="divSubmit" runat="server" visible="True" align="center">
         <asp:Button ID="btnSubmit" class="style1" runat="server" ValidationGroup="submitValidation" Text="Submit" OnClick="btnSubmit_Click"/>
         <asp:Button ID="btntest"  class="style1" runat="server" ValidationGroup="testValidation" Text="Test" OnClick="btntest_Click"/> 
    </div>
    <div></div>
    <div id="divGridView" runat="server" align="center">
        <asp:GridView ID="grdvwEmailReminders" runat="server">
        </asp:GridView>
    </div>

</asp:Content>
