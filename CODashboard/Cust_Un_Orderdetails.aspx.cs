using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class Cust_Un_Orderdetails : System.Web.UI.Page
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
                var dsOrderDetails = OrderDL.Ins.GetUnOrderCustomerOrderHistorybyOrderidAdmin(Request.QueryString["ord"]);
                if (dsOrderDetails.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow r in dsOrderDetails.Tables[0].Rows)
                    {
                        lblSerialNo.Text = r["SNo"].ToString();
                       // lblorderid.Text = r["OrderId"].ToString();
                        lblDeliveryDate.Text = Convert.ToDateTime(r["DeliveryDate"].ToString()).ToLongDateString();
                        lblDeliveryTime.Text = r["DeliveryTiming"].ToString();
                        lblRecivedDate.Text = Convert.ToDateTime(r["OrderDate"].ToString()).ToLongDateString();
                        lblRecivedTime.Text = (r["ordertime"].ToString());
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
                        lblAddress2.Text = r["RecipientAddress2"].ToString();
                        lblLandMark.Text = r["RecipientLandMark"].ToString();
                        lblCity.Text = r["RecipientCityName"].ToString();
                        lblState.Text = r["StateName"].ToString();
                        lblCountry.Text = r["CountryName"].ToString();
                        lblPhoneNo.Text = r["RecipientPhone"].ToString();
                        lblRecipientMobileNo.Text = r["RecipientMobilePhone"].ToString();
                        lblrecipientzipcode.Text = r["RecipientZipCode"].ToString();
                        lblShippingrate.Text =
                            decimal.Round(Convert.ToDecimal(r["ShippingCost"].ToString()), 2).ToString(CultureInfo.InvariantCulture);
                        if ((r["DeliveryTimingRate"].ToString()) == string.Empty)
                        {
                            lbltimmingCharges.Text = "0";
                        }
                        else
                            lbltimmingCharges.Text =
                                decimal.Round(Convert.ToDecimal(r["DeliveryTimingRate"].ToString()), 2).ToString(CultureInfo.InvariantCulture);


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
                var strOrderProd = string.Empty;
                var dsOrderproducts = OrderDL.Ins.ShowOrderProducts(Request.QueryString["ord"]);
                strOrderProd += "<table style='font-size:13px;' width='100%' border='1'>";
                strOrderProd += "<tr>";
                strOrderProd += "<th>ProductImage</th>";
                strOrderProd += "<th>ProductName</th>";
                strOrderProd += "<th>Features</th>";
                strOrderProd += "<th>Quantity</th>";
                strOrderProd += "<th>Amount</th>";
                strOrderProd += "</tr>";
                if (dsOrderproducts.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow r in dsOrderproducts.Tables[0].Rows)
                    {
                        strOrderProd += "<tr>";
                        strOrderProd += "<td><img src='" + r["productimage"] +
                                        "' width='50' height='50'/><br/><font color='red'>" + r["ProductId"] +
                                        "</font></td>";
                        strOrderProd += "<td align='center'>" + r["productname"] + "</td>";
                        strOrderProd += "<td align='center'>" + r["ProductFeatures"] + "</td>";
                        strOrderProd += "<td align='center'>" + r["Quantity"] + "&nbsp;</td>";
                        strOrderProd += "<td align='center'>" + r["Price"] + "</td>";
                        strOrderProd += "</tr>";
                        strOrderProd += "<tr>";
                        strOrderProd += "<td colspan='6' align='left'>Message : " + r["Message"] + "</td>";
                        strOrderProd += "</tr>";
                    }
                }
                strOrderProd += "</table>";
                litProductDescription.Text = strOrderProd;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}