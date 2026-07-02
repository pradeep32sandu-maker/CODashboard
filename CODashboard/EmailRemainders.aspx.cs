using System;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Net.Mail;
using System.Net.Mime;

namespace CODashboard
{
    public partial class EmailRemainders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSubject.Text))
                {
                    lblMessage.Text = "Enter Subject of Email";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtemailbody.Text))
                {
                    lblMessage.Text = "Enter Email Body";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtsql.Text))
                {
                    lblMessage.Text = "Run Query Before Submit";
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtemailbody.Text))
                {
                    string body = string.Empty;
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["coconnectionstring"].ToString());

                    SqlDataAdapter cmd = new SqlDataAdapter(txtsql.Text, con);
                    DataSet ds = new DataSet();
                    try
                    {
                        cmd.Fill(ds);
                    }
                    catch (Exception)
                    {

                        lblMessage.Text = "Invalid Query";
                        return;
                    }

                    con.Close();
                    if (ds.Tables[0].Rows.Count <= 0)
                    {
                        lblMessage.Text = "No Records Found";
                        return;
                    }
                    string[] testEmails = txtTestEmail.Text.Split(',');
                    int i = 0, j = 0;
                    foreach (DataColumn column in ds.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToLower() == "custemail")
                        {
                            j = 1;
                            break;
                        }
                    }
                    if (j == 0)
                    {
                        lblMessage.Text = "CustEmail Column Not exists";
                        return;
                    }
                    string CUSTOMERNAME = null, RECEIPENTNAME = null, DELIVERYDATE = null, COUPONCODE = null, DISCOUNT = null;
                    foreach (DataColumn column in ds.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToUpper() == "CUSTOMERNAME")
                        {
                            CUSTOMERNAME = "CUSTOMERNAME";
                        }
                        if (column.ColumnName.ToUpper() == "RECEIPENTNAME")
                        {
                            RECEIPENTNAME = "RECEIPENTNAME";
                        }
                        if (column.ColumnName.ToUpper() == "DELIVERYDATE")
                        {
                            DELIVERYDATE = "DELIVERYDATE";
                        }
                        if (column.ColumnName.ToUpper() == "COUPONCODE")
                        {
                            COUPONCODE = "COUPONCODE";
                        }
                        if (column.ColumnName.ToUpper() == "DISCOUNT")
                        {
                            DISCOUNT = "DISCOUNT";
                        }
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        MailMessage mailMsg = new MailMessage();
                        mailMsg.To.Add(new MailAddress(dr["custemail"].ToString()));
                        mailMsg.From = new MailAddress("noreply@countryoven.com", "Country Oven");

                        mailMsg.Subject = txtSubject.Text;
                        body = Server.HtmlDecode(txtemailbody.Text);
                        body = Server.HtmlDecode(txtemailbody.Text);
                        if (!string.IsNullOrEmpty(CUSTOMERNAME))
                            body = body.Replace("CUSTOMERNAME", "" + dr["CUSTOMERNAME"].ToString() + "");
                        if (!string.IsNullOrEmpty(RECEIPENTNAME))
                            body = body.Replace("RECEIPENTNAME", "" + dr["RECEIPENTNAME"].ToString() + "");
                        if (!string.IsNullOrEmpty(DELIVERYDATE))
                            body = body.Replace("DELIVERYDATE", "" + dr["DELIVERYDATE"].ToString() + "");
                        if (!string.IsNullOrEmpty(COUPONCODE))
                            body = body.Replace("COUPONCODE", "" + dr["COUPONCODE"].ToString() + "");
                        if (!string.IsNullOrEmpty(DISCOUNT))
                            body = body.Replace("DISCOUNT", "" + dr["DISCOUNT"].ToString() + "");
                        mailMsg.Body = body;
                        mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                        SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                        System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                        smtpClient.Credentials = credentials;
                        smtpClient.Send(mailMsg);
                        i++;
                    }
                    lblMessage.Text = "Message Sent Successfully";

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnShowDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["coconnectionstring"].ToString());

                SqlDataAdapter cmd = new SqlDataAdapter(txtsql.Text, con);
                DataSet ds = new DataSet();
                cmd.Fill(ds);
                grdvwEmailReminders.DataSource = ds;
                grdvwEmailReminders.DataBind();
                con.Close();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void grdvwEmailTemplates_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                //divMessage.Visible = false;
                grdvwEmailReminders.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btntest_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSubject.Text))
                {
                    lblMessage.Text = "Enter Subject of Email";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtemailbody.Text))
                {
                    lblMessage.Text = "Enter Email Body";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtTestEmail.Text))
                {
                    lblMessage.Text = "Enter Test Email";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtsql.Text))
                {
                    lblMessage.Text = "Run Query Before Submit";
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtemailbody.Text))
                {
                    string body = string.Empty;
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["coconnectionstring"].ToString());

                    SqlDataAdapter cmd = new SqlDataAdapter(txtsql.Text, con);
                    DataSet ds = new DataSet();
                    try
                    {
                        cmd.Fill(ds);
                    }
                    catch (Exception)
                    {

                        lblMessage.Text = "Invalid Query";
                        return;
                    }

                    con.Close();
                    if (ds.Tables[0].Rows.Count <= 0)
                    {
                        lblMessage.Text = "No Records Found";
                        return;
                    }
                    string[] testEmails = txtTestEmail.Text.Split(',');
                    int i = 0, j = 0;
                    foreach (DataColumn column in ds.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToLower() == "custemail")
                        {
                            j = 1;
                            break;
                        }
                    }
                    if (j == 0)
                    {
                        lblMessage.Text = "CustEmail Column Not exists";
                        return;
                    }
                    string CUSTOMERNAME = null, RECEIPENTNAME = null, DELIVERYDATE = null, COUPONCODE = null, DISCOUNT = null;
                    foreach (DataColumn column in ds.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToUpper() == "CUSTOMERNAME")
                        {
                            CUSTOMERNAME = "CUSTOMERNAME";
                        }
                        if (column.ColumnName.ToUpper() == "RECEIPENTNAME")
                        {
                            RECEIPENTNAME = "RECEIPENTNAME";
                        }
                        if (column.ColumnName.ToUpper() == "DELIVERYDATE")
                        {
                            DELIVERYDATE = "DELIVERYDATE";
                        }
                        if (column.ColumnName.ToUpper() == "COUPONCODE")
                        {
                            COUPONCODE = "COUPONCODE";
                        }
                        if (column.ColumnName.ToUpper() == "DISCOUNT")
                        {
                            DISCOUNT = "DISCOUNT";
                        }
                    }
                    foreach (string testEmail in testEmails)
                    {
                        MailMessage mailMsg = new MailMessage();
                        mailMsg.To.Add(new MailAddress(testEmail));
                        mailMsg.From = new MailAddress("noreply@countryoven.com", "Country Oven");

                        mailMsg.Subject = txtSubject.Text;
                        body = Server.HtmlDecode(txtemailbody.Text);
                        if (!string.IsNullOrEmpty(CUSTOMERNAME))
                            body = body.Replace("CUSTOMERNAME", "" + ds.Tables[0].Rows[0]["CUSTOMERNAME"].ToString() + "");
                        if (!string.IsNullOrEmpty(RECEIPENTNAME))
                            body = body.Replace("RECEIPENTNAME ", "" + ds.Tables[0].Rows[0]["RECEIPENTNAME"].ToString() + "");
                        if (!string.IsNullOrEmpty(DELIVERYDATE))
                            body = body.Replace("DELIVERYDATE", "" + ds.Tables[0].Rows[0]["DELIVERYDATE"].ToString() + "");
                        if (!string.IsNullOrEmpty(COUPONCODE))
                            body = body.Replace("COUPONCODE", "" + ds.Tables[0].Rows[0]["COUPONCODE"].ToString() + "");
                        if (!string.IsNullOrEmpty(DISCOUNT))
                            body = body.Replace("DISCOUNT", "" + ds.Tables[0].Rows[0]["DISCOUNT"].ToString() + "");
                        mailMsg.Body = body;
                        mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                        SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                        System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                        smtpClient.Credentials = credentials;
                        smtpClient.Send(mailMsg);
                        i++;
                    }
                    lblMessage.Text = "Message Sent Successfully";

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