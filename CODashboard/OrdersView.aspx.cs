using System;
using System.Web.Configuration;
using System.Data;
using System.Web.UI;
using ProjectDL;

namespace CODashboard
{
    public partial class OrdersView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {
                    if (Request.QueryString["ord"] != null)
                    {
                        ShoworederDetails();
                    }
                    else
                    {
                        Response.Redirect("Signin.aspx", false);
                    }
                }


            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void ShoworederDetails()
        {
            try
            {
                var ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["ord"]);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblSerialno.Text = ds.Tables[0].Rows[0]["SNo"].ToString();
                    lblOrderId.Text = ds.Tables[0].Rows[0]["OrderID"].ToString();
                    var strdeltim = ds.Tables[0].Rows[0]["DeliveryTiming"].ToString();
                    if (strdeltim.Length > 0 && strdeltim.IndexOfAny("(".ToCharArray()) != -1)
                    {
                        lblDeliveryTime.Text = strdeltim.Substring(0, strdeltim.IndexOf("(", StringComparison.Ordinal));
                    }
                    else
                    {
                        lblDeliveryTime.Text = ds.Tables[0].Rows[0]["DeliveryTiming"].ToString();
                    }

                    if (ds.Tables[0].Rows[0]["Gateway"].ToString() == "CashOnDelivery")
                    {
                        CODTEXT.Visible = true;
                    }


                    lblDeliveryDate.Text =
                    Convert.ToDateTime(ds.Tables[0].Rows[0]["DeliveryDate"].ToString()).ToLongDateString();
                    lblSenderName.Text = ds.Tables[0].Rows[0]["CustomerFirstName"].ToString() + " " + ds.Tables[0].Rows[0]["CustomerLastName"].ToString();
                    lblCity.Text = ds.Tables[0].Rows[0]["CustomerCityName"].ToString();
                    lblState.Text = ds.Tables[0].Rows[0]["CustomerState"].ToString();
                    lblCountry.Text = ds.Tables[0].Rows[0]["CustomerCountry"].ToString();
                    lblRecipientName.Text = ds.Tables[0].Rows[0]["RecipientFirstName"].ToString() + " " + ds.Tables[0].Rows[0]["RecipientLastName"].ToString();
                    lblAddress1.Text = ds.Tables[0].Rows[0]["RecipientAddress1"].ToString();

                    lblLandMark.Text = ds.Tables[0].Rows[0]["RecipientLandMark"].ToString();
                    lblRecipientCity.Text = ds.Tables[0].Rows[0]["RecipientCityName"].ToString();
                    lblRecipientState.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
                    lblRecipientCountry.Text = ds.Tables[0].Rows[0]["CountryName"].ToString();
                    lblRecipientPhoneNo.Text = ds.Tables[0].Rows[0]["RecipientPhone"].ToString();
                    lblMobileNo.Text = ds.Tables[0].Rows[0]["RecipientMobilePhone"].ToString();
                    lblZipcode.Text = ds.Tables[0].Rows[0]["RecipientZipcode"].ToString();
                    lblOrderSatus.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                    lblOrderDate.Text =
                   Convert.ToDateTime(ds.Tables[0].Rows[0]["OrderDate"].ToString()).ToLongDateString();
                    if (lblDeliveryTime.Text != "Between 9 AM to 7 PM ($0.00)")
                    {
                        if (ds.Tables[0].Rows[0]["DigitalPhoto"].ToString() != string.Empty)
                        {
                            if (ds.Tables[0].Rows[0]["DigitalPhoto"].ToString() != "No")
                            {
                            }
                        }
                    }

                    var dsordprod = OrderDL.Ins.ShowOrderProducts(Request.QueryString["ord"]);
                    lblGiftingMsg.Text = dsordprod.Tables[0].Rows[0]["GiftingCard"].ToString();
                    var strOrderProd = string.Empty;


                    strOrderProd += " <table cellspacing='0' border='0' align='center' cellpadding='0' width='800'>";
                    strOrderProd += " <tr>";
                    strOrderProd += "<td valign='top'>";
                    strOrderProd += "<table bordercolor='#000000' border='1' width='800' style='color: #000; font-family: Verdana; font-size: 12px; margin-top: 30px; font-weight: bold; border: 1px solid #000;'>";
                    strOrderProd += "<tr>";
                    strOrderProd += "<td align='center' valign='top' class='unsubscribe'>SL No.</td>";
                    strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Product Code</td>";
                    strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Product Name</td>";
                    strOrderProd += " <td align='center' valign='top' class='unsubscribe'>Product Features</td>";
                    strOrderProd += "<td align='center' valign='top' class='unsubscribe'>Quantity</td>";
                    strOrderProd += "</tr>";
                    if (dsordprod.Tables[0].Rows.Count > 0)
                    {
                        int i= 1;
                        foreach (DataRow r in dsordprod.Tables[0].Rows)
                        {
                            strOrderProd += "<tr>";
                            strOrderProd += "  <td align='center' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + i.ToString() + "</td>";
                            strOrderProd += "  <td align='center' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["ProductId"] + "</td>";
                            strOrderProd += " <td align='center' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["ProductName"] + "</td>";
                            strOrderProd += "<td align='left' valign='center' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["ProductFeatures"] + "</td>";
                            strOrderProd += " <td align='center' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px;'>" + r["Quantity"] + "</td>";
                            strOrderProd += "</tr>";
                            strOrderProd += " <tr bordercolor='#000000'>";

                            strOrderProd += "<td colspan='5' valign='top' class='unsubscribe' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px; padding-left: 15px;'>Message On " + r["ProductId"] + " : " +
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
                    strOrderProd += " </table>";
                    litOrderProduct.Text = strOrderProd;
                    litOrderProduct.Text = strOrderProd;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}