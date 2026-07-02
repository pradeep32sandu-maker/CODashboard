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
    public partial class WalletRefund : System.Web.UI.Page
    {
        int invoice = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 39 &&
                        Session["PermissionString"].ToString().Substring(39 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            //GetallAssociates();
                            //txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            //txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            //rdoDeliveryDate.Checked = true;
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
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtInvoice.Text != string.Empty)
                {
                    DataSet dssearchord = OrderDL.Ins.SearchOrdersbyOidTranId(txtInvoice.Text);
                    if (dssearchord.Tables[0].Rows.Count > 0)
                    {
                        Session["Invoice"] = txtInvoice.Text;
                        txtCustomerFullName.Text = dssearchord.Tables[0].Rows[0]["CustomerFirstName"].ToString() + ' ' + dssearchord.Tables[0].Rows[0]["CustomerLastName"].ToString(); ;
                        txtMobile.Text = dssearchord.Tables[0].Rows[0]["CustomerPhone"].ToString();
                        txtEmail.Text = dssearchord.Tables[0].Rows[0]["PrimaryEmail"].ToString();
                        txtExistingWallte.Text = dssearchord.Tables[0].Rows[0]["CoWallet"].ToString();
                        txtDepositType.Text = "Refund Converted to Wallet";
                        txtReason.Text = string.Empty;
                        txtDeposit.Text = string.Empty;
                        lblMsg.Visible = false;
                        BindCowalletTracking(Session["Invoice"].ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                  "<script language='javascript' type='text/javascript' >alert('Please Enter Another Invoice No');</script>",
                                                                  false);
                        txtCustomerFullName.Text = string.Empty;
                        txtMobile.Text = string.Empty;
                        txtEmail.Text = string.Empty;
                        txtExistingWallte.Text = string.Empty;
                        txtDepositType.Text = string.Empty;
                        txtReason.Text = string.Empty;
                        txtDeposit.Text = string.Empty;
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                  "<script language='javascript' type='text/javascript' >alert('Please Enter Invoice No');</script>",
                                                                  false);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtDeposit.Text) > 0 && txtReason.Text != string.Empty)
            {
                //Insert To Add CoWallet Tracking
                DataSet dssearchord = OrderDL.Ins.SearchOrdersbyOidTranId(txtInvoice.Text);
                int customerid = Convert.ToInt32(dssearchord.Tables[0].Rows[0]["CustomerId"]);
                invoice = Convert.ToInt32(dssearchord.Tables[0].Rows[0]["SNo"]);
                string typeofdeposite = "Refund Converted to Wallet";
                //string typeofdeposite = "Cashback for Order";
                CustomerDL.Ins.CoRefundWalletTracking(customerid, txtEmail.Text, txtInvoice.Text, Convert.ToDecimal(txtDeposit.Text), Session["UserName"].ToString(), typeofdeposite, txtReason.Text);
                //End CoWallet Tracking Code
                CustomerDL.Ins.UpdateCoWalletCustomer(Convert.ToDecimal(customerid), Convert.ToDecimal(txtDeposit.Text), Session["UserName"].ToString());
                lblMsg.Text = txtCustomerFullName.Text + "'s  Account  Rs.  " + txtDeposit.Text + ".00" + " Credited Successfully";
                lblMsg.Visible = true;
                SendMailToCustomer(txtEmail.Text, txtDeposit.Text);
                txtCustomerFullName.Text = string.Empty;
                txtDeposit.Text = string.Empty;
                txtDepositType.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtExistingWallte.Text = string.Empty;
                txtInvoice.Text = string.Empty;
                txtReason.Text = string.Empty;
                txtMobile.Text = string.Empty;
                BindCowalletTracking(Session["Invoice"].ToString());
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Enter Amount & Reason ');</script>", false);
            }
        }
        protected void btncancel_Click(object sender, EventArgs e)
        {
            txtCustomerFullName.Text = string.Empty;
            txtDeposit.Text = string.Empty;
            txtDepositType.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtExistingWallte.Text = string.Empty;
            txtInvoice.Text = string.Empty;
            txtReason.Text = string.Empty;
            txtMobile.Text = string.Empty;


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
            mailMsg.Bcc.Add(new MailAddress("anirudhya@countryoven.com"));
            mailMsg.Bcc.Add(new MailAddress("rajeshkumar@countryoven.com "));
            mailMsg.From = new MailAddress("noreply@countryoven.com");
            mailMsg.Subject = "Inv#" + invoice + "-Rs." + Amount + " Refund Converted to Wallet";
            //mailMsg.Subject = "Rs." + Amount + " Cashback for Order";
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);

        }

        private void BindCowalletTracking(string Invoice)
        {
            try
            {
                DataSet dsTracking = OrderDL.Ins.SearchOrdersbyOidTranId(Invoice);
                GVOrders.Visible = true;
                GVOrders.DataSource = dsTracking.Tables[1].DefaultView;
                GVOrders.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}