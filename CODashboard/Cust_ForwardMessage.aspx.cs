using System;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Net.Mime;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Configuration;

namespace CODashboard
{
    public partial class Cust_ForwardMessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Showforwardorders();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void CloseWindow()
        {
            var sb = new StringBuilder();
            sb.Append("window.opener.RefreshPage();");
            sb.Append("window.close();");

            ClientScript.RegisterClientScriptBlock(GetType(), "CloseWindowScript",
                                                   sb.ToString(), true);
        }

        private void Showforwardorders()
        {
            try
            {
                var strorid = Request.QueryString["om"];
                var str = strorid.Split(',');
                var ds1 = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(str[0]);
                var dt = ds1.Tables[0].Copy();
                dt.Clear();
                for (var i = 0; i < str.Length - 1; i++)
                {
                    var ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderid(str[i]);
                    foreach (DataRow r in ds.Tables[0].Rows)
                    {
                        dt.Rows.Add(r.ItemArray);
                    }
                }
                Gvforward.DataSource = dt;
                Gvforward.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnForward_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in Gvforward.Rows)
                {
                    var txtemail = (TextBox)(row.Cells[3].FindControl("txtEmail"));
                    var txtmessage = (TextBox)(row.Cells[4].FindControl("txtMessage"));
                    if (txtemail.Text == string.Empty) continue;
                    var index = row.RowIndex;
                    var strorderid = (Gvforward.Rows[index].Cells[0].Text);
                    DataSet dsOrderDetails = new DataSet();
                    dsOrderDetails = ProjectDL.OrderDL.Ins.GetCustomerOrderHistorybyOrderid(strorderid);
                    DataSet dsOrderProducts = new DataSet();
                    dsOrderProducts = ProjectDL.OrderDL.Ins.ShowOrderProducts(strorderid);
                    string body = string.Empty;
                    string smsbody = string.Empty;
                    string productdetails = string.Empty;
                    int Tempid = 13;
                    DataSet dsEmailTemplate = new DataSet();
                    dsEmailTemplate = ProjectDL.CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
                    if (dsEmailTemplate.Tables[0].Rows.Count > 0)
                    {
                        body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                        body = body.Replace("ORDERNUMBER", "" + strorderid + "");
                        body = body.Replace("SLNO", "" + dsOrderDetails.Tables[0].Rows[0]["SNo"].ToString() + "");
                        body = body.Replace("TRANSACTIONID", "" + dsOrderDetails.Tables[0].Rows[0]["TransactionId"].ToString() + "");
                        body = body.Replace("ORDERDATE", "" + dsOrderDetails.Tables[0].Rows[0]["OrderedDate"].ToString() + "");
                        body = body.Replace("DELIVERYTIMINGRATE", "" + dsOrderDetails.Tables[0].Rows[0]["DeliveryTimingRate"] + "");
                        body = body.Replace("DELIVERYDATE", "" + dsOrderDetails.Tables[0].Rows[0]["DeliveryDate"].ToString() + "");
                        body = body.Replace("DELIVERYTIMING", "" + dsOrderDetails.Tables[0].Rows[0]["DeliveryTiming"].ToString() + "");
                        body = body.Replace("CUSTOMERNAME", "" + dsOrderDetails.Tables[0].Rows[0]["CustomerName"].ToString() + "");
                        body = body.Replace("CUSTOMEREML", "" + dsOrderDetails.Tables[0].Rows[0]["CustomerEmail"].ToString() + "");

                        body = body.Replace("RECIPIENTLANDMARK", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientLandMark"].ToString() + "");
                        body = body.Replace("RECIPIENTNAME", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientName"].ToString() + "");
                        body = body.Replace("RECIPIENTADDRESS1", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientAddress1"].ToString() + "");
                        body = body.Replace("RECIPIENTADDRESS2", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientAddress2"].ToString() + "");
                        body = body.Replace("RECIPIENTPHONE", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientPhone"].ToString() + "");
                        body = body.Replace("RECIPIENTMOBILE", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientMobilePhone"].ToString() + "");
                        body = body.Replace("RECIPIENTCITY", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientCityName"].ToString() + "");
                        body = body.Replace("RECIPIENTSTATE", "" + dsOrderDetails.Tables[0].Rows[0]["StateName"].ToString() + "");
                        body = body.Replace("RECIPIENTZIPCODE", "" + dsOrderDetails.Tables[0].Rows[0]["RecipientZipCode"].ToString() + "");
                        body = body.Replace("SHIPPINGCOST", "" + dsOrderDetails.Tables[0].Rows[0]["ShippingCost"].ToString() + "");
                        body = body.Replace("TOTALAMOUNT", "" + dsOrderDetails.Tables[0].Rows[0]["TotalAmount"].ToString() + "");
                        body = body.Replace("SUBTOTAL", "" + dsOrderProducts.Tables[1].Rows[0]["TotalProductCost"].ToString() + "");
                        int i = 1;
                        foreach (DataRow dr1 in dsOrderProducts.Tables[0].Rows)
                        {
                            productdetails += "<tr>";
                            productdetails += "<td colspan='7'>" + i.ToString() + "." + "<b><span style='font-size:12px; font-family:arial,sans-serif; color:#303030'>  " + dr1["Productid"].ToString() + " - " + dr1["ProductName"].ToString() + "</span></b></td>";
                            productdetails += "</tr>";
                            productdetails += "<tr><td colspan='7'>&nbsp;</td></tr>";
                            productdetails += "<tr>";
                            productdetails += "<td width='10%'align='center'><a href='" + ConfigurationManager.AppSettings["Ishttp"] + "www.countryoven.com/" + dsOrderDetails.Tables[0].Rows[0]["RecipientCityName"].ToString().ToLower() + "/Send-Online/" + dr1["SEOProductName"] + "'><img src='" + dr1["productimage1"] + "' width='50' height='50'/></a></td>";
                            productdetails += "<td width='10%'align='center'><span style='font-size:12px; font-family:arial,sans-serif; color:#303030'>" + dr1["ProductName"].ToString() + "-" + dr1["ProductFeatures"].ToString() + "</span></td>";
                            productdetails += "<td width='10%'align='center'><span style='font-size:12px; font-family:arial,sans-serif; color:#303030'>" + dr1["Quantity"].ToString() + "</span></td>";
                            productdetails += "<td width='10%'align='right'><span style='font-size:12px; font-family:arial,sans-serif; color:#303030'>" + "Rs." + dr1["Price"].ToString() + "</span></td>";
                            productdetails += "<td width='25%'align='right'><span style='font-size:12px; font-family:arial,sans-serif; color:#303030'>" + dr1["Message"].ToString() + "</span></td>";
                            productdetails += "</tr>";
                            productdetails += "<tr><td colspan='8'><hr style='border:1px dotted #aaaaaa'></td></tr>";
                            productdetails += "<tr><td colspan='9'>&nbsp;</td></tr>";
                            i++;
                        }

                        body = body.Replace("PRODUCTDETAILSLOOP", "" + productdetails + "");
                    }
                    MailMessage mailMsg = new MailMessage();
                    mailMsg.To.Add(new MailAddress(txtemail.Text));
                    if (txtemail.Text == "kukatpally@countryoven.com")
                    {
                        //mailMsg.CC.Add(new MailAddress("countryoven@gmail.com"));
                        mailMsg.CC.Add(new MailAddress("production.kukatpally@countryoven.com"));
                        //mailMsg.Bcc.Add(new MailAddress("countryoven@gmail.com"));
                    }
                    else if (txtemail.Text == "madhapur@countryoven.com")
                    {
                        mailMsg.CC.Add(new MailAddress("rajesh.chopra@countryoven.com"));
                        mailMsg.CC.Add(new MailAddress("production.madhapur@countryoven.com"));
                        //mailMsg.Bcc.Add(new MailAddress("countryoven@gmail.com"));
                    }
                    else if (txtemail.Text == "anirudhyamaity@gmail.com")
                    {
                        mailMsg.CC.Add(new MailAddress("nagsureshsurat@gmail.com"));
                        mailMsg.CC.Add(new MailAddress("venkat.k29@gmail.com"));
                        //mailMsg.Bcc.Add(new MailAddress("countryoven@gmail.com"));
                    }
                    mailMsg.From = new MailAddress("contact@countryoven.com");
                    mailMsg.Subject = txtmessage.Text.ToString();
                    mailMsg.Body = body;
                    mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                    SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                    System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");
                    smtpClient.Credentials = credentials;
                    smtpClient.Send(mailMsg);
                    OrderDL.Ins.UpdateForwardEmailByorderId(strorderid, txtemail.Text);
                }
                lblmessage.Visible = true;

                CloseWindow();
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}