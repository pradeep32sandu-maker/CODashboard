using System;
using System.Data;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using ProjectDL;

namespace CODashboard
{
    public partial class DeliveryAddressfull : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 26 &&
                       Session["PermissionString"].ToString().Substring(26 - 1, 1) == "1")
                    {
                        BindRecipientDetails();
                        if (!IsPostBack)
                        {

                            if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                            {
                                //txtStartDate.Text = Session["StartDate1"].ToString();
                                //txtEndDate.Text = Session["EndDate1"].ToString();
                            }
                            else
                            {
                                //txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                                //txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            }

                            if (Session["DropdownCity"] != null)
                            {
                                //ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                            }

                            //BindCurrentDayOrders();
                        }
                    }
                    else
                    {
                        Response.Redirect("Signin.aspx", false);
                    }
                }
                else
                {
                    Response.Redirect("Signin.aspx", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindRecipientDetails()
        {
            try
            {


                DataSet dsmultiAddress = OrderDL.Ins.GetMultiAddressbyDate(Session["DeliveryDate"].ToString());

                string ReceipientDetails = "";
                foreach (DataRow drmultiAddress in dsmultiAddress.Tables[0].Rows)
                {
                    ReceipientDetails += "<div style='width: 262px;height:233px;float: left;'>";
                    ReceipientDetails += "<div style='border:solid;width: 262px;height:233px;'>";
                    ReceipientDetails += "<b>" + "Invoice No :" + "</b>" + drmultiAddress["SNo"] + "<br/>" + "<b>" + "Sender Name : " + "</b>" + drmultiAddress["customername"] + "<br/>" + "<b>" + "Customer Phone : " + "</b>" + drmultiAddress["CustomerPhone"] + "<br/>" + "<b>" + "Sender Mobile No : " + "</b>" + drmultiAddress["CustomerMobilePhone"] + "<br/>"
                        + "<b>" + "Recipient Name : " + "</b>" + drmultiAddress["RecipientName"] + "<br/>" + "<b>" + " Recipient Phone : " + "</b>" + drmultiAddress["RecipientPhone"] + "<br/>" + "<b>" + " Mobile : " + "</b>" + drmultiAddress["RecipientMobilePhone"]
                            + "<br/>" + "<b>" + "Address : " + "</b>" + drmultiAddress["RecipientAddress"] + "<br/>" + "<b>" + "Landmark : " + "</b>" + drmultiAddress["RecipientLandMark"] + "<br/>" + "<b>" + "City : " + "</b>" + drmultiAddress["RecipientCityName"] + " - " + drmultiAddress["RecipientZipCode"];
                    ReceipientDetails += "</div></div><div></div>";
                }
                litmultipleDeliveryAddress.Text = ReceipientDetails;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}