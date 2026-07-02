<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageStocks.aspx.cs" Inherits="CODashboard.ManageStocks" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 90px;
            margin: 0px 0px 4px 10px;
        }
        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 26px;
            Width: 80px;
            margin-bottom: 10px;
        }
        .auto-style1 {
            width: 462px;
        }
        .auto-style4 {
            width: 474px;
        }
      </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div align:"center" style="padding-top: 30px; color: #21568c; width: 100%;  ">
         <p align="center">
              <asp:Label ID="lblManageStocks" font-size="Large" runat="server" Text="Manage Stocks" ForeColor="#21568C"></asp:Label>
         </p>

           <p align="right" style="padding-right: 25px;">
            ProductID/VendorCode :<asp:TextBox ID="txtSearchProductId" Style="margin-left: 5px;" Height="17px" Width="125px" runat="server"></asp:TextBox>
         <asp:Button ID="btnSearch" runat="server" ValidationGroup="Search" class="style2" Text="Search" OnClick="btnSearch_Click" />
             <asp:Label ID="lblMsg2" runat="server" ForeColor="Red"></asp:Label>
               <br />

              

         <table  width:"90%" cellpadding:"0px" style="color: #21568c; width: 629px;" cellspacing="0" border="0" align="center">
             <tr>
                 <td class=align:"right" style="padding-right: 9px;" class="auto-style5">
                     <span style="color:red" >*</span>
                     <asp:Label ID="lblProductId" runat="server" Text="ProductId/VendorCode:"></asp:Label>
                 </td>
                 <td style="text-align: left;" class="auto-style1">
                     <asp:TextBox ID="txtProductId" runat="server" readonly="false"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="ProductId" runat="server" ErrorMessage="Enter ProductId" ControlToValidate="txtProductId"
                          ForeColor="Red" ValidationGroup="Add"></asp:RequiredFieldValidator>
                 </td>
             </tr>
             <tr>
                 <td class=align:"right" style="padding-right: 9px;" class="auto-style5">
                     <span style="color:red" >*</span>
                     <asp:Label ID="lblStockQuantity" runat="server" Text="Stock Quantity:"></asp:Label>
                 </td>
                  
                 <td style="text-align: left;" class="auto-style1">
                     <asp:TextBox ID="txtStockQuantity" runat="server"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="StockQuantity" runat="server" ErrorMessage="Enter Stock Quantity" ControlToValidate="txtStockQuantity" 
                         ForeColor="Red" ValidationGroup="Add"></asp:RequiredFieldValidator>
                     <br />
                    <asp:RangeValidator ID="rngnumber" runat="server" ErrorMessage="Quantity Should be a number" align="center"  Minimumvalue="0" MaximumValue="999" Type="Integer" 
                        EnableClientScript="true" ControlToValidate="txtStockQuantity" ForeColor="Red" ValidationGroup="Add"></asp:RangeValidator>
                </td>
               </tr>
            </table>
             
               <p align="left" style="padding-left: 450px;">
                     <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="style1" OnClick="btnAdd_Click" ValidationGroup="Add"/>
                  <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="style1" OnClick="btnUpdate_Click" ValidationGroup="Update"/>
            </p>
     
      <div align="center">
                 <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
          </div>
         <br />
         <div align="center">
         <asp:GridView ID="gvStockdetails" runat="server" Width="90%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
                AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvStockdetails_RowCommand" >
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                <Columns>
                    
                    <asp:BoundField DataField="StockId" ItemStyle-HorizontalAlign="Left" HeaderText="StockId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="ProductId" ItemStyle-HorizontalAlign="Left" HeaderText="ProductId">
                        <HeaderStyle HorizontalAlign="Left" />
                       </asp:BoundField>                 
                    <asp:BoundField DataField="VendorCode" ItemStyle-HorizontalAlign="Left" HeaderText="VendorCode">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="StockQuantity" ItemStyle-HorizontalAlign="Left" HeaderText="StockQuantity">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField> 
                    <asp:BoundField DataField="CreatedBy" ItemStyle-HorizontalAlign="Left" HeaderText="CreatedBy">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CreatedDate" ItemStyle-HorizontalAlign="Left" HeaderText="CreatedDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="EditedBy" ItemStyle-HorizontalAlign="Left" HeaderText="EditedBy">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="EditedDate" ItemStyle-HorizontalAlign="Left" HeaderText="EditedDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>                  
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" 
                                CommandArgument='<%#Eval("StockId") %>' PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>' CausesValidation="false" ></asp:LinkButton>
                            <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick="return confirm('Are you sure you want to Delete');" CommandName="DeleteRow" Text="Delete" 
                                CommandArgument='<%#Eval("StockId") %>' PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'> 
                                
                                </asp:LinkButton>
                        </ItemTemplate>
                         <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                </Columns>
            </asp:GridView>
             </div>
        <br />
         <p align="center">
              <asp:Label ID="lblRelatedProducts" font-size="Large" runat="server" Text="Related Products" ForeColor="#21568C"></asp:Label>
         </p>
         <div align="center">
          <asp:GridView ID="gvReleatedProducts" runat="server" Width="50%" CellPadding="2" GridLines="Both" RowStyle-BorderColor="White"
               Font-Names="verdana" Font-Size="12px" AutoGenerateColumns="False" AllowPaging="false" PageSize="5" OnRowCommand="gvReleatedProducts_RowCommand" >
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                <Columns>
                  <asp:BoundField DataField="ProductId" ItemStyle-HorizontalAlign="Left" HeaderText="ProductId">
                        <HeaderStyle HorizontalAlign="Left" />
                       </asp:BoundField>                 
                    <asp:BoundField DataField="RelatedProductId" ItemStyle-HorizontalAlign="Left" HeaderText="RelatedProductId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                     <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick="return confirm('Are you sure you want to Delete');" CommandName="DeleteRow" Text="Delete" 
                                CommandArgument='<%#Eval("StockRelativeId") %>' PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>'> 
                                
                                </asp:LinkButton>
                        </ItemTemplate>
                         <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
               </Columns>
            </asp:GridView>
             </div>
         <br />

          <table  width:"100%" cellpadding:"0px" style="color: #21568c;" cellspacing="0" border="0" align="center">
             <tr>

                 
                 <td class=align:"right" style="padding-right: 9px;" class="auto-style5">
                <asp:label id="lblRelatedProductId" runat="server" text="RelatedProductId :"></asp:label>
                 </td>

                  <td style="text-align: left;" class="auto-style4">
                  <asp:textbox id="txtRelatedProductId" runat="server" ></asp:textbox>
                       <asp:requiredfieldvalidator id="RelatedProductId" runat="server" errormessage="Enter Related ProductId" controltovalidate="txtRelatedProductId" forecolor="red" validationgroup="Add Product"></asp:requiredfieldvalidator>
                     </td>
               </tr>
              
             </table>
                  <p align="center" style="padding-right: 250px;">
           <asp:button id="btnAddRelatedProduct" runat="server" cssclass="style1" text="Add product"  validationgroup="Add product" onclick="btnAddRelatedProduct_Click"  />
                      </p>
                  

              
         <div align="center">
         <asp:label id="lblmsg1" runat="server" text="" forecolor="red"></asp:label>
             </div>
         <br />
           </div>
    </asp:Content>
