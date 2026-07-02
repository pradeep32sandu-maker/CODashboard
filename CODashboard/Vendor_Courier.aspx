<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Vendor_Courier.aspx.cs" Inherits="CODashboard.Vendor_Courier" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 115px;
            margin:15px 0px 15px 0px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div style="font-family: Verdana; padding-top: 30px; color: #21568c;">
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td width="25%"></td>
                <td width="25%"></td>
                <td width="25%"></td>
                <td width="25%"></td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Label ID="lblUpdateOrderStatus" Font-Size="20px" align="center" runat="server" ForeColor="#21568c"
                        Text="Update Order Status"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <table width="40%" border="1" style="border-color:#a3a3a3;">
                        <tr>
                            <td>

                                <div>
                                    <table width="100%" >
                                        <tr>
                                            <td width="25%"></td>
                                            <td width="25%"></td>
                                            <td width="25%"></td>
                                            <td width="25%"></td>
                                        </tr>
                                        <tr>
                                            <td colspan="4" align="center" style="color: #6c6c6c;"><span class="mandatory">*</span>This information has to be submitted after Delivery of the gift product</td>
                                        </tr>
                                        <tr>
                                            <td colspan="4" align="center" style="color: #f00;">Courier Details</td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4" align="center" style="padding-right: 55px;">Order No : 
                                                <asp:Label ID="lblOrderId" runat="server"></asp:Label>

                                            </td>
                                        </tr>

                                        <tr>
                                            <td colspan="4" align="center" style="padding-top: 10px;">Courier ID :
                                                <asp:TextBox ID="txtcourierid" runat="server" CssClass="txtfield"></asp:TextBox>
                                            </td>

                                        </tr>
                                        <tr>
                                            <td colspan="4" align="center" valign="top" style="padding: 5px 0px 0px 97px;">Comment :
                                                <asp:TextBox ID="txtcomment" runat="server" TextMode="MultiLine" CssClass="txtfield" Width="300px" Height="100px"></asp:TextBox>
                                            </td>

                                        </tr>

                                        <tr>
                                            <td colspan="4" align="center" style="padding-left:45px;">
                                                <asp:Button ID="btnSubmit" runat="server" class="style1" Text="Submit"  OnClick="btnSubmit_Click" />
                                                <asp:Button ID="btnClear" runat="server" Text="Clear"  class="style1" OnClick="btnClear_Click" /></td>
                                        </tr>

                                        <tr>
                                            <td colspan="4" align="center">
                                                <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <br />
                </td>
            </tr>

        </table>
    </div>

</asp:Content>
