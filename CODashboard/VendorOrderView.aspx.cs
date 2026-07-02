using System;
using System.Data;
using System.Web.UI;
using ProjectDL;
using System.Web.Configuration;

namespace CODashboard
{
    public partial class VendorOrderView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //if (Session["PermissionString"] != null)
                //{
                //    if (Session["PermissionString"].ToString().Length >= 32 &&
                //        Session["PermissionString"].ToString().Substring(32 - 1, 1) == "1")
                //    {
                if (!IsPostBack)
                {
                    if (Request.QueryString["ord"] != null)
                    {
                        ShoworederDetails();
                    }
                }
                //    }
                //    else
                //    {
                //        Response.Redirect("login.aspx", false);
                //    }
                //}
                //else
                //{
                //    Response.Redirect("login.aspx", false);
                //}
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
                var ds = AdminDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["ord"]);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblSerialno.Text = ds.Tables[0].Rows[0]["SNo"].ToString();
                    lblOrderId.Text = ds.Tables[0].Rows[0]["OrderID"].ToString();
                    // var strdeltim = ds.Tables[0].Rows[0]["DeliveryTiming"].ToString();
                    //if (strdeltim.Length > 0)
                    //{
                    //    lblDeliveryTime.Text = strdeltim.Substring(0, strdeltim.IndexOf("(", StringComparison.Ordinal));
                    //}
                    lblDeliveryTime.Text = ds.Tables[0].Rows[0]["DeliveryTiming"].ToString();
                    lblDeliveryDate.Text =
                        Convert.ToDateTime(ds.Tables[0].Rows[0]["DeliveryDate"].ToString()).ToLongDateString();
                    lblSenderName.Text = ds.Tables[0].Rows[0]["CustomerFirstName"].ToString();
                    lblcustomeremail.Text = ds.Tables[0].Rows[0]["CustomerEmail"].ToString();
                    lbllastname.Text = ds.Tables[0].Rows[0]["CustomerLastName"].ToString();
                    lblCountry.Text = ds.Tables[0].Rows[0]["CustomerCountry"].ToString();
                    lblRecipientName.Text = ds.Tables[0].Rows[0]["RecipientName"].ToString();
                    lblAddress1.Text = ds.Tables[0].Rows[0]["RecipientAddress1"].ToString();
                    lblAddress2.Text = ds.Tables[0].Rows[0]["RecipientAddress2"].ToString();
                    lblLandMark.Text = ds.Tables[0].Rows[0]["RecipientLandMark"].ToString();
                    lblRecipientCity.Text = ds.Tables[0].Rows[0]["RecipientCityName"].ToString();
                    lblRecipientState.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
                    lblRecipientCountry.Text = ds.Tables[0].Rows[0]["CountryName"].ToString();
                    lblRecipientPhoneNo.Text = ds.Tables[0].Rows[0]["RecipientPhone"].ToString();
                    lblMobileNo.Text = ds.Tables[0].Rows[0]["RecipientMobilePhone"].ToString();
                    lblZipcode.Text = ds.Tables[0].Rows[0]["RecipientZipCode"].ToString();
                    lblOrderSatus.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                    lblSenderComments.Text = ds.Tables[0].Rows[0]["CustomerComments"].ToString();
                    lblOrderDate.Text =
                        Convert.ToDateTime(ds.Tables[0].Rows[0]["OrderDate"].ToString()).ToLongDateString();
                    if (lblDeliveryTime.Text != "Between 9 AM to 7 PM ($0.00)")
                    {
                        if (ds.Tables[0].Rows[0]["DigitalPhoto"].ToString() != string.Empty)
                        {
                            if (ds.Tables[0].Rows[0]["DigitalPhoto"].ToString() != "No")
                            {
                                digitalphotorow.Visible = true;
                                lblDigitalphoto.Text = ds.Tables[0].Rows[0]["DigitalPhoto"].ToString();
                            }
                        }
                    }

                    var dsordprod = AdminDL.Ins.ShowOrderProductsByBrands(Request.QueryString["ord"],
                                                                              Session["username"].ToString());
                    var strOrderProd = string.Empty;
                    strOrderProd += "<table width='100%' cellpadding='0' cellspacing='0' border='1px' >";
                    strOrderProd += "<tr>";
                    strOrderProd += "<th align='Center'>Product Code</th>";
                    strOrderProd += "<th align='center'>Product Name</th>";
                    strOrderProd += "<th align='center'>Flavour / Color</th>";
                    strOrderProd += "<th align='center'>Wt.</th>";
                    strOrderProd += "<th align='center'>Qty.</th>";
                    strOrderProd += "</tr>";
                    if (dsordprod.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow r in dsordprod.Tables[0].Rows)
                        {
                            strOrderProd += "<tr>";
                            strOrderProd += "<td>" + r["ProductId"] + "</td>";
                            strOrderProd += "<td align='center'>" + r["ProductName"] + "</td>";
                            strOrderProd += "<td align='center'>" + r["GroupName"] + "&nbsp;</td>";
                            strOrderProd += "<td align='center'>" + r["GroupValue"] + "&nbsp;</td>";
                            strOrderProd += "<td align='center'>" + r["Quantity"] + "&nbsp;</td>";
                            strOrderProd += "</tr>";
                            strOrderProd += "<tr>";
                            strOrderProd += "<td align='left' colspan='5'>Message On " + r["ProductId"] + " : " +
                                            r["Message"] + "</td>";
                            strOrderProd += "</tr>";
                        }
                    }
                    strOrderProd += "</table>";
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