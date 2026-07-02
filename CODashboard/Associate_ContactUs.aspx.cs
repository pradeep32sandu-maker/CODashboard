using System;
using System.Collections;
using System.Configuration;
using System.Data;
//using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
//using System.Web.Mail;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;


namespace CODashboard
{
    public partial class Associate_ContactUs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PermissionString"] != null)
            {
                if (Session["PermissionString"].ToString().Length >= 29 &&
                    Session["PermissionString"].ToString().Substring(29 - 1, 1) == "1")
                {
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

        /// <summary>
        /// Method for sending email. 
        /// </summary>
        private void SendMail()
        {
            try
            {
                string sBody = string.Empty;
                MailMessage message = new MailMessage();


                sBody += "<table>";
                sBody += "<tr>";
                sBody += "<td align='left'>Dear &nbsp;<span style='background-color: rgb(204, 204, 255);'>GAGADMIN</span><br><br>&nbsp;&nbsp;&nbsp;<font color='#CC0066'></td>";
                sBody += "</tr>";
                sBody += "<tr>";
                sBody += "<td align='left'>" + txtMessage.Text + "</td>";
                sBody += "</tr>";
                sBody += "<tr>";
                sBody += "<td align='left'>" + txtFromMailId.Text + "</td>";
                sBody += "</tr>";
                sBody += "</table>";
                message.Body = sBody;

                message.To.Add(new MailAddress("contact@countryoven.com"));
                message.From = new MailAddress(txtFromMailId.Text);
                message.Subject = txtSubject.Text;

                message.Body = sBody;
                message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(sBody, null, MediaTypeNames.Text.Html));
                SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");
                smtpClient.Credentials = credentials;
                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                SendMail();
                txtFromMailId.Text = txtMessage.Text = txtSubject.Text = "";
                tdMessage.Visible = true;
                tdMessage.InnerHtml = "Thankyou, We will Reach You Back ASAP";
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtFromMailId.Text = txtMessage.Text = txtSubject.Text = "";
            tdMessage.Visible = false;
        }
    }
}