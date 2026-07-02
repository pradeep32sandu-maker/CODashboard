<%@ Page Title="Customerordersearch" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Customerordersearch.aspx.cs" Inherits="CODashboard.Customerordersearch" %>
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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div align="center" style="width: 100%; color: #21568c; padding-top: 20px;">
        <p align="center">
            <asp:Label ID="Label1" Font-Size="20px" align="center" runat="server" ForeColor="#21568c" Text="Search Customer Details"></asp:Label>
        </p>
        <p align="center" style="padding-top: 5px;">
            <span style="color: Red;">*</span>
            <asp:Label ID="lblCustemailid" runat="server" Text="Customer Email ID :"></asp:Label>
            <asp:TextBox ID="txtCustomermailid" runat="server"></asp:TextBox>
            <br />
            <asp:RequiredFieldValidator ID="reqCustomeremailid" ControlToValidate="txtCustomermailid" runat="server" CssClass="failureNotification" Display="Dynamic" ErrorMessage="Enter Email ID"></asp:RequiredFieldValidator>

            <asp:RegularExpressionValidator ID="RegularExEmailId" runat="server" CssClass="failureNotification" ControlToValidate="txtCustomermailid"
                ErrorMessage="Enter Valid EmailId" Display="Dynamic"
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
        </p>
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="style1" OnClick="btnSubmit_Click" />
        <p align="center" style="padding-top: 30px;">
            <asp:GridView ID="gvCustomerdetails" runat="server" Width="50%" CellPadding="4" GridLines="None" Font-Size="12px" Font-Names="verdana"
                AutoGenerateColumns="False" AllowPaging="false" PageSize="10">
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                <Columns>
                    <asp:BoundField DataField="CustomerName" ItemStyle-HorizontalAlign="Left" HeaderText="CustomerName">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <%--<asp:BoundField DataField="Password" ItemStyle-HorizontalAlign="Left" HeaderText="Password">
                    <HeaderStyle HorizontalAlign="Left" />
                </asp:BoundField>--%>
                    <asp:BoundField DataField="RegisteredDate" ItemStyle-HorizontalAlign="Left" HeaderText="RegisteredDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CityName" ItemStyle-HorizontalAlign="Left" HeaderText="City">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CountryName" ItemStyle-HorizontalAlign="Left" HeaderText="Country">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="PhoneNo" ItemStyle-HorizontalAlign="Left" HeaderText="Mobile">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </p>
        <div align="center">
            <asp:Label ID="lblMsg1" Visible="false" runat="server" Text="No.of Orders Found : " Font-Bold="true"></asp:Label>
            <asp:Label ID="lblMsg" runat="server" ForeColor="red"></asp:Label>
        </div>
        <br />
        <p align="center">
            <asp:GridView ID="gvOrderdetails" runat="server" Width="75%" CellPadding="4" GridLines="None" Font-Size="12px" Font-Names="verdana"
                AutoGenerateColumns="False">
                <RowStyle BackColor="#8FAFD2" ForeColor="Black" Height="40px" Font-Size="12px" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#B4C8E4" />
                <Columns>
                    <asp:BoundField DataField="OrderID" ItemStyle-HorizontalAlign="Left" HeaderText="OrderID">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OrderDate" ItemStyle-HorizontalAlign="Left" HeaderText="OrderDate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="RecipientCityName" ItemStyle-HorizontalAlign="Left" HeaderText="DeliveryCity">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OrderStatus" ItemStyle-HorizontalAlign="Left" HeaderText="OrderStatus">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>

                </Columns>
            </asp:GridView>
        </p>
    </div>

</asp:Content>
