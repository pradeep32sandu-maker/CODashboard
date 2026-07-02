<%@ Page Title="ManageCities" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageCities.aspx.cs" Inherits="CODashboard.ManageCities" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .style3 {
            height: 52px;
            width: 725px;
        }

        .style10 {
            width: 241px;
            padding-left: 10px;
        }

        .style11 {
            width: 213px;
            padding-bottom: 4px;
        }

        .style12 {
            width: 50%;
        }

        .style13 {
            width: 274px;
        }

        .style14 {
            width: 101px;
        }

        .style5 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 28px;
            Width: 80px;
            margin: 0px 0px 10px 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div align="center" style="padding-top: 30px; color: #21568c; width: 100%;">
        <table width="100%" align="center" class="style3">
            <p align="center">
                <asp:Label ID="lblManageCities" Font-Size="20px" align="center" ForeColor="#21568c"
                    runat="server" Text="Manage Cities"></asp:Label>
            </p>
            <tr>
                <td align="right" class="style11">
                    <asp:Label ID="lblState" Style="font-size: 15px;" runat="server">State :</asp:Label>
                </td>
                <td align="left" class="style10" colspan="2">
                    <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" Height="30px" Width="200px" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="reqState" InitialValue="Select State" ControlToValidate="ddlState"
                        runat="server" ValidationGroup="ADD" ForeColor="Red" ErrorMessage="Select State"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:Button ID="btnAdd" class="style5" runat="server" Text="ADD CITY" OnClick="btnAdd_Click" ValidationGroup="ADD" />
                </td>

            </tr>
        </table>
        <p width="676px" align="center">
            <asp:Label ID="lblMsg" ForeColor="Red" Font-Bold="true" Font-Size="Medium" Visible="false"
                runat="server"></asp:Label>
        </p>
        <p>
            <asp:GridView ID="gvDeliveryDetails" runat="server" Width="70%" CellPadding="4" GridLines="Both" AutoGenerateColumns="False" AllowPaging="false" 
                OnRowCommand="gvDeliveryDetails_RowCommand" OnPageIndexChanging="gvDeliveryDetails_PageIndexChanging" RowStyle-BorderColor="White" BorderStyle="Ridge" Font-Size="12px" Font-Names="verdana"
                OnSelectedIndexChanged="gvDeliveryDetails_SelectedIndexChanged">
                <AlternatingRowStyle ForeColor="#000000" BackColor="#9cb1ce" />
                <HeaderStyle BackColor="#012c5f" ForeColor="#ffffff" Height="45px" BorderWidth="3px" BorderColor="White" BorderStyle="Solid" />
                <RowStyle BackColor="#6f91b7" ForeColor="Black" Width="100%" Height="35px" Font-Size="12px" Font-Bold="false" HorizontalAlign="left" />
                <Columns>
                    <asp:BoundField DataField="CityName" HeaderText="City">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CityId" HeaderText="CityId">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                   <%-- <asp:BoundField DataField="DeliveryCode" HeaderText="DCode">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>--%>
                    <asp:BoundField DataField="AssociateName" HeaderText="Associate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="DTime">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDeliverytime" runat="server" CommandName="TimingOption" CommandArgument='<%#Eval("CityId") %>'
                                Text='<%#Bind("TimingOption") %>' CausesValidation="False">                          
                            </asp:LinkButton>
                            <headerstyle horizontalalign="left" />
                        </ItemTemplate>
                    </asp:TemplateField>
                   <%-- <asp:TemplateField HeaderText="DigitalPhoto">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkPhoto" runat="server" CommandName="PhotoOption" CommandArgument='<%#Eval("CityId") %>'
                                Text='<%#Bind("PhotoOption") %>' CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="left" />
                    </asp:TemplateField>--%>
                    <%--<asp:BoundField DataField="Rate" HeaderText="Rate">
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>--%>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ViewStatus" CommandArgument='<%#Eval("CityId") %>'
                                Text='<%#Bind("ActiveStatus") %>' CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" Text="Edit" CommandArgument='<%#Eval("CityId") %>'
                                CausesValidation="False"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" OnClientClick=" return confirm('Are you sure you want to Delete'); "
                                CommandName="DeleteRow" CommandArgument='<%#Eval("CityId") %>' CausesValidation="False">Delete</asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                </Columns>
                <PagerSettings PreviousPageImageUrl="~/Admin/ManageUSSubCategories.aspx.cs" />
                <PagerStyle BackColor="MidnightBlue" ForeColor="White" HorizontalAlign="Center" />
                <FooterStyle BackColor="#012c5f" ForeColor="#ffffff" />
            </asp:GridView>
        </p>
    </div>
    <div width="100%" align="center" id="divAdd" style="font-family: Verdana; font-size: 13px; margin-top:30px;" runat="server" visible="false">
        <table class="style12">
            <tr>
                <td align="right" class="style13">
                    <asp:Label ID="lblCity" runat="server" Text="City :"></asp:Label>
                </td>
                <td align="left" class="style14">
                    <asp:TextBox ID="txtCity" runat="server" Width="187px"></asp:TextBox>
                    <br />
                </td>
                <td align="left">
                    <asp:RequiredFieldValidator ID="reqCity" ForeColor="Red" ControlToValidate="txtCity"
                        Display="Dynamic" runat="server" ErrorMessage="Enter City Name" ValidationGroup="Update"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revCity" ForeColor="Red" Display="Dynamic" runat="server"
                        ValidationExpression="^([a-zA-Z]+(_[a-zA-Z]+)*)(\s([a-zA-Z]+(_[a-zA-Z]+)*))*$"
                        ErrorMessage="Enter City Name as Alphabets" ControlToValidate="txtCity" ValidationGroup="Update"></asp:RegularExpressionValidator>
                </td>
            </tr>
           <%-- <tr>
                <td align="right" class="style13">
                    <asp:label id="lbldelivery" runat="server" text="delivery code :"></asp:label>
                </td>
                <td align="left" class="style14">
                    <asp:dropdownlist id="ddldelivery" runat="server" height="30px" width="200px">
                    </asp:dropdownlist>
                </td>
                <td align="left">
                    <asp:requiredfieldvalidator id="reqdelivery" initialvalue="select delivery code"
                        controltovalidate="ddldelivery" runat="server" forecolor="red" errormessage="select delivery code"
                        validationgroup="update"></asp:requiredfieldvalidator>
                </td>
            </tr>--%>
           <%-- <tr>
                <td align="right" class="style13">
                    <asp:Label ID="lblRate" runat="server" Text="Rate :"></asp:Label>
                </td>
                <td align="left" class="style14">
                    <asp:TextBox ID="txtRate" runat="server" Width="187px"></asp:TextBox>
                    <br />
                </td>
                <td align="left">
                    <asp:RequiredFieldValidator ID="reqRate" ForeColor="Red" ControlToValidate="txtRate"
                        runat="server" ErrorMessage="Enter Specific Rate" ValidationGroup="Update" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ID="revRate" ControlToValidate="txtRate"
                        Display="Dynamic" ValidationExpression="^[0-9]{1}$" ForeColor="Red" ErrorMessage="Entered Correct Rate!"
                        ValidationGroup="Update" />
                </td>
            </tr>--%>
            <tr>
                <td align="right" class="style13">
                    <asp:Label ID="lblAssociate" runat="server" Text="Associate :"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlAssociate" runat="server" InitialValue="Select Associate"
                        DataTextField="AssociateName" DataValueField="AssociateId" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAssociate_SelectedIndexChanged" Height="30px" Width="200px"
                        ValidationGroup="Update">
                    </asp:DropDownList>
                </td>
                <td align="left">
                    <%--<asp:Label ID="lblcityid" runat="server" Text="" ></asp:Label>--%>
                    <asp:RequiredFieldValidator ID="reqddlAssociate" InitialValue="Select Associate"
                        runat="server" ControlToValidate="ddlAssociate" ErrorMessage="Select Associate"
                        ForeColor="Red" ValidationGroup="Update" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <div id="assother" runat="server" visible="false">
                <tr>
                    <td align="right">Other Associate Name :
                    </td>
                    <td>
                        <asp:TextBox ID="txtOtherAssociate" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right">CityId :
                    </td>
                    <td>
                        <asp:TextBox ID="txtCityid" runat="server" ReadOnly="true"></asp:TextBox>
                    </td>
                </tr>
            </div>
            <tr align="center">
                <td colspan="3">
                    <asp:Button ID="btnUpdate" Font-Bold="true" runat="server" Text="Update" ValidationGroup="Update" class="style5"
                        OnClick="btnUpdate_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

