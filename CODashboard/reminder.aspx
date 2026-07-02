<%@ Page Title="reminder" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="reminder.aspx.cs" Inherits="CODashboard.reminder" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <div align="center" style="padding-top: 10px; color: #21568c; width: 100%;">
        <div class="accountInfo">
            <fieldset class="login">
                <legend style="color: #21568c; text-align: center; margin-bottom:0px;"><b>SEND REMINDERS</b></legend>
                <table style="margin-top: 15px;">
                    <tr>
                        <td align="center" colspan="2">
                            <asp:Label ID="lblfromdate" runat="server" Text="Select Date :"></asp:Label>
                            <asp:TextBox ID="txtSelectedDate" runat="server" Text="">
                            </asp:TextBox>
                            <asp:ImageButton ID="imgbtnCalender" runat="server" ImageUrl="~/images/Calender.jpg" Style="margin: 0px 0px 11px 2px;"
                                Height="25px" Width="28px" />

                        </td>

                        <td>
                            <cc1:CalendarExtender ID="ccCalendar1" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgbtnCalender" CssClass="cal_Theme1"
                                TargetControlID="txtSelectedDate">
                            </cc1:CalendarExtender>
                        </td>
                    </tr>
                    <tr align="center">
                        <td>Apply Promocode :
                        <asp:CheckBox ID="chkPromoCode" runat="server" />
                        </td>
                    </tr>
                </table>
            </fieldset>
            <asp:ImageButton ID="imgbtnSendReminder" runat="server" ImageUrl="~/images/send-btn.gif" Width="80" Height="30"
                OnClick="imgbtnSendReminder_Click" ValidationGroup="reminders" />
        </div>
    </div>
    <div align="center" style="color: #012D77;">
        <p id="p1" runat="server" visible="false">
            TOTAL MAILS SENT :<asp:Label ID="lblCount" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p id="p2" runat="server" visible="false">
            ORDER DATE:<asp:Label ID="lblOrderDate" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    </div>
</asp:Content>
<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="head">

    <link rel="stylesheet" type="text/css" href="stylesheets/AjaxCalender.css" />

    <style type="text/css">
        #line-chart {
            height: 300px;
            width: 800px;
            margin: 0px auto;
            margin-top: 1em;
        }

        .brand {
            font-family: georgia, serif;
        }

            .brand .first {
                color: #ccc;
                font-style: italic;
            }

            .brand .second {
                color: #fff;
                font-weight: bold;
            }

        input[type="checkbox"] {
            margin: -12px -55px -11px -90px;
            *margin-top: 0;
            /*IE7*/
            margin-top: 1px \9;
            /*IE8-9*/
            line-height: normal;
            cursor: pointer;
        }
    </style>

</asp:Content>
