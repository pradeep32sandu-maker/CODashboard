<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="HomePageProducts.aspx.cs" Inherits="CODashboard.HomePageProducts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 90px;
            margin-bottom: 10px;
        }

        #MainContent_CheckHyd {
            width: 25px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
      <div>
            <p align="right">
            SectionType :
            <asp:DropDownList ID="ddlSectiontype" runat="server" Height="30px" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="ddlSectiontype_SelectedIndexChanged" >
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="ReqSection" runat="server" InitialValue="Select  SectionType"
                ControlToValidate="ddlSectiontype" Display="Dynamic" ErrorMessage="Select  SectionType"
                ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>

        </p>
      
         </div>
     <div align:"center" style="padding-top: 30px; color: #21568c; width: 100%;  ">
         <p  align="center">
            <asp:Label ID="lblHomePageProducts" Font-Size="20px"  runat="server" Text="Manage Home Page Products" ForeColor="#21568c"></asp:Label>
        </p>
    <table  width:"100%" cellpadding:"0px" style="color: #21568c;" cellspacing="0" border="0" align="center">
        <tr>
             <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblSectionName" runat="server" Text="SectionName :"></asp:Label></td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtSectionName" runat="server" Style="text-align: left" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="SectionName" runat="server" ControlToValidate="txtSectionName" CssClass="failureNotification" ErrorMessage="Enter Section Name"></asp:RequiredFieldValidator>
                </td>
        </tr>
        <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblSectionType" runat="server" Text="SectionType :"></asp:Label></td>
                <td style="text-align: left;">
                    <asp:TextBox ID="txtSectionType" runat="server" Style="text-align: left" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="SectionType" runat="server" ControlToValidate="txtSectionType" CssClass="failureNotification" ErrorMessage="Enter Section Type"></asp:RequiredFieldValidator>
                </td>
        <tr>
            <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblProductId" runat="server" Text="ProductId:"></asp:Label>
                    <br />
                </td>
                <td align:"left" style="padding-right: 70px">
                    <asp:TextBox ID="txtProductId" runat="server" Style="text-align: left" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ProductId" runat="server" CssClass="failureNotification" ErrorMessage="Enter ProductId" ControlToValidate="txtProductId"></asp:RequiredFieldValidator>
                    <br />
                </td>
        </tr>
         <tr>
            <td align:"right" style="padding-right: 9px;" class="auto-style5">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblSectionUrl" runat="server" Text="SectionUrl:"></asp:Label>
                    <br />
                </td>
                <td align:"left" style="padding-right: 70px">      
                    <asp:TextBox ID="txtSectionUrl" runat="server"  Style="text-align: left" Width="170px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="failureNotification" ErrorMessage="Enter SectionUrl" ControlToValidate="txtSectionUrl"></asp:RequiredFieldValidator>
                    <br />
                </td>
        </tr>
        <tr>
            <td>
                IsHyderabad:
            </td>
            <td>

                <asp:CheckBox ID="CheckHyd" runat="server"/>

            </td>
        </tr>
        <tr>
            <td>&nbsp</td>
            <td>
                <asp:Button ID="btnAdd" CssClass="style1" runat="server" Text="Add" OnClick="btnAdd_Click" />
                <asp:Button ID="btnUpdate" CssClass="style1" runat="server" Text="Update" Visible="false"  CausesValidation="false" OnClick="btnUpdate_Click" />
                 <asp:Button ID="btnReset" CssClass="style1" runat="server" Text="Reset" OnClick="btnReset_Click" />    

            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
       
       
       
    </table>
         <p style="width: 670px; text-align: center;">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text="Home Page Products Created Successfully" Style="text-align: center"></asp:Label>
        </p>
          </div>
    <div id="homepageproducts" style="clear: both; width: 85%; text-align: center; padding: 40px 0px 0px 130px; margin: 0 auto;">
        <asp:HiddenField ID="Hiddenpageid" runat="server" />
        <asp:GridView ID="gvHomePageProducts" runat="server" Width="1000px" AutoGenerateColumns="False" BackColor="White" BorderColor="#cccccc"
            BorderStyle="None" BorderWidth="1px" CellPadding="4" OnRowCommand="gvHomePageProducts_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Section Name">
                    <ItemTemplate>
                        <asp:Label ID="lblSectionName" runat="server" Text='<%# Eval("SectionName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Section Type">
                    <ItemTemplate>
                        <asp:Label ID="lblSectionType" runat="server" Text='<%# Eval("SectionType") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="SectionUrl">
                    <ItemTemplate>
                        <asp:Label ID="lblSectionUrl" runat="server" Text='<%# Eval("SectionUrl") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" Text='<%# Bind("ActiveStatus") %>' CommandArgument='<%# Eval("SectionName") %>' CausesValidation="False"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("SectionName") %>'
                            CausesValidation="False">Edit</asp:LinkButton>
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
    <div id="homepageproductscitywise" style="clear: both; width: 85%; text-align: center; padding: 40px 0px 0px 130px; margin: 0 auto;">
          <asp:GridView ID="gvcitywiseproducts" runat="server" Width="1000px" AutoGenerateColumns="False" BackColor="White" BorderColor="#cccccc"
            BorderStyle="None" BorderWidth="1px" CellPadding="4" OnRowCommand="gvcitywiseproducts_RowCommand">
            <Columns>
             <asp:TemplateField HeaderText="ProductImage">
                    <ItemTemplate>
                            <asp:Image ID="imgButton" runat="server" Width="100px" Height="100px" ImageUrl='<%# Bind("ProductImage") %>'></asp:Image><br />
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="ProductId">
                    <ItemTemplate>
                        <asp:Label ID="lblproductid" runat="server" Text='<%# Eval("ProductId") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="ProductName">
                    <ItemTemplate>
                        <asp:Label ID="lblproductname" runat="server" Text='<%# Eval("ProductName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="IsHyderabad">
                    <ItemTemplate>
                        <asp:Label ID="lblishyderabad" runat="server" Text='<%# Eval("IsHyderabad") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); " CommandName="DeleteRow" CommandArgument='<%#Eval("ProductId") %>' CausesValidation="False">Delete</asp:LinkButton>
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
</asp:Content>
