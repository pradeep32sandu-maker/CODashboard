<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageOccasions.aspx.cs" Inherits="CODashboard.ManageOccasions" ValidateRequest="false"%>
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
     <div align="center" style="height: auto; width: 1000px; color: #21568c; margin: 0 auto; padding-top: 30px;">
          
        <p align="center">   
      <asp:Label ID="lblManageOccasions" Font-Size="20px" runat="server" Text="Manage Occasions"  ForeColor="#21568c"></asp:Label>
         </p>
         <table width ="55%" align="center" cellpadding="2px" cellspacing="2px">
             
             <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblOccasionName" runat="server" Text="Occasion Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtOccasionName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="OccasionName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtOccasionName" ErrorMessage="Enter Occasion Name" ToolTip="Select Occasion Name"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
            </tr>
             <tr>
                 <td align="center">
                     <span style="color:red;">*</span>
                     <asp:Label ID="lblOccasionImage" runat="server" Text="Occasion Image :"></asp:Label>
                 </td>
                 <td align="left" style="padding-right: 70px; padding-bottom: 10px;">
                    <asp:FileUpload ID="fupOccasionImage" runat="server" />
                    <br />
                     </td>
             </tr>
              <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblDescription" runat="server" Text="Seo Occasion Name:"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtSeoOccasionName" runat="server" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="SeoOccasionName" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtSeoOccasionName" ErrorMessage="Enter Seo Occasion Name" ToolTip="Select Seo Occasion Name"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
           </tr>
             <tr>
                <td align="right">
                    <span style="color: Red;">*</span>
                    <asp:Label ID="lblRichSnippetContent" runat="server" Text="Rich Snippet Content:"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtRichSnippetContent"  runat="server" TextMode="MultiLine" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="reqRichSnippetContent" runat="server" CssClass="failureNotification"
                        ControlToValidate="txtRichSnippetContent" ErrorMessage="Enter Rich Snippet Content" ToolTip="Select Rich Snippet"
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                </td>
           </tr>

            
             <tr align="center">
                <td style="padding-right: 25px" align="center" colspan="2">
                      <asp:Button ID="btnAdd" runat="server" Text="Add" class="style1"
                        ValidationGroup="LoginUserValidationGroup" OnClick="btnAdd_Click" />
                       <asp:Button ID="btnUpdate" runat="server" Text="Update" class="style1" 
                           ValidationGroup="LoginUserValidationGroup" OnClick="btnUpdate_Click"/>
                       <asp:Button ID="btnReset" runat="server" Text="Reset" Class="style1" 
                        ValidationGroup="LoginUserValidationGroup"  OnClick="btnReset_Click" />
                 </td>
            </tr>
          </table>
          <p style="width: 674px; height: 25px" align="center">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="New Occasion Created Successfully"></asp:Label>
            <br />
        </p>

          <asp:GridView ID="gvOccasions" runat="server" Width="50%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
            AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnSelectedIndexChanged="gvOccasions_SelectedIndexChanged" OnPageIndexChanging="gvOccasions_PageIndexChanging" OnRowCommand="gvOccasions_RowCommand" >
            <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
            <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
            <Columns>
                <asp:BoundField DataField="OccasionId" HeaderText="OccasionId">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <asp:Image ID="imgButton" runat="server" Width="60px" Height="60px"
                            ImageUrl='<%#Bind("OccasionImageUrl") %>'></asp:Image>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="OccasionName">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkOccasionName" runat="server" CommandArgument='<%#Eval("OccasionId") %>'
                            CommandName="ViewOccasions" Text='<%#Bind("OccasionName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:TemplateField>
                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SeoOccasionName">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSeoOccasionName" runat="server" CommandArgument='<%#Eval("OccasionId") %>'
                            CommandName="ViewOccasions" Text='<%#Bind("SEOOccasionName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="RichSnippetContent" >
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkRichSnippetContent" runat="server" 
                            Text='<%#Bind("RichSnippetContent") %>' ></asp:LinkButton>
                    </ItemTemplate>
                   </asp:TemplateField>

                
               
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("OccasionId") %>'
                            Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                   <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("OccasionId") %>'
                            CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />

                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); " 
                            CommandName="DeleteRow" CommandArgument='<%#Eval("OccasionId") %>' CausesValidation="False">Delete</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:TemplateField>
            </Columns>
            <PagerSettings PreviousPageImageUrl="~/Admin/ManageUSSubCategories.aspx.cs" />
            <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
            <FooterStyle BackColor="" ForeColor="white" />
        </asp:GridView>
         </div>
</asp:Content>
