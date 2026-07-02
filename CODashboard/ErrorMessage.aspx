<%@ Page Title="ErrorMessage" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ErrorMessage.aspx.cs" Inherits="CODashboard.ErrorMessage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function windowBack() {
            history.back();
        }

        function DisplayTecError() {
            var divError = document.getElementById('divErrorMsg');

            if (divError.style.visibility == "hidden") {
                divError.style.visibility = "";
            } else {
                divError.style.visibility = "hidden";
            }
        }
    </script>

    <style type="text/css">
        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 20px;
            Width: 65px;
            margin: 0px 0px 3px 5px;
            font-size:12px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <center>
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <asp:Label ID="lblMessage" CssClass="para" runat="server"></asp:Label>
        <input type="button" value="Try again" class="style1" onclick=" javascript: windowBack(); " />
        <div align="center" id="divErrorMsg" style="visibility: hidden; padding-top:10px;" class="brd-all-gry">
            <table width="90%">
                <tr>
                    <td class="Seekersidemenu" colspan="2">
                        <table cellspacing="0" cellpadding="0" width="100%">
                            <tr>
                                <td><span class="Heading_Sidemenu">Technical Error Message Details</span></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top" class="strongTxt" width="10%" align="right">Message : </td>
                    <td id="tdMSG" runat="server"></td>
                </tr>
                <!--<tr>
                        <td class="strongTxt">Source</td>
                        <td>SOURCECOMESHERE</td>
                    </tr>
                    <tr>
                        <td class="strongTxt">Line</td>
                        <td>LINECOMESHERE</td>
                    </tr>-->
            </table>
        </div>
    </center>
</asp:Content>

