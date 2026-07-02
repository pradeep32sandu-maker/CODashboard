using System;
//using System.Web.Mail;
using System.Web.UI;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;

namespace CODashboard
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                var dsfgpwd = AdminDL.Ins.CheckAdminUser(txtUsername.Text);
                if (dsfgpwd.Tables[0].Rows.Count > 0)
                {
                    var email = dsfgpwd.Tables[0].Rows[0]["Email"].ToString();

                    if (email != string.Empty)
                    {
                        const int tempid = 3;
                        var emailtemplate = AdminDL.Ins.retriveTemplate(tempid);
                        var password = dsfgpwd.Tables[0].Rows[0]["Password"].ToString();
                        var body = emailtemplate.Tables[0].Rows[0]["Body"].ToString();
                        body = body.Replace("USERNAME", "" + txtUsername.Text + "");
                        body = body.Replace("PASSWORD", "" + password + "");




                        MailMessage mailMsg = new MailMessage();
                        mailMsg.To.Add(new MailAddress(email));
                        mailMsg.From = new MailAddress("noreply@countryoven.com");
                        mailMsg.Subject = "Your Password";

                        mailMsg.Body = body;
                        mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                        SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                        //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                        System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");
                        smtpClient.Credentials = credentials;
                        smtpClient.Send(mailMsg);
                        lblMsg.Visible = true;
                        lblMsg.Text = "Your Password Sent to Your Mail ID";

                    }
                    else
                    {
                        lblMsg.Text = "Contact Customer Care";
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    lblMsg.Text = "UserName does'nt exists/ Contact Customer Care";
                    lblMsg.Visible = true;
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("ForgotPassword.aspx", false);
        }
    }
}