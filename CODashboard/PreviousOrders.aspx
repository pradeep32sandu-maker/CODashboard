<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="PreviousOrders.aspx.cs" Inherits="CODashboard.PreviousOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script>

        function DivClicked(obj) {
            var x = obj.id;
            document.getElementById("<%= divid.ClientID %>").value = x;

            MainContent_btnHidden.click();
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div style="width: 1000px; margin: 0 auto; padding-top: 30px;">
         <p align="center">
            <asp:Label ID="lblNextdayOrders" Font-Size="20px" runat="server" ForeColor="#21568c" Style="font-family: Arial; font-weight: bold;"
                Text="Previous Delivery Orders"></asp:Label>
        </p>

        <div>
                <div id="div2" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                    <h2><span style="color: #1e1e1e;">
                        <asp:Label ID="lbl2nddaycount" runat="server">
                
                        </asp:Label></span></h2>

                  <p style="color:#fff; text-align:center; font-size:17px">
                        <asp:Label ID="lbl2nd" runat="server">
                        </asp:Label></p>

                </div>
            <div id="div3" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl3rddaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl3rd" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div4" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl4thdaycount" runat="server">
                
                    </asp:Label></span></h2>

               <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl4th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div5" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl5thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl5th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div6" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl6thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl6th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div7" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl7thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl7th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div8" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl8thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl8th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div9" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl9thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl9th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div10" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl10thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl10th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div11" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl11thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl11th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div12" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl12thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl12th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div13" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl13thdaycount" runat="server">
                
                    </asp:Label></span></h2>

               <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl13th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div14" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl14thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl14th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div15" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl15thdaycount" runat="server">
                
                    </asp:Label></span></h2>

               <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl15th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div16" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl16thdaycount" runat="server">
                
                    </asp:Label></span></h2>

                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl16th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div17" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl17thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl17th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div18" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl18thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl18th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div19" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl19thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl19th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div20" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl20thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl20th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div21" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl21thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl21th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div22" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl22thdaycount" runat="server">
                    </asp:Label></span></h2>
               <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl22th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div23" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl23thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl23th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div24" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl24thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl24th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div25" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl25thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl25th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div26" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl26thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl26th" runat="server">
                    </asp:Label></p>

            </div>

            <div id="div27" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl27thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl27th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div28" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 88px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl28thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl28th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div29" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 100px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl29thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl29th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div30" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 100px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 10px 10px 0px; float: left">
                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl30thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl30th" runat="server">
                    </asp:Label></p>

            </div>
            <div id="div31" runat="server" onclick="javascript:DivClicked(this); return true;" style="cursor:pointer; width: 98px; height: 100px; background-color: rgba(226, 58, 29, 0.67); margin: 0px 20px 10px 0px; float: left">
                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lbl31thdaycount" runat="server">
                    </asp:Label></span></h2>
                <p style="color:#fff; text-align:center; font-size:17px">
                    <asp:Label ID="lbl31th" runat="server">
                    </asp:Label></p>

            </div>
             <div style="width: 303px; height: 100px; background-color: #FF0000; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px; font-family:Verdana;">
                    <asp:Label ID="lblTotalOrder" runat="server">
                    </asp:Label></span></h2>
               <asp:Label ID="Label1" runat="server">
               <p style="color:#fff; text-align:center; font-size:18px">Last 30 Days Delivery Orders</p>
            </asp:Label>

            </div>
            <asp:Button runat="server" ID="btnHidden" Style="display: none" OnClick="btnHidden_OnClick" />
            <asp:HiddenField ID="divid" runat="server" />
        </div>


        <div id="divavg" runat="server" visible="false" style="width: 303px; height: 100px; background-color: rgba(15, 105, 11, 0.96); margin: 0px 20px 22px 0px; float: left">

            <h2><span style="color: #1e1e1e; font-size: 40px; font-family:Verdana;">
                <asp:Label ID="lblAvgCount" runat="server"></asp:Label>
            </span></h2>

            <asp:Label ID="txtAvgCount" runat="server" Visible="false">
                <p style="color:#fff; text-align:center; font-size:18px">Avg last 30 Days Orders </p>
            </asp:Label>

            <asp:Label ID="txttotalCount" runat="server" Visible="false">
                <p style="color:#fff; text-align:center; font-size:18px">Total Orders last 30 Days</p>
            </asp:Label>

        </div>
           <asp:HyperLink ID="idunorder" runat="server">
            <div style="width: 303px; height: 100px; background-color: rgba(15, 105, 11, 0.96); margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Image ID="rupeesymbol" runat="server" Style="margin-bottom: 5px;" ImageUrl="~/images/Rupee-Symbol.png" Height="25" Width="20" />
                    <asp:Label ID="lblRevenue" runat="server"></asp:Label>
                </span></h2>

                <asp:Label ID="txtRevenue" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="Label2" runat="server">
               <p style="color:#fff; text-align:center; font-size:18px">Last 30 Days Revenue</p>
            </asp:Label>
                

                <asp:Label ID="txtUnordered" runat="server" Visible="false">
                <h3><span style="color:#004A80;font-family:Arial;">Dropped Customers</span></h3>
                </asp:Label>

            </div>
        </asp:HyperLink>
    </div>
</asp:Content>
