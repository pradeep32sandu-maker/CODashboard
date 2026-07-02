<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageTransactions.aspx.cs" Inherits="CODashboard.ManageTransactionId" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px; 
            margin: 0px 0px 4px 10px;
        }
         .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 100px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   
    <div align="center" style="width: 100%; color: #21568c; padding-top: 20px;">
        <p align="center">
            <asp:Label ID="Label1" Font-Size="20px" align="center" runat="server" ForeColor="#21568c" Text="Search Order Details"></asp:Label>
            </p>
             <p align="center" style="padding-top: 5px;">
                  <span style="color: Red;">*</span>
            <asp:Label ID="lblOrderNo" runat="server" Text="Order Number/EmailId :"></asp:Label>
            <asp:TextBox ID="txtOrderNumber" runat="server"></asp:TextBox>
             <br />
                 <div align="center">
            <asp:Label ID="lblMsg1" Visible="false" runat="server" Text="please Enter Order No or EmailId" Font-Bold="true" ForeColor="red"></asp:Label>
            
        </div> 
            
        </p>
         
     <p align="center">   
     <asp:Button ID="btnsearch" runat="server" Text="Search" Class="style1" OnClick="btnsearch_Click"/>
         </p>
 

            <asp:GridView ID="gvOrderdetails" runat="server" Width="90%" CellPadding="4" GridLines="Both" RowStyle-BorderColor="White" Font-Names="verdana" Font-Size="12px"
                AutoGenerateColumns="False" AllowPaging="false" PageSize="10" OnRowCommand="gvOrderdetails_RowCommand">
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                <Columns>
                    <asp:BoundField DataField="SNo" ItemStyle-HorizontalAlign="Left" HeaderText="SNo">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="orderId" ItemStyle-HorizontalAlign="Left" HeaderText="orderId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CustomerEmail" ItemStyle-HorizontalAlign="Left" HeaderText="CustomerEmail">
                        <HeaderStyle HorizontalAlign="Left" />
                       </asp:BoundField>
                        <asp:BoundField DataField="DeliveryDate" ItemStyle-HorizontalAlign="Left" HeaderText="DeliveryDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>                  
                    <asp:BoundField DataField="orderDate" ItemStyle-HorizontalAlign="Left" HeaderText="orderDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Gateway" ItemStyle-HorizontalAlign="Left" HeaderText="Gateway">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TotalAmount" ItemStyle-HorizontalAlign="Left" HeaderText="TotalAmount">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TransactionId" ItemStyle-HorizontalAlign="Left" HeaderText="TransactionId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" 
                                CommandArgument='<%#Eval("SNo") %>' PostBackUrl='<%# string.Format("#Scroll", Container.DataItemIndex + 1) %>' CausesValidation="false" ></asp:LinkButton>
                         </ItemTemplate>
                         <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                </Columns>
            </asp:GridView>
         <br />

      
    
        <table  width="50%" align="center" cellpadding="2px" cellspacing="2px">
             <tr>  
                <td align="center">
                  <%-- <span style="color: red;">*</span>--%>
              <asp:label id="lblTransactionId" runat="server" text="Transaction Id :"></asp:label>
                <asp:textbox id="txtTransactionId" runat="server"></asp:textbox>
                    <p style="width: 674px; height: 25px" align="center">
                     <asp:Label ID="lblMsg" Visible="False" runat="server" Text="" Font-Bold="True" ForeColor="Red" ></asp:Label>
                        </p>
                  
                </td>
              
             </tr>

        </table>
        <%--<p align="center" style="padding-top: 5px;">
           <asp:Label ID="lblTransactionId" runat="server" Text="Transaction ID :"></asp:Label>
          <asp:TextBox ID="txtTransactionId" runat="server"></asp:TextBox>
            <br />   
           <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtTransactionId" runat="server" 
                CssClass="failureNotification" Display="Dynamic" ErrorMessage=""></asp:RequiredFieldValidator>
          


            </p>--%>
            <p align="center" style="padding-top: 5px;">   
                <asp:Button ID="btnUpdate" runat="server" Text="Update" Class="style1" OnClick="btnUpdate_Click1" />
          </p>
          </div>
            
</asp:Content>
