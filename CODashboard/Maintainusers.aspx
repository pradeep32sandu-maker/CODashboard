<%@ Page Title="Maintainusers" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Maintainusers.aspx.cs" Inherits="CODashboard.Maintainusers" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div align="center" style="padding-top: 10px; width: 100%; color: #21568c;">
        <div>
            <div class="accountInfo">
                <fieldset class="login">
                    <legend style="color: #21568c; text-align: center; margin-bottom: 0px;"><b>USER DETAILS</b></legend>
                    <p style="margin-top: 15px;">
                        User Roles :
                        <asp:DropDownList ID="ddlRole" runat="server" Height="25px">
                        </asp:DropDownList>
                        <%--<asp:RequiredFieldValidator ID="reqRole" runat="server" ControlToValidate="ddlRole"
                            InitialValue="0" CssClass="failureNotification" ErrorMessage="Role is required."
                            ToolTip="Role is required." ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>--%>
                    </p>
                    <p class="submitButton">
                    <asp:Button ID="btnSearch" runat="server" CommandName="Login" Text="Search" ValidationGroup="LoginUserValidationGroup" CssClass="btn-primary"
                        Style="margin-right: 240px;" OnClick="btnSearch_Click1" />
                </p>
                </fieldset>
                
            </div>
        </div>
        <br />
        <br />
        <div id="DivMessage" runat="server" visible="false" style="color: #FF0000; text-align: center; margin-top: 30px;">
        </div>
        <div id="divStatus" visible="false" runat="server" style="text-align:center;">
            <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" style="height:30px;">
                <asp:ListItem Selected="True" Text="--Status--" Value=""></asp:ListItem>
                <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                <asp:ListItem Text="In-Active" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div id="divResults" runat="server" visible="false" style="margin-top: 30px;">
            <asp:GridView ID="gdUsers" runat="server" Width="60%" CellPadding="4" RowStyle-BorderColor="White"
                BorderWidth="0px" GridLines="Both" AutoGenerateColumns="False" AllowPaging="false" PageSize="10" Font-Size="12px"
                Font-Names="verdana" OnPageIndexChanging="gdUsers_PageIndexChanging" OnRowCommand="gdUsers_RowCommand">
                <FooterStyle BackColor="MidnightBlue" ForeColor="white" />
                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <Columns>
                    <asp:BoundField DataField="UserName" HeaderText="User Name">
                        <ItemStyle CssClass="para" HorizontalAlign="Center" />
                        <HeaderStyle CssClass="gdhead" />
                    </asp:BoundField>
                    <asp:BoundField DataField="userType" HeaderText="Role">
                        <ItemStyle CssClass="para" HorizontalAlign="Center" />
                        <HeaderStyle CssClass="gdhead" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Password" HeaderText="Password">
                        <ItemStyle CssClass="para" HorizontalAlign="Center" />
                        <HeaderStyle CssClass="gdhead" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Email" HeaderText="Email Id">
                        <ItemStyle CssClass="para" HorizontalAlign="Center" />
                        <HeaderStyle CssClass="gdhead" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="Status" CommandArgument='<%#Eval("UserName") %>'
                                Text='<%#Bind("ActiveStatus") %>'></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Edit">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%#Eval("UserName") %>'
                                Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%#Eval("UserName") %>'
                                Text="Delete" OnClientClick=" return confirm('Are you sure you want delete'); "></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerStyle ForeColor="Navy" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="" Font-Bold="True" ForeColor="Navy" />
                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>
