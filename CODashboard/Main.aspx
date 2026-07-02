<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Main.aspx.cs" Inherits="CODashboard.Main" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <meta http-equiv="refresh" content="900" />
     <style type="text/css">
         #TimingDlvTbl
         { 
         display:none;
          }

         #CurrentDlvtbl
         {
          display:none;
         }

    #TDlv:hover + div
        {
	        display:block;
            position:absolute;
            right:355px;
            bottom:83px;
            background-color:white;
        }

    #CDlv:hover + div
    {
        display:block;
            position:absolute;
            Left:25px;
            bottom:400px;
            background-color:white;
    }
     </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <div style="width: 1000px; margin: 0 auto; padding-top: 30px;">

        <a href="CurrentDayDelivery.aspx">
            <div id="OrderReceivedCount" runat="server" style="width: 300px; height: 120px; background-color: red; margin: 0px 20px 22px 0px; float: left">

                <h2 id="CDlv"><span style="color: #f5f5f5;" font-size: 50px;">
                    <asp:Label ID="lblReceivedCount" runat="server"></asp:Label></span></h2>
                <div id="CurrentDlvtbl" style="padding-left: 20px; height: 100px;">
                    <asp:GridView ID="Gvnoofodrec" Font-Size="16px" Font-Names="verdana" RowStyle-BorderColor="#9CB1CE" runat="server" AutoGenerateColumns="true"></asp:GridView>
                    <br />
                     <asp:GridView ID="GvRegions" Font-Size="16px" Font-Names="verdana" RowStyle-BorderColor="#9CB1CE" runat="server">
                    </asp:GridView>
                </div>
               <%--   <div id="GRIDlbl" style="padding-left: 20px; height: 100px;">
                   
                </div>--%>
                <asp:Label ID="lblreceived" runat="server">
                <h3><span style="color:#fff;font-family:Verdana;">No of Orders Received</span></h3>
                </asp:Label>

            </div>
              <div id="NoReceivedCount" runat="server" visible="false" style="width: 300px; height: 120px; background-color: red; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #f5f5f5; font-size:50px;">0
                </span></h2>
                <asp:Label ID="Label3" runat="server">
                <h3><span style="color:#fff;font-family:Verdana;">No of Orders Received</span></h3>
                </asp:Label>
            </div>

        </a>

        <a href="ReadyforDelivery.aspx">
            <div style="width: 300px; height: 120px; background-color: #4CA04C; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lblReadyforDeliveryCount" runat="server">
                    </asp:Label>
                </span></h2>

                <asp:Label ID="lbldispatch" runat="server">
                <h3><span style="color:#fff; font-family:Verdana;">Orders to be Delivered</span></h3>
                </asp:Label>

            </div>
        </a>

        <a href="Dispatched.aspx">
            <div style="width: 300px; height: 120px; background-color: orange; margin: 0px 0px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lblDispatchedCount" runat="server">
                    </asp:Label>
                </span></h2>

                <asp:Label ID="lbldispatched" runat="server">
                <h3><span style="color:#fff; font-family:Verdana;">Orders Dispatched</span></h3>
                </asp:Label>

            </div>
        </a>

        <a href="Delivered.aspx">
            <div style="width: 298px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e;">
                    <asp:Label ID="lblDeliveredCount" runat="server">
                    </asp:Label>
                </span></h2>

                <asp:Label ID="lbldelivered" runat="server">
                <h3><span style="color:#004A80; font-family:Verdana;">Orders Delivered</span></h3>
                </asp:Label>

            </div>
        </a>

        <a href="NextDayDelivery.aspx">
            <div style="width: 145px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 10px 22px 0px; float: left">
                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblNxtDayDeliveryCount" runat="server">
                    </asp:Label>
                </span></h2>

                <asp:Label ID="lblNxtDayDelivery" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Next Day Delivery</span></h3>
                </asp:Label>

            </div>
        </a>

        <a href="issuesandrefunds.aspx">
            <div style="width: 143px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 20px 22px 0px; float: left">
                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblIssues" runat="server"></asp:Label>
                </span></h2>

                <asp:Label ID="lblIssuesText" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;font-size:smaller;">Cancelled & Refunded</span></h3>
                </asp:Label>



            </div>
        </a>
        <a href="AssociatesCashOnDelivery.aspx" id="AssociatesCOD" runat="server" visible="false">
            <div style="width: 143px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblAssociatesCODCount" runat="server">
                    </asp:Label>
                </span></h2>

                <asp:Label ID="lblAssociatesCOD" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Timing Delivery</span></h3>
                </asp:Label>

            </div>
        </a>

        <a href="InstantDelivery.aspx">
            <div style="width: 145px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 10px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblInstantDeliveryCount" runat="server"></asp:Label>
                </span></h2>

                <asp:Label ID="lblInstantDelivery" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Express Delivery</span></h3>
                </asp:Label>

            </div>
        </a>
        <a href="MidnightDelivery.aspx">
            <div style="width: 143px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 0px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblMidnightDeliveryCount" runat="server"></asp:Label>
                </span></h2>

                <asp:Label ID="lblMidnightDelivery" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Midnight Delivery</span></h3>
                </asp:Label>

            </div>
        </a>


        <asp:HyperLink ID="idunorder" runat="server">
            <div style="width: 298px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Image ID="rupeesymbol" runat="server" Style="margin-bottom: 5px;" ImageUrl="~/images/Rupee-Symbol.png" Height="25" Width="20" />
                    <asp:Label ID="lblRevenue" runat="server"></asp:Label>
                </span></h2>

                <asp:Label ID="txtRevenue" runat="server" Visible="false">
                <h3><span style="color:#004A80;font-family:Arial;">Revenue (Excluding Refund)</span></h3>
                </asp:Label>

                <asp:Label ID="txtUnordered" runat="server" Visible="false">
                <h3><span style="color:#004A80;font-family:Arial;">Dropped Customers</span></h3>
                </asp:Label>

            </div>
        </asp:HyperLink>
          <a href="TimingDeliveryOrders.aspx">
            <div id="TimingOrders" runat="server" visible="false" style="width: 145px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 10px 22px 0px; float: left">
                <h2 id="TDlv"><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblTimingDeliveryCount" runat="server"></asp:Label>
                </span></h2>
                <div id="TimingDlvTbl" style="padding-left: 10px; height: 100px;">
                    <asp:GridView ID="gvTimingDeliveryOrders" Font-Size="16px" Font-Names="verdana" RowStyle-BorderColor="#9CB1CE" runat="server" AutoGenerateColumns="true"></asp:GridView>
                </div>
                <asp:Label ID="Label2" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Timing Delivery</span></h3>
                </asp:Label>

            </div>
                
            <div id="NoTimingOrders" runat="server" visible="false" style="width: 145px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 10px 22px 0px; float: left">

                <h2><span style="color:#1e1e1e; font-size:40px;">0
                </span></h2>

                <asp:Label ID="Label1" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Timing Delivery</span></h3>
                </asp:Label>
            </div>
        </a>
          <a href="LastMinDeliveryOrders.aspx">
            <div style="width: 143px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 20px 22px 0px; float: left">

                <h2><span style="color: #1e1e1e; font-size: 40px;">
                    <asp:Label ID="lblLastMinDeliveryCount" runat="server">0</asp:Label>
                </span></h2>

                <asp:Label ID="lblLastMinDelivery" runat="server">
                <h3><span style="color:#004A80;font-family:Arial;">Late Orders</span></h3>
                </asp:Label>

            </div>
        </a>
       

        <div style="width: 298px; height: 120px; border: 1px solid #b6b2b2; margin: 0px 0px 22px 0px; float: left">

            <h2><span style="color: #1e1e1e; font-size: 40px;">
                <asp:Label ID="lblAvgCount" runat="server"></asp:Label>
            </span></h2>

            <asp:Label ID="txtAvgCount" runat="server" Visible="false">
                <h3><span style="color:#004A80;font-family:Arial;">Avg Daily Orders for last 30 Days</span></h3>
            </asp:Label>

            <asp:Label ID="txttotalCount" runat="server" Visible="false">
                <h3><span style="color:#004A80;font-family:Arial;">Total Orders for last 30 Days</span></h3>
            </asp:Label>

        </div>

    </div>

</asp:Content>
