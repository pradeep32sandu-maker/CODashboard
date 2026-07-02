using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Net.Mail;
using System.Net.Mime;

namespace CODashboard
{
    public partial class ManageCOWalletAccount : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 9 &&
                        Session["PermissionString"].ToString().Substring(9 - 1, 1) == "1")
                    {

                        if (!IsPostBack)
                        {
                            manageCoWallet.Visible = false;
                            BindGvCOWalletAccount();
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


        /// <summary>
        /// Binds all the Corporate to the GridView.
        /// </summary>
        private void BindGvCOWalletAccount()
        {
            try
            {
                string customerId = "1";
                DataSet dscoWallet = CustomerDL.Ins.GetCoWalletCustomer(Convert.ToDecimal(customerId));
                if (dscoWallet.Tables[2].Rows.Count > 0)
                {
                    gvCoWalletAccount.DataSource = dscoWallet.Tables[2];
                    gvCoWalletAccount.DataBind();
                }
                else
                {
                    dscoWallet.Tables[2].Rows.Add(dscoWallet.Tables[2].NewRow());
                    gvCoWalletAccount.Rows[0].Cells[0].Text = "No CoWallet Customer Details Found";
                    gvCoWalletAccount.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtCustomerId.Text != string.Empty)
                {
                    CustomerDL.Ins.UpdateCoWalletCustomer(Convert.ToDecimal(txtCustomerId.Text), Convert.ToDecimal(txtDepositedAmount.Text), Session["UserName"].ToString());
                    lblMsg.Text = txtCustomerName.Text + "'s  Account  Rs.  " + txtDepositedAmount.Text + ".00" + " Credited Successfully";
                    lblMsg.Visible = true;
                    txtCustomerId.Text = string.Empty;
                    txtCustomerName.Text = string.Empty;
                    txtEmailID.Text = string.Empty;
                    txtMobileNo.Text = string.Empty;
                    txtBalance.Text = string.Empty;
                    btnUpdate.Visible = false;
                    txtDepositedAmount.Text = string.Empty;
                    txtDepositedAmount.Visible = false;
                    manageCoWallet.Visible = false;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Something wrong, Contact IT Team ');</script>",
                                                        false);
                }

                BindGvCOWalletAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageCOWalletAccount.aspx");
            try
            {
                txtCustomerId.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCoWalletAccount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {

                    var CustomerID = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["customerid"] = CustomerID.ToString(CultureInfo.InvariantCulture);
                    DataSet dscorporater = CustomerDL.Ins.GetCoWalletCustomer(Convert.ToDecimal(CustomerID));
                    txtCustomerId.Text = dscorporater.Tables[0].Rows[0]["customerid"].ToString();
                    txtCustomerName.Text = dscorporater.Tables[0].Rows[0]["CustomerFirstName"].ToString() + ' ' + dscorporater.Tables[0].Rows[0]["CustomerLastName"].ToString();
                    txtEmailID.Text = dscorporater.Tables[0].Rows[0]["PrimaryEmail"].ToString();
                    txtMobileNo.Text = dscorporater.Tables[0].Rows[0]["MobilePhone"].ToString();
                    txtBalance.Text = dscorporater.Tables[0].Rows[0]["CoWallet"].ToString();
                    btnUpdate.Visible = true;
                    manageCoWallet.Visible = true;
                    AddCoWallet.Visible = false;
                    txtDepositedAmount.Text = string.Empty;
                    txtDepositedAmount.Visible = true;
                    lblMsg.Visible = false;
                }

                BindGvCOWalletAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCoWalletAccount_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvCoWalletAccount.PageIndex = e.NewPageIndex;
                BindGvCOWalletAccount();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCoWalletAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {

                DataSet dsCustDetails = OrderDL.Ins.SearchOrdersbyOidTranId(txtOrderId.Text);

                if (dsCustDetails.Tables[0].Rows.Count > 0)
                {
                    string couponcode = dsCustDetails.Tables[0].Rows[0]["CouponCode"].ToString();

                    //if (couponcode == Convert.ToString(0))
                    //{
                    if (dsCustDetails.Tables[0].Rows[0]["CustomerEmail"].ToString() == txtEmailAddress.Text)
                    {
                        CustomerDL.Ins.AddCoWalletCustomer(txtEmailAddress.Text, Convert.ToDecimal(txtAmount.Text));

                        // Tracking CoWallet Details

                        DataSet dsCustomerDetails = new DataSet();
                        dsCustomerDetails = ProjectDL.OrderDL.Ins.GetCustomerDetailsbyEmailid(txtEmailAddress.Text);

                        int customerid = Convert.ToInt32(dsCustomerDetails.Tables[0].Rows[0]["CustomerId"]);
                        string typeofdeposite = "Cashback for Order";

                        CustomerDL.Ins.CoWalletTracking(customerid, txtEmailAddress.Text, txtOrderId.Text, Convert.ToDecimal(txtAmount.Text), Session["UserName"].ToString(), typeofdeposite, "");

                        // End of Tracking CoWallet Details

                        lblMsg.Text = "Amount of Rs. " + txtAmount.Text + " is Credited Successfully";
                        lblMsg.Visible = true;

                        SendMailToCustomer(txtEmailAddress.Text, txtAmount.Text);
                        txtOrderId.Text = string.Empty;
                        txtEmailAddress.Text = string.Empty;
                        txtAmount.Text = string.Empty;
                        manageCoWallet.Visible = false;
                        BindGvCOWalletAccount();
                        //}
                        //else
                        //{
                        //    lblMsg.Text = "Customer Email is mismatched.";
                        //    lblMsg.Visible = true;
                        //}
                    }

                    else
                    {
                        lblMsg.Text = "This order already used the coupon code";
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    lblMsg.Text = "No details found for given Orderid";
                    lblMsg.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        private void SendMailToCustomer(string CustomerEmail, string Amount)
        {
            DataSet dsCustomerDetails = new DataSet();
            dsCustomerDetails = ProjectDL.OrderDL.Ins.GetCustomerDetailsbyEmailid(CustomerEmail);

            string body = string.Empty;
            string smsbody = string.Empty;
            string productdetails = string.Empty;
            int Tempid = 30;
            DataSet dsEmailTemplate = new DataSet();
            dsEmailTemplate = ProjectDL.CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
            {
                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                body = body.Replace("Amount", "" + Amount + "");
                body = body.Replace("CUSTOMERNAME", "" + dsCustomerDetails.Tables[0].Rows[0]["CustomerFirstName"].ToString() + "");
                body = body.Replace("CoWallet", "" + dsCustomerDetails.Tables[0].Rows[0]["CoWallet"].ToString() + "");
            }
            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress(dsCustomerDetails.Tables[0].Rows[0]["PrimaryEmail"].ToString()));
            mailMsg.Bcc.Add(new MailAddress("nagsureshsurat@gmail.com"));

            mailMsg.From = new MailAddress("noreply@countryoven.com");
            mailMsg.Subject = "Rs." + Amount + " added as cash back in CountryOven Wallet";
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);

        }
        protected void btncancel_Click(object sender, EventArgs e)
        {
            txtEmailAddress.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtOrderId.Text = string.Empty;
            lblMsg.Visible = false;
        }
    }
}