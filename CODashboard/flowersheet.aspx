<%@ Page Title="flowersheet" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="flowersheet.aspx.cs" Inherits="CODashboard.flowersheet" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <script lang="javascript" type="text/javascript">
        function validation() {
            //debugger;
            var str = "";
            if (Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txtStartDate").value) > Date.parse(document.getElementById("ctl00_ContentPlaceHolder1_txttodate").value)) {
                str = str + ", End Date Must Be Greater Start From Date";
            }
            if (str != "") {
                alert("" + str.substring(1) + ".");
                return false;
            }
        }
    </script>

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
    <div style="width: 100%; margin: 0 auto; color: #21568c; padding-top: 10px;">
        <div class="accountInfo">
            <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
            <fieldset class="login">
                <legend style="color: #21568c; text-align:center; margin-bottom:0px;"><b>FLOWERS SHEET</b></legend>
                <p align="center" style="margin-top: 15px;">
                    <asp:Label ID="lblfromdate" runat="server" Text="Select Date :"></asp:Label>
                    <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox>

                    <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Width="25px" Height="25px" Style="margin: 0px 0px 11px 2px;" />
                    <cc1:CalendarExtender
                        ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                        TargetControlID="txtStartDate">
                    </cc1:CalendarExtender>
                    <asp:RequiredFieldValidator ID="req" runat="server" ControlToValidate="txtStartDate"
                        Font-Size="Small" ForeColor="Red" ErrorMessage="Start Date Required" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="regexpName" runat="server" ErrorMessage="This Format does not validate."
                        ForeColor="Red" Font-Size="Small" ControlToValidate="txtStartDate" Display="Dynamic"
                        ValidationExpression="^(0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d$" />
                </p>
                <p align="center">
                    <asp:Button ID="btnSend" class="style1" runat="server" Text="Search" OnClick="btnSend_Click" />
                </p>
            </fieldset>
        </div>
    </div>
</asp:Content>

