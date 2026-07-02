<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SignUpOrderedVsUnorderedCust.aspx.cs" Inherits="CODashboard.SignUpOrderedVsUnorderedCust" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .Grid, .Grid th, .Grid td {
            border: 1px solid #9CB1CE; 
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div style="width: 98%; margin: 0 auto; padding-top: 30px; color: #21568c;">
        <p align="center">
            <asp:Label ID="lblSignupDetails" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Customer SignUp Details"></asp:Label>
        </p>

        <div style="width: 49%; margin: 0 auto; padding-top: 20px; color: #21568c;">

            <table class="auto-style1">
                <tr>
                     <td>
                       <asp:Label ID="lblfromdate" runat="server" Text="Start Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtStartDate" runat="server" Width="150px" Height="15px"></asp:TextBox>

                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate" CssClass="cal_Theme1"
                            TargetControlID="txtStartDate">
                        </cc1:CalendarExtender>
                        <br />
                    </td>
                    <td>  
                       
                        <asp:Label ID="lbToDate" runat="server" Text="End Date :" Font-Size="14px" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtEndDate" runat="server" Width="150px" Height="15px"></asp:TextBox>
                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/images/Calender.jpg" Height="25px" Width="28px" Style="margin: 1px 0px 11px 2px;"
                            AlternateText="Click here to display Calender" />

                        <cc1:CalendarExtender ID="calenderEnddate" runat="server" Format="MM/dd/yyyy" TargetControlID="txtEndDate" CssClass="cal_Theme1"
                            PopupButtonID="imgEndDate">
                        </cc1:CalendarExtender>

                        <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="~/images/search_icon.png" Width="25" Height="25" Style="padding: 0px 0px 10px 10px; border-radius: 3px;"
                            CssClass="search-icon" ViewStateMode="Inherit" CausesValidation="true" OnClick="ImageButton1_Click"  />

                        <br />
                    </td>
             </tr> 
                  <%-- <tr>
                    <td colspan="3">
                        <p style="text-align: center;">
                            <asp:Button ID="btnExcel" Text="Export to Excel" runat="server" Height="33px" OnClick="btnExcel_Click" /></p>
                    </td>
                </tr>--%>
                   
               
            </table>
            <p align="center">
            <asp:Label ID="lblMsg" runat="server" Text="" ForeColor="Green"></asp:Label> 
                </p>
            <p align ="center">
             <asp:Label ID="Label3" runat="server" Text="Total orders:"></asp:Label>
             <asp:Label ID="lblTotalOrders" runat="server" ForeColor="Red"></asp:Label>
            </p>
            <br />
        </div>

        <div id="orders" style="clear: both; width: 75%; text-align: center; padding: 10px 0px 0px 35px; margin: 0 auto;">
            <asp:GridView ID="GVSignupDetails" runat="server" Width="773px" AllowSorting="false" AutoGenerateColumns="False" GridLines="Both" RowStyle-BorderColor="#9CB1CE"
                BorderWidth="0px" CellPadding="4" BorderStyle="Ridge" CellSpacing="0" Font-Size="14px"
                Font-Names="verdana">
                <RowStyle BackColor="#eaeff7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#FFFFFF" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderColor="#9CB1CE" />
                <FooterStyle BackColor="#012c5f" Font-Bold="True" ForeColor="#ffffff" />
                <Columns>
                    <asp:BoundField HeaderText="CustomerId" DataField="CustomerId" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" />
                    <asp:BoundField HeaderText="Registered On" DataField="RegisteredDate" HeaderStyle-HorizontalAlign="Left"
                        HeaderStyle-Font-Size="Smaller" />
                    
                <asp:TemplateField HeaderText="CustomerName">
                    <ItemTemplate>
                        <asp:Label ID="lblSender" runat="server" Text='<%#Eval("CustomerName") %>'></asp:Label>
                        <br />
                        <asp:Label ID="lblStar" runat="server" ForeColor="Red" Text="*" Visible="false"></asp:Label>
                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%#Eval("CustomerId") %>' />
                    </ItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                    <asp:BoundField HeaderText="Customer Email" DataField="CustomerEmail" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                     <asp:BoundField HeaderText="Phone Number" DataField="CustomerPhone" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />
                   <%-- <asp:BoundField HeaderText="No Of Orders" DataField="Orderid" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />--%>
                    <asp:TemplateField HeaderText="RecipientName">
                    <ItemTemplate>
                        <asp:Label ID="lblRecipient" runat="server" Text='<%#Eval("RecipientName") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="100px"/>
                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                </asp:TemplateField>
                    <asp:BoundField HeaderText="Status" DataField="OrderStatus" HeaderStyle-Font-Size="Smaller"
                        HeaderStyle-HorizontalAlign="Left" />

               </Columns>
                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Right" />
            </asp:GridView>
        </div>
    </div>
    <br />
     <div id="totals" runat="server" style="clear: both; border: 1px;">
                <br />
                <div style="float: left; width: 462px; height: 15px;padding-left:330px">
                    <asp:Label ID="lbltotal" runat="server" Text="Total" ForeColor="Red" Font-Bold="true"
                        Visible="false" Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: center; height: 21px; width: 97px;margin-left:-220px">
                    <asp:Label ID="lblorders" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="14px"></asp:Label>
                </div>
                <div style="float: left; text-align: center; margin-left: 91px; height: 21px; width: 103px;margin-left:-40px">
                    <asp:Label ID="ttlamnt" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="14px"></asp:Label>
                </div>
              
                &nbsp;
            </div>
</asp:Content>
