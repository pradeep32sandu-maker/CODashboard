using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
namespace CODashboard
{
    public partial class Associate_UpdateOrderStatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["oi"] != null)
                {
                    Binddlordstatus();
                    ShoworderDetails();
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

        private void Binddlordstatus()
        {
            try
            {
                var llist1 = new ListItem("Select DeliveryStatus", "0");
                var list2 = new ListItem("Ready For Delivery", "1");
                var list4 = new ListItem("Delivered", "3");
                var list5 = new ListItem("__________________", "4");
                var list6 = new ListItem("Partial Delivery", "5");
                var list7 = new ListItem("Cancelled", "6");
                var list8 = new ListItem("Refund Issued", "7");
                var list9 = new ListItem("Order on Hold", "8");
                ddlOrderStatus.Items.Add(llist1);
                ddlOrderStatus.Items.Add(list2);
                ddlOrderStatus.Items.Add(list4);
                ddlOrderStatus.Items.Add(list5);
                ddlOrderStatus.Items.Add(list6);
                ddlOrderStatus.Items.Add(list7);
                ddlOrderStatus.Items.Add(list8);
                ddlOrderStatus.Items.Add(list9);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void ShoworderDetails()
        {
            try
            {
                var ds = ProjectDL.OrderDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["oi"]);
                if (ds.Tables[0].Rows.Count <= 0) return;
                lblOrderId.Text = ds.Tables[0].Rows[0]["OrderID"].ToString();
                lblOrderstatus.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                txtFirstName.Text = ds.Tables[0].Rows[0]["RecipientFirstName"].ToString() + " " + ds.Tables[0].Rows[0]["RecipientLastName"].ToString();
                txtDeliveryDate.Text = ds.Tables[0].Rows[0]["DeliveryDate"].ToString();
                ViewState["DeliveryDate"] = ds.Tables[0].Rows[0]["DeliveryDate"].ToString();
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
                SaveOrderStatus();
                lblMsg.Visible = true;
                lblMsg.Text = "Successfully Sent";
                Response.Redirect("Associate_Main.aspx", false);

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Gets the order details. Saves and Updates the order details if needed
        /// </summary>
        private void SaveOrderStatus()
        {
            try
            {
                var dsorstatus = ProjectDL.OrderDL.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["oi"]);
                if (ddlOrderStatus.SelectedIndex != 0)
                {
                    //if (Convert.ToDateTime(txtDeliveryDate.Text).Date >= Convert.ToDateTime(ViewState["DeliveryDate"].ToString()).Date)
                    //{
                    if (lblOrderstatus.Text.Trim() != ddlOrderStatus.SelectedItem.Text)
                    {
                        ProjectDL.OrderDL.Ins.UpdateOrderStatusbyOid(lblOrderId.Text, ddlOrderStatus.SelectedItem.Text);


                        if (dsorstatus.Tables[0].Rows[0]["OrderStatus"].ToString() != ddlOrderStatus.SelectedItem.Text)
                        {
                            //ProjectBL.OrderBL.Ins.InsertOrderStatus(Request.QueryString["oi"], Session["AdminName"].ToString(), ddlOrderStatus.SelectedItem.Text, txtRemarks.Text, txtRecipientName.Text, txtRecipientmsg.Text);
                        }
                        if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                        {



                            int Tempid = 7;
                            string body = "";
                            DataSet dsEmailTemplate = new DataSet();
                            dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);

                            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
                            {
                                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                                body = body.Replace("CUSTOMERNAME", "" + dsorstatus.Tables[0].Rows[0]["CustomerFirstName"] + "");
                                body = body.Replace("ORDERNUMBER", "" + Request.QueryString["oi"] + "");
                            }
                            MailMessage mailMsg = new MailMessage();
                            mailMsg.To.Add(new MailAddress(dsorstatus.Tables[0].Rows[0]["CustomerEmail"].ToString()));
                            mailMsg.From = new MailAddress("noreply@countryoven.in");
                            mailMsg.Subject = dsEmailTemplate.Tables[0].Rows[0]["Subject"].ToString(); ;

                            mailMsg.Body = body;
                            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                            //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");

                            smtpClient.Credentials = credentials;
                            smtpClient.Send(mailMsg);

                            CloseWindow();


                            //#pragma warning disable 612,618
                            //                            var msg = new MailMessage
                            //                            {
                            //                                Subject = "Order Status",
                            //                                To = dsorstatus.Tables[0].Rows[0]["CustomerEmail"].ToString(),
                            //                                From = "no-reply@countryoven.in",
                            //                                Body = "Dear " + dsorstatus.Tables[0].Rows[0]["CustomerFirstName"] + " " + dsorstatus.Tables[0].Rows[0]["CustomerlastName"] +
                            //                                       " ,<br/><br /> Your Order with Order No: " +
                            //                                       Request.QueryString["oi"] +
                            //                                       " has been Delivered. <br/><br/>Team, <br/> GifaGift.",
                            //                                BodyFormat = MailFormat.Html
                            //                            };
                            //#pragma warning restore 612,618
                            //#pragma warning disable 612,618
                            //                            SmtpMail.SmtpServer = "mail.giftagift.com";
                            //#pragma warning restore 612,618
                            //#pragma warning disable 612,618
                            //                            SmtpMail.Send(msg);
                            //#pragma warning restore 612,618
                        }

                    }
                    //                }
                    //                else
                    //                {
                    //#pragma warning disable 612,618
                    //                    Page.RegisterStartupScript("asdssads", "<script>alert('Enter Valid DeliveryDate');</script>");
                    //#pragma warning restore 612,618
                    //                }
                }
                else
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("asdssads", "<script>alert('Select DeliveryStatus');</script>");
#pragma warning restore 612,618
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

        private void ClearData()
        {
            try
            {
                ddlOrderStatus.SelectedIndex = 0;
                txtRecipientmsg.Text = string.Empty;
                txtRemarks.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}