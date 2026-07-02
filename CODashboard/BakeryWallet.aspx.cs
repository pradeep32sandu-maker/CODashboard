using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class BakeryWallet : System.Web.UI.Page
    {
        string smsbody = string.Empty;
        string body = string.Empty;
        int Tempid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PermissionString"] != null)
            {
                if (Session["PermissionString"].ToString().Length >= 38 &&
                    Session["PermissionString"].ToString().Substring(38 - 1, 1) == "1")
                {


                    if (!IsPostBack)
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "HideDiv()", true);
                    }
                }

                else
                {
                    Response.Redirect("/Signin.aspx", false);
                }
            }
            else
            {
                Response.Redirect("/Signin.aspx", false);
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] != null)
            {

                if (btnSubmit.Text == "Submit")
                {

                    SaveNewCustomer();

                }
                else if (btnSubmit.Text == "Update")
                {
                    UpdateOldCustomer();
                }
            }
            else
            {
                Response.Redirect("/Signin.aspx");
            }

        }

        private void UpdateOldCustomer()
        {
            ProjectDL.CustomerDL.Ins.AddCoWalletCustomer(txtemail.Text, Convert.ToDecimal(txtWalletAmount.Text));
            DataSet dsCustomerDetails = new DataSet();
            dsCustomerDetails = ProjectDL.OrderDL.Ins.GetCustomerDetailsbyEmailid(txtemail.Text);
            string customerid = dsCustomerDetails.Tables[0].Rows[0]["CustomerID"].ToString();
            ProjectDL.CustomerDL.Ins.CoWalletTracking(Convert.ToInt32(customerid), txtemail.Text, "Txn - BakeryCustomer", Convert.ToDecimal(txtWalletAmount.Text), Session["UserName"].ToString(), "Cashback for Order", ddlsubtype.SelectedItem.Text);
            lblsuccess.Visible = true;

            string UpdatedCoWalletAmount = dsCustomerDetails.Tables[0].Rows[0]["CoWallet"].ToString();
            SendUpdatedWalletAmountMailToCustomer(UpdatedCoWalletAmount);
            SendUpdatedWalletAmountSMSToCustomer(UpdatedCoWalletAmount);
            Clear();
        }

        private void SendUpdatedWalletAmountSMSToCustomer(string UpdatedCoWalletAmount)
        {

            string WalletAmountSMS = "We have credited Rs AMOUNT to your Country Oven wallet. Your updated wallet is Rs UPDATED. Use this wallet to shop at www.countryoven.com";

            WalletAmountSMS = WalletAmountSMS.Replace("AMOUNT", "" + txtWalletAmount.Text + "");
            WalletAmountSMS = WalletAmountSMS.Replace("UPDATED", "" + UpdatedCoWalletAmount + "");

            SMSCAPI obj = new SMSCAPI();
            string strPostResponse;
            string username = ConfigurationManager.AppSettings["Username"].ToString();
            string password = ConfigurationManager.AppSettings["Password"].ToString();

            strPostResponse = obj.SendSMS(username, password, txtmobile.Text, WalletAmountSMS);

        }

        private void SendUpdatedWalletAmountMailToCustomer(string UpdatedCoWalletAmount)
        {
            body = string.Empty;
            smsbody = string.Empty;
            string productdetails = string.Empty;
            Tempid = 30;
            DataSet dsEmailTemplate = new DataSet();
            dsEmailTemplate = ProjectDL.CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
            {
                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                body = body.Replace("Amount", "" + txtWalletAmount.Text + "");
                body = body.Replace("CUSTOMERNAME", "" + txtcustname.Text + "");
                body = body.Replace("CoWallet", "" + UpdatedCoWalletAmount + "");
            }

            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress(txtemail.Text));

            mailMsg.From = new MailAddress("noreply@countryoven.com");
            mailMsg.Subject = "Rs." + txtWalletAmount.Text + " added as cash back in CountryOven Wallet";
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);
        }

        private void SaveNewCustomer()
        {
            var dsCustomer = AdminDL.Ins.SelectCustomerLogin(txtemail.Text);

            if (dsCustomer.Tables[0].Rows.Count == 0)
            {
                string pwd = "";
                DataSet dsmaxid = new DataSet();
                dsmaxid = CustomerDL.Ins.SelectMaxCustomerid();
                string maxid = dsmaxid.Tables[0].Rows[0]["maxid"].ToString();
                pwd = maxid + txtemail.Text.Substring(0, 3);


                ProjectDL.CustomerRegistrationDL.Ins.SaveBakeryCustomerRegistration(0, txtcustname.Text, "", txtemail.Text, pwd, 1, 3954, txtmobile.Text, Convert.ToDecimal(txtWalletAmount.Text), Session["UserName"].ToString(), ddlsubtype.SelectedItem.Text);

                lblsuccess.Visible = true;

                SendRegistrationMailToCustomer(pwd);

                SendWalletAmountMailToCustomer();

                SendRegistrationSMSToCustomer();

                SendWalletAmountSMSToCustomer();

                Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                   "<script language='javascript' type='text/javascript' >alert('Email ID Already Exists');</script>",
                                                   false);
            }
        }

        private void SendWalletAmountSMSToCustomer()
        {
            string WalletAmountSMS = "We are delighted to serve you at Country Oven. We have credited 'Rs AMOUNT' to your Country Oven wallet. Use this wallet to shop at www.countryoven.com";

            WalletAmountSMS = WalletAmountSMS.Replace("AMOUNT", "" + txtWalletAmount.Text + "");

            SMSCAPI obj = new SMSCAPI();
            string strPostResponse;
            string username = ConfigurationManager.AppSettings["Username"].ToString();
            string password = ConfigurationManager.AppSettings["Password"].ToString();

            strPostResponse = obj.SendSMS(username, password, txtmobile.Text, WalletAmountSMS);



        }

        private void SendRegistrationSMSToCustomer()
        {


            SMSCAPI obj = new SMSCAPI();
            string strPostResponse;
            string username = ConfigurationManager.AppSettings["Username"].ToString();
            string password = ConfigurationManager.AppSettings["Password"].ToString();

            strPostResponse = obj.SendSMS(username, password, txtmobile.Text, "Thank you for registering at www.countryoven.com. Shop at our online store and enjoy delicious cakes and sweet treats from the comfort of your home.");


        }

        private void SendWalletAmountMailToCustomer()
        {
            DataSet dsCustomerDetails = new DataSet();
            dsCustomerDetails = ProjectDL.OrderDL.Ins.GetCustomerDetailsbyEmailid(txtemail.Text);



            Tempid = 30;
            DataSet dsEmailTemplate = new DataSet();
            dsEmailTemplate = ProjectDL.CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
            {
                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                body = body.Replace("Amount", "" + txtWalletAmount.Text + "");
                body = body.Replace("CUSTOMERNAME", "" + dsCustomerDetails.Tables[0].Rows[0]["CustomerFirstName"].ToString() + "");
                body = body.Replace("CoWallet", "" + dsCustomerDetails.Tables[0].Rows[0]["CoWallet"].ToString() + "");
            }
            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress(dsCustomerDetails.Tables[0].Rows[0]["PrimaryEmail"].ToString()));
            //mailMsg.Bcc.Add(new MailAddress("nagsureshsurat@gmail.com"));

            mailMsg.From = new MailAddress("noreply@countryoven.com");
            mailMsg.Subject = "Rs." + txtWalletAmount.Text + " added as cash back in CountryOven Wallet";
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");

            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);
        }

        private void SendRegistrationMailToCustomer(string Password)
        {

            Tempid = 1;

            DataSet dsEmailTemplate = new DataSet();
            dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
            {
                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                body = body.Replace("YOURNAME", "" + txtcustname.Text + "");
                body = body.Replace("YOURMAILID", "" + txtemail.Text + "");
                body = body.Replace("YOURPASSWORD", "" + Password + "");
            }
            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress(txtemail.Text));
            mailMsg.From = new MailAddress("noreply@countryoven.in");
            mailMsg.Subject = dsEmailTemplate.Tables[0].Rows[0]["Subject"].ToString();

            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);
        }

        private void Clear()
        {
            txtcustname.Text = string.Empty;
            txtemail.Text = string.Empty;
            txtmobile.Text = string.Empty;
            ddltype.SelectedIndex = 0;
            ddlsubtype.SelectedIndex = 0;
            txtWalletAmount.Text = string.Empty;
            txtorderamount.Text = string.Empty;
        }
        protected void ddltype_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSubtypebytype(ddltype.SelectedItem.Text);
        }

        private void BindSubtypebytype(string SelectedType)
        {
            if (SelectedType != "--SELECT--")
            {
                XmlTextReader xmlreader = new XmlTextReader(Server.MapPath("" + SelectedType + ".xml"));

                DataSet ds = new DataSet();
                ds.ReadXml(xmlreader);

                xmlreader.Close();
                if (ds.Tables.Count != 0)
                {

                    ddlsubtype.DataSource = ds;
                    ddlsubtype.DataTextField = "text";
                    ddlsubtype.DataValueField = "value";
                    ddlsubtype.DataBind();
                }
            }
        }
        protected void ddlsubtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtorderamount.Text = string.Empty;
            txtWalletAmount.Text = string.Empty;
            string subtype = ddlsubtype.SelectedItem.Text;
            if (subtype == "Order Value above Rs 300" || subtype == "Defence personal" || subtype == "Corporate employees" || subtype == "Students")
            {
                trorderamount.Visible = true;
            }
            else
            {
                trorderamount.Visible = false;
                txtWalletAmount.Text = ddlsubtype.SelectedItem.Value;

            }
        }
        protected void txtorderamount_TextChanged(object sender, EventArgs e)
        {
            if (txtorderamount.Text != "" && Convert.ToInt32(txtorderamount.Text) > 300)
            {
                int OrderAmount = Convert.ToInt32(txtorderamount.Text);
                int WalletAmount = (OrderAmount * 5) / 100;
                txtWalletAmount.Text = WalletAmount.ToString();

            }
        }
        protected void btnoldemail_Click(object sender, EventArgs e)
        {
            var dsCustomer = AdminDL.Ins.SelectCustomerLogin(txtoldcustomeremail.Text);

            if (dsCustomer.Tables[0].Rows.Count > 0)
            {
                Clear();
                txtcustname.Text = dsCustomer.Tables[0].Rows[0]["CustomerName"].ToString();
                txtemail.Text = txtoldcustomeremail.Text;
                txtmobile.Text = dsCustomer.Tables[0].Rows[0]["PhoneNO"].ToString();
                btnSubmit.Text = "Update";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "ShowDiv()", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                    "<script language='javascript' type='text/javascript' >alert('Email ID Not Registered');</script>",
                                                    false);
            }
        }



        protected void btnnewcustomer_Click(object sender, EventArgs e)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFn", "ShowDivfornewcust()", true);
            btnSubmit.Text = "Submit";
            lblsuccess.Visible = false;


        }
    }
}