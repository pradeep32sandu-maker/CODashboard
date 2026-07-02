using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class Cust_orderdetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["ord"] != null)
                    {
                        ShowOrderbyOrderId();
                        ShowOrderProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method to retrieve details of an order by OrderId
        /// </summary>
        private void ShowOrderbyOrderId()
        {
            try
            {
                var dsOrderDetails = OrderDL.Ins.GetCustomerOrderHistorybyOrderidAdmin(Request.QueryString["ord"]);
                if (dsOrderDetails.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow r in dsOrderDetails.Tables[0].Rows)
                    {

                        lblSerialno.Text = r["SNo"].ToString();
                        lblOrderId.Text = r["OrderId"].ToString();
                        lblDeliveryDate.Text = Convert.ToDateTime(r["DeliveryDate"].ToString()).ToLongDateString();
                        lblDeliveryTime.Text = r["DeliveryTiming"].ToString();
                        lblOrderDate.Text = Convert.ToDateTime(r["OrderDate"].ToString()).ToLongDateString();
                        lblOrderSatus.Text = r["OrderStatus"].ToString();
                        lblCustomerName.Text = r["CustomerFirstName"].ToString() + " " + r["CustomerLastName"].ToString();
                        lblIPAddress.Text = r["CustomerIPAddress"].ToString();
                        lblCustCity.Text = r["CustomerCityName"].ToString();
                        lblCustSate.Text = r["CustomerState"].ToString();
                        lblCustCountry.Text = r["CustomerCountry"].ToString();
                        lblMobileNo.Text = r["CustomerMobilePhone"].ToString();
                        lblEmail.Text = r["CustomerEmail"].ToString();
                        lblPhone.Text = r["CustomerPhone"].ToString();
                        lblRecipientName.Text = r["RecipientFirstName"].ToString() + " " + r["RecipientLastName"].ToString();
                        lblRecipientMobileNo.Text = r["RecipientMobilePhone"].ToString();
                        lblAddress1.Text = r["RecipientAddress1"].ToString();
                        //lblAddress2.Text = r["RecipientAddress2"].ToString();
                        lblLandMark.Text = r["RecipientLandMark"].ToString();
                        lblTransaction.Text = r["TransactionId"].ToString();
                        lblCity.Text = r["RecipientCityName"].ToString();
                        lblState.Text = r["StateName"].ToString();
                        lblRecipientCountry.Text = r["CountryName"].ToString();
                        lblPhoneNo.Text = r["RecipientPhone"].ToString();
                        lblRecipientMobileNo.Text = r["RecipientMobilePhone"].ToString();
                        //lblComments.Text = r["CustomerComments"].ToString();
                        lblrecipientzipcode.Text = r["RecipientZipCode"].ToString();
                        lblGateway.Text = r["Gateway"].ToString();
                        lblAssociate.Text = dsOrderDetails.Tables[4].Rows[0]["AssociateName"].ToString();
                        lblDisc.Text = r["DiscountAmount"].ToString();
                        lblUsedWallet.Text = r["UsedWalletAmt"].ToString();
                        lblShippingrate.Text =
                            decimal.Round(Convert.ToDecimal(r["ShippingCost"].ToString()), 2).ToString(CultureInfo.InvariantCulture);
                        if ((r["DeliveryTimingRate"].ToString()) == string.Empty)
                        {
                            lbltimmingCharges.Text = "0";
                        }
                        else
                            lbltimmingCharges.Text =
                                decimal.Round(Convert.ToDecimal(r["DeliveryTimingRate"].ToString()), 2).ToString(CultureInfo.InvariantCulture);


                        var dsCustCount =
                            OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(r["CustomerId"].ToString()));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 100)
                            {
                                lblstar.Visible = true;
                            }
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                            {
                                lblOrderHistory.Text = "New";
                            }
                            else
                            {
                                lblOrderHistory.Text = "R-" + (dsCustCount.Tables[0].Rows[0]["custcount"].ToString());
                            }
                        }
                        if (r["Gateway"].ToString() == "CashOnDelivery")
                        {
                            CODTEXT.Visible = true;
                        }


                        if (r["TotalAmount"].ToString() != string.Empty)
                        {



                            lblTotalAmmount.Text = r["TotalAmount"].ToString();
                        }
                        else
                        {
                            lblTotalAmmount.Text = "-";
                        }
                    }
                }
                var ds = OrderDL.Ins.ShowOrderStatus(Request.QueryString["ord"]);
                if (ds.Tables[0].Rows.Count > 1)
                {
                    lblUpdatedby.Text = ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["StatusChangedby"].ToString();
                    lbllastUpdated.Text = ds.Tables[0].Rows[ds.Tables[0].Rows.Count - 1]["OrderedDate"].ToString();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method for Showing Products ordered on Selected Date.
        /// </summary>
        private void ShowOrderProducts()
        {
            try
            {
                
                var dsOrderproducts = OrderDL.Ins.ShowOrderProducts(Request.QueryString["ord"]);
                lblGiftingMsg.Text = dsOrderproducts.Tables[0].Rows[0]["GiftingCard"].ToString();
                var strOrderProd = string.Empty;
                strOrderProd += " <table cellspacing='0' border='0' align='center' cellpadding='0' width='800'>";

                strOrderProd += "<td valign='top'>";
                strOrderProd += "<table bordercolor='#000000' border='1' width='800' style='color: #000; font-family: Verdana; font-size: 12px; margin-top: 30px; font-weight: bold; border: 1px solid #000;'>";
                strOrderProd += " <tr>";
                strOrderProd += "<td colspan='7' align='center' >Product Details </td>";
                strOrderProd += " </tr>";
                strOrderProd += " <tr>";
                strOrderProd += "<tr>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>SL No.</td>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Product Image</td>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Product Name</td>";
                strOrderProd += " <td align='center' valign='top' class='unsubscribe'>Product Features</td>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Quantity</td>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Price</td>";
                strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Sub Total</td>";
                strOrderProd += "</tr>";
                if (dsOrderproducts.Tables[0].Rows.Count > 0)
                {
                    int i = 1;
                    foreach (DataRow r in dsOrderproducts.Tables[0].Rows)
                    {
                        strOrderProd += "<tr>";
                        strOrderProd += " <td align='center' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + i.ToString() + "</td>";
                        strOrderProd += "  <td align='center' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'><img src='" + r["productimage"] +
                                        "' width='50' height='50'/><br/><font color='red'>" + r["ProductId"] +
                                        "</font></td>";
                        strOrderProd += " <td align='center' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["productname"] + "</td>";
                        strOrderProd += "<td align='left' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["ProductFeatures"] + "</td>";
                        strOrderProd += " <td align='center' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["Quantity"] + "</td>";
                        strOrderProd += " <td align='center' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["mainproductcost"] + "</td>";
                        strOrderProd += " <td align='center' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["SubTotal"] + "</td>";
                        strOrderProd += "</tr>";
                        strOrderProd += " <tr bordercolor='#000000'>";
                        strOrderProd += "<td colspan='7' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;'>Message On " + r["ProductId"] + " : " +
                                        r["Message"] + "";
                        if (r["MessageInsideBottle"].ToString() != "")
                        {
                            strOrderProd += "<br><br>Message in Bottle : " + r["MessageInsideBottle"] + "</td>";
                        }
                        strOrderProd += " </tr>";
                        i++;
                    }
                }
                strOrderProd += " </tr>";
                strOrderProd += " </table>";
                strOrderProd += " </td>";
                strOrderProd += " </tr>";
                strOrderProd += "</table>";
                litProductDescription.Text = strOrderProd;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //Session["ctrl"] = pnl1;
            ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('Print.aspx','PrintMe','height=900px,width=1500px,scrollbars=1');</script>");
        }
    }
}