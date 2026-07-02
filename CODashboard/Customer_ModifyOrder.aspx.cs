using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Collections.Generic;

namespace CODashboard
{
    public partial class Customer_ModifyOrder : System.Web.UI.Page
    {
        TextBox txt = new TextBox();
        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Showorderproducts();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {
                    if (Request.UrlReferrer != null)
                    {
                        ViewState["ReferrerUrl"] = Request.UrlReferrer.PathAndQuery;
                    }
                    if (Request.QueryString["OD"] != null)
                    {
                        // Request.QueryString["OD"].ToString();
                    }
                    ShoworderDetails();
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method to Display Details of Ordered Products in Table
        /// </summary>
        private void Showorderproducts()
        {
            try
            {
                DataSet dsordProduct = OrderDL.Ins.ShowOrderProducts(Request.QueryString["OD"]);

                if (dsordProduct.Tables[0].Rows.Count > 0)
                {
                    string strproduct = "<table width='100%'>";
                    for (int i = 1; i <= dsordProduct.Tables[0].Rows.Count; i++)
                    {
                        Label txt = new Label
                        {
                            ID = "TextBoxMessage" + i.ToString(CultureInfo.InvariantCulture),
                            Text = dsordProduct.Tables[0].Rows[i - 1]["Message"].ToString()
                        };
                        strproduct += "<tr>";
                        strproduct += "<td align='right' width='50%' style='color:#21568c'>Message On " + dsordProduct.Tables[0].Rows[i - 1]["ProductId"] +
                                      " :</td>  ";
                        strproduct += "<td align='left' width='50%'> " + txt.Text + "</br>   </td>  ";
                        strproduct += "</tr>";

                    }
                    strproduct += "</table>";
                    litorderproduct.Text = strproduct;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method to Display Details of Order History of Customer
        /// </summary>
        private void ShoworderDetails()
        {
            try
            {
                DataSet dsorder = OrderDL.Ins.GetCustomerOrderHistorybyOrderidAdmin(Request.QueryString["OD"]);
                if (dsorder.Tables[0].Rows.Count > 0)
                {
                    lblCustfirstName.Text = dsorder.Tables[0].Rows[0]["CustomerFirstName"].ToString();
                    lblCustlastName.Text = dsorder.Tables[0].Rows[0]["CustomerLastName"].ToString();
                    lblCustEMail.Text = dsorder.Tables[0].Rows[0]["CustomerEmail"].ToString();
                    lblCustphone.Text = dsorder.Tables[0].Rows[0]["CustomerPhone"].ToString();
                    lblCustMobileno.Text = dsorder.Tables[0].Rows[0]["CustomerPhone"].ToString();
                    lblCustAddress1.Text = dsorder.Tables[0].Rows[0]["CustomerAddress1"].ToString();
                    lblCustAddress2.Text = dsorder.Tables[0].Rows[0]["CustomerAddress2"].ToString();
                    lblCustCity.Text = dsorder.Tables[0].Rows[0]["CustomerCityName"].ToString();
                    lblCustZip.Text = dsorder.Tables[0].Rows[0]["CustomerZipCode"].ToString();
                    lblCustState.Text = dsorder.Tables[0].Rows[0]["CustomerState"].ToString();
                    lblCustCountry.Text = dsorder.Tables[0].Rows[0]["CustomerCountry"].ToString();
                    txtCustomerComments.Text = dsorder.Tables[0].Rows[0]["CustomerComments"].ToString();
                    txtDeliveryDate.Text = dsorder.Tables[0].Rows[0]["DeliveryDate"].ToString();
                    txtRecipientFirstName.Text = dsorder.Tables[0].Rows[0]["RecipientFirstName"].ToString();
                    txtRecipientLastName.Text = dsorder.Tables[0].Rows[0]["RecipientLastName"].ToString();
                    txtRecipientEmail.Text = dsorder.Tables[0].Rows[0]["RecipientEmail"].ToString();
                    txtRecipientPhoneNo.Text = dsorder.Tables[0].Rows[0]["RecipientPhone"].ToString();
                    txtRecipientMobileNo.Text = dsorder.Tables[0].Rows[0]["RecipientMobilePhone"].ToString();
                    txtRecipientAddress1.Text = dsorder.Tables[0].Rows[0]["RecipientAddress1"].ToString();
                    txtRecipientAddress2.Text = dsorder.Tables[0].Rows[0]["RecipientAddress2"].ToString();
                    txtRecipientLAndMark.Text = dsorder.Tables[0].Rows[0]["RecipientLandMark"].ToString();
                    txtRecipientCity.Text = dsorder.Tables[0].Rows[0]["RecipientCityName"].ToString();
                    txtRecipientState.Text = dsorder.Tables[0].Rows[0]["StateName"].ToString();
                    txtRecipientCountry.Text = dsorder.Tables[0].Rows[0]["CountryName"].ToString();
                    txtRecipientZip.Text = dsorder.Tables[0].Rows[0]["RecipientZipCode"].ToString();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        /// <summary>
        /// Method for Updating Order Details of Recipient of Customer
        /// </summary>
        private void Updateorderdetails()
        {
            try
            {
                OrderDL.Ins.UpdateOrderdetailsbyorderid(Request.QueryString["OD"].ToString(), txtCustomerComments.Text, txtRecipientFirstName.Text, txtRecipientLastName.Text, txtRecipientEmail.Text, txtRecipientPhoneNo.Text, txtRecipientMobileNo.Text, txtRecipientAddress1.Text,
                                                        txtRecipientAddress2.Text, txtRecipientLAndMark.Text,
                                                        txtRecipientCity.Text, txtRecipientState.Text,
                                                        txtRecipientCountry.Text, txtRecipientZip.Text,
                                                        Convert.ToDateTime(txtDeliveryDate.Text));
                DataSet dsorderproduct = OrderDL.Ins.ShowOrderProducts(Request.QueryString["OD"]);
                if (dsorderproduct.Tables[0].Rows.Count > 0)
                {
                    for (int i = 1; i <= dsorderproduct.Tables[0].Rows.Count; i++)
                    {
                        string txtbox = "TextBoxMessage" + i.ToString(CultureInfo.InvariantCulture);
                        var tb = panel1.FindControl(txtbox) as TextBox;
                        if (tb != null)
                            OrderDL.Ins.Updateorderproductmessagebyorderid(
                                dsorderproduct.Tables[0].Rows[i - 1]["OrderID"].ToString(), tb.Text);
                    }
                }
                object referrer = ViewState["ReferrerUrl"];
                if (referrer != null)
                {
                    Response.Redirect((string)referrer, false);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                   "<script language='javascript' type='text/javascript' >alert('Details Modified Successfully');</script>",
                                                                   false);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        /// <summary>
        /// Updating Order Details of Recipient of Customer on Button Click 
        /// </summary>
        protected void btnmodify_Click(object sender, EventArgs e)
        {
            try
            {
                Updateorderdetails();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnrcancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Customer_newordersdisplay.aspx", false);
        }
    }
}