<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="BakeryWallet.aspx.cs" Inherits="CODashboard.BakeryWallet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.12.2/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            //called when key is pressed in textbox
            $("#MainContent_txtmobile").keypress(function (e) {
                //if the letter is not digit then display error and don't type anything
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //display error message
                    $("#errmsg").html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });



            $("#MainContent_txtorderamount").keypress(function (e) {
                //if the letter is not digit then display error and don't type anything
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //display error message
                    $("#errmsg").html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });

        });



    </script>

    <script type="text/javascript">
        function ShowDiv() {
            debugger;
            $("#datafield").show();

        }

        function HideDiv() {
            $("#datafield").hide();

        }

        function ShowDivfornewcust() {


            $("#datafield").show();
            $("#MainContent_txtcustname").val("");
            $("#MainContent_txtemail").val("");
            $("#MainContent_txtmobile").val("");
            $("#MainContent_txtWalletAmount").val("");
            $("#MainContent_txtoldcustomeremail").val("");
            $("#MainContent_ddltype").val('0');
            $("#MainContent_ddlsubtype").val('0');

        }



    </script>




    <style type="text/css">
        .style5 {
            padding-left: 324px;
        }

        .style1 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 135px;
        }

        .style2 {
            background-color: #21568c;
            border: none;
            color: white;
            Height: 25px;
            Width: 80px;
        }

        #errmsg {
            color: red;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">





    <div align="center" style="height: auto; width: 795px; color: #21568c; margin: 0 auto; padding-top: 30px; border: 1px solid #70caed;">
        <p align="center">
            <asp:Label ID="lblmanageoccasioncontent" runat="server" Font-Size="20px" Text="Manage Bakery Wallet" ForeColor="#21568c"></asp:Label>
        </p>
        <div style="float: left; margin-top: 26px;">

                <div id="newcustomer">
            <asp:Button ID="btnnewcustomer" runat="server"  Text="New Customer" OnClick="btnnewcustomer_Click" style="cursor: pointer; background-color: crimson; cursor: pointer; width: 111px; height: 23px; color: white;" />

          <span style="position: absolute;right: 746px;top:216px">  <asp:Image ID="orimg" runat="server" ImageUrl="https://comaxcdn-countryoven.netdna-ssl.com/images/OR.jpg" ImageAlign="Middle" /></span>

                </div>

        </div>

        

        <div style="float: right; margin-bottom: 45px; margin-top: 23px;">

       
            Customer Email :&nbsp<asp:TextBox ID="txtoldcustomeremail" placeholder="Registered Email Id " runat="server"></asp:TextBox>



            <asp:Button ID="btnoldemail" runat="server" Height="23px" Width="59px" ValidationGroup="oldemailsearch" BackColor="Chocolate" ForeColor="White" Text="Search" OnClick="btnoldemail_Click"  />
            <br />
            <asp:RegularExpressionValidator ValidationGroup="oldemailsearch" ID="reqoldemailsearch" runat="server" ControlToValidate="txtoldcustomeremail"
                ErrorMessage="Enter Valid EmailAddress" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                Display="Dynamic"></asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ID="reqoldemailsearchempty" runat="server" ControlToValidate="txtoldcustomeremail"
                ErrorMessage="Enter Email" ValidationGroup="oldemailsearch" CssClass="failureNotification"
                Display="Dynamic"></asp:RequiredFieldValidator>
            <asp:Label ID="lbloldcustomer" runat="server"></asp:Label>
        </div>
    </div>
    <div id="datafield">

        <div style="margin-top:10px">


        <table width="100%" align="center" cellpadding="2px" cellspacing="2px" style="height: auto; width: 795px; box-shadow: -3px -1px 14px 20px #ccc; color: #21568c; margin: 0 auto; padding-top: 30px;">



            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblcustomername" runat="server" Text="Customer Name :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtcustname" runat="server" placeholder="Enter Customer Name"></asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator ID="reqcustname" runat="server" ControlToValidate="txtcustname"
                        ErrorMessage="Enter Customer Name" ValidationGroup="Enterwalletamount" CssClass="failureNotification"
                        Display="Dynamic"></asp:RequiredFieldValidator>


                </td>
            </tr>





            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblEmail" runat="server" Text="Email Id :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtemail" runat="server" placeholder="Enter Email ID"></asp:TextBox>
                    <br />

                    <asp:RequiredFieldValidator ID="reqEmailId" runat="server" ControlToValidate="txtemail"
                        ErrorMessage="Enter Email" ValidationGroup="Enterwalletamount" CssClass="failureNotification"
                        Display="Dynamic"></asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator ValidationGroup="Enterwalletamount" ID="regEnterEmail" runat="server" ControlToValidate="txtemail"
                        ErrorMessage="Enter Valid EmailAddress" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblMobile" runat="server" Text="Mobile No :"></asp:Label>
                </td>
                <td style="text-align: left">
                    <asp:TextBox ID="txtmobile" runat="server" placeholder="Enter Mobile No"></asp:TextBox>
                    <br />

                    <asp:RequiredFieldValidator ID="reqmobile" runat="server" ControlToValidate="txtmobile"
                        ErrorMessage="Enter Mobile NO" ValidationGroup="Enterwalletamount" CssClass="failureNotification"
                        Display="Dynamic"></asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator ID="regMobileNumber" runat="server" ControlToValidate="txtmobile"
                        ErrorMessage="Enter  valid Mobile number" ForeColor="Red" ValidationExpression="^[0-9]{10,11}$"
                        Display="Dynamic" ValidationGroup="Enterwalletamount"></asp:RegularExpressionValidator>



                </td>
            </tr>

            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lbltype" runat="server" Text="Type :"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddltype" runat="server" Height="30px" AutoPostBack="true" OnSelectedIndexChanged="ddltype_SelectedIndexChanged">
                        <asp:ListItem Value="0">--SELECT--</asp:ListItem>
                        <asp:ListItem Value="1">Reviews</asp:ListItem>
                        <asp:ListItem Value="2">Check ins</asp:ListItem>
                        <asp:ListItem Value="3">Selfie and Tag</asp:ListItem>
                        <asp:ListItem Value="4">Loyalty</asp:ListItem>
                    </asp:DropDownList>
                    <br />

                    <asp:RequiredFieldValidator ID="reqtype" ControlToValidate="ddltype" Display="Dynamic" InitialValue="0" ValidationGroup="Enterwalletamount" runat="server" ErrorMessage="Please select Type" CssClass="failureNotification"></asp:RequiredFieldValidator>
                </td>
            </tr>

            <tr>
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblSubtype" runat="server" Text="Sub Type :"></asp:Label>
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlsubtype" runat="server" Height="30px" AutoPostBack="true" OnSelectedIndexChanged="ddlsubtype_SelectedIndexChanged">
                        <asp:ListItem Value="0">--SELECT--</asp:ListItem>
                    </asp:DropDownList>
                    <br />

                    <asp:RequiredFieldValidator ID="reqsubtype" ControlToValidate="ddlsubtype" Display="Dynamic" ValidationGroup="Enterwalletamount" InitialValue="0" runat="server" ErrorMessage="Please select Sub Type" CssClass="failureNotification"></asp:RequiredFieldValidator>

                </td>

            </tr>


            <tr id="trorderamount" runat="server" visible="false">
                <td align="right">
                    <span style="color: Red">*</span>
                    <asp:Label ID="lblorderamount" runat="server" Text="OrderAmount :"></asp:Label>
                </td>
                <td align="left">
                    <asp:TextBox ID="txtorderamount" runat="server" OnTextChanged="txtorderamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <br />

                    <asp:RequiredFieldValidator ID="reqorderamount" ControlToValidate="txtorderamount" Display="Dynamic" ValidationGroup="Enterwalletamount" runat="server" ErrorMessage="Please Enter Order Amount" CssClass="failureNotification"></asp:RequiredFieldValidator>

                    <asp:RangeValidator ID="Range1"
                        ControlToValidate="txtorderamount"
                        MinimumValue="300"
                        MaximumValue="2147483647"
                        Type="Integer"
                        Text="Mininum order amount is 300"
                        runat="server" Display="Dynamic" ValidationGroup="Enterwalletamount" CssClass="failureNotification" />
                </td>

            </tr>
            <tr>
                <td align="right" style="padding-right: 9px;">
                    <span style="color: red">*</span>
                    <asp:Label ID="lblAmount" runat="server" Text="Wallet Amount:"></asp:Label>

                </td>
                <td style="text-align: left">

                    <asp:TextBox ID="txtWalletAmount" runat="server" ReadOnly="true" placeholder="Wallet Amount" Style="text-align: left" Width="175px" ValidationGroup="Enterwalletamount"></asp:TextBox>

                    <br />

                    <asp:RequiredFieldValidator ID="reqWalletAmount" runat="server" ErrorMessage="Enter Wallet Amount" ControlToValidate="txtWalletAmount" CssClass="failureNotification" ValidationGroup="Enterwalletamount" Display="Dynamic"></asp:RequiredFieldValidator>

                </td>
            </tr>
            <tr>
                <td class="style5" colspan="2">
                    <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Enterwalletamount" class="style1" Text="Submit" OnClick="btnSubmit_Click" />

                    <br />
                    <asp:Label ID="lblsuccess" ForeColor="Red" runat="server" Text="Wallet Amount Added successfully" Visible="false"></asp:Label>
                </td>
                
            </tr>
        </table>


        <p align="center" style="margin-bottom: 25px;">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Visible="false" Text=""></asp:Label>
        </p>

</div>

    </div>

   
    
</asp:Content>
