<%@ Page Title="Cust_ForwardMessage" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Cust_ForwardMessage.aspx.cs" Inherits="CODashboard.Cust_ForwardMessage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 29px;
            Width: 95px;
            margin-bottom: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="header-div">

        <div align="center" style="width: 100%; margin: 0 auto; color: #21568c; padding-top: 20px;">
             <p id="lblemail"  style="font-family: Verdana; text-align:center; color: red;">
            Kukatpally : kukatpally@countryoven.com &nbsp;&nbsp;(Note: No need to forward kukatpally Production) 
            <br />
            Madhapur : madhapur@countryoven.com &nbsp;&nbsp;(Note: No need to forward madhapur production) 
        </p>
            <table width="60%" cellpadding="0" cellspacing="0">

                <tr>
                    <td  align="center" colspan="4">
                        <asp:Label ID="lblForwardMessage" Font-Size="20px" runat="server" ForeColor="#21568c"
                            Text="Forward Message"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div style="padding-top:15px;">
                            <asp:GridView ID="Gvforward" runat="server" Width="100%" Font-Size="12px" Font-Names="verdana"
                                AutoGenerateColumns="False" CellPadding="4"
                                GridLines="None">
                                <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                                <Columns>
                                    <asp:BoundField DataField="OrderId" HeaderText="OrderNo" />
                                    <asp:BoundField DataField="TransactionId" HeaderText="Tran No:" />
                                    <asp:BoundField DataField="RecipientCityName" HeaderText="Delivery City" />
                                    <asp:TemplateField HeaderText="Email">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtEmail" runat="server" Height="23px" Width="187px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="reqTxtEmail" runat="server" ForeColor="Red" ControlToValidate="txtEmail" ErrorMessage="Enter EmailID"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="regexvalidation" runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter valid Email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None" ValidationGroup="Send"></asp:RegularExpressionValidator>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Message to Associate">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMessage" runat="server" Height="53px" TextMode="MultiLine"
                                                Width="208px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <br />
                        <asp:Label ID="lblmessage" runat="server" ForeColor="Green" Visible="false" Text="Details forwareded to Associate successfully"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="center">
                        <asp:Button ID="btnForward" runat="server" class="style1"
                            Text="Send Details" OnClick="btnForward_Click" />

                    </td>

                </tr>
            </table>
        </div>

    </div>
</asp:Content>

