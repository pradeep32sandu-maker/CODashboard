using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class Cust_UpdateOrderStatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["UserType"].ToString() == "customercare" || Session["UserType"].ToString() == "admin" || Session["UserType"].ToString() == "chairman")
            //{
            if (!IsPostBack)
            {
                lblOrderId.Text = Request.QueryString["ord"];
                var ds = OrderDL.Ins.ShowOrderStatus(Request.QueryString["ord"]);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblOrderstatus.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                }
                BinddlRefundType();
                Binddlordstatus();
                ShoworderDetails();
            }
        }

        /// <summary>
        /// Method to Display OrderHistory of a Customer by OrderId.
        /// </summary>
        private void ShoworderDetails()
        {
            try
            {
                var ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderidAdmin(Request.QueryString["ord"]);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlOrderStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                    txtFirstName.Text = ds.Tables[0].Rows[0]["RecipientFirstName"].ToString() + " " + ds.Tables[0].Rows[0]["RecipientLastName"].ToString();
                    txtDeliveryDate.Text =
                        Convert.ToDateTime(ds.Tables[0].Rows[0]["DeliveryDate"].ToString()).ToString("MM/dd/yyyy");
                    txtRecipientmsg.Text = ds.Tables[2].Rows[0]["ReceiverComments"].ToString();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlOrderStatus.SelectedItem.Text == "Refund Issued" || ddlOrderStatus.SelectedItem.Text == "Partial Refund" || ddlOrderStatus.SelectedItem.Text == "Cancelled")
                {
                    trRefund.Visible = true;
                    ddlRefundReasonType.Visible = true;
                }
                else if (ddlOrderStatus.SelectedItem.Text == "Refund to Wallet" && Session["AdminName"].ToString() == "admin")
                {
                    trCOwalletRefund.Visible = true;
                }
                else
                {
                    trRefund.Visible = false;
                    trCOwalletRefund.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void BinddlRefundType()
        {
            try
            {
                var llist1 = new ListItem("Select Refund Reason Type", "0");
                var list2 = new ListItem("Customer Requested to cancel the order", "1");
                var list3 = new ListItem("Fraud Order", "2");
                var list4 = new ListItem("No Delivery Service", "3");
                var list5 = new ListItem("Extra delivery Price not accepted by Customer", "4");
                var list6 = new ListItem("Non Delivery", "5");
                var list7 = new ListItem("Late Delivery", "6");
                var list8 = new ListItem("Bad Delivery", "7");
                var list9 = new ListItem("Same Design not Possible", "8");
                ddlRefundReasonType.Items.Add(llist1);
                ddlRefundReasonType.Items.Add(list2);
                ddlRefundReasonType.Items.Add(list3);
                ddlRefundReasonType.Items.Add(list4);
                ddlRefundReasonType.Items.Add(list5);
                ddlRefundReasonType.Items.Add(list6);
                ddlRefundReasonType.Items.Add(list7);
                ddlRefundReasonType.Items.Add(list8);
                ddlRefundReasonType.Items.Add(list9);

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

        /// <summary>
        /// Method binding ListItems to the DropDownList.
        /// </summary>
        private void Binddlordstatus()
        {
            try
            {
                var llist1 = new ListItem("Select DeliveryStatus", "0");
                var list2 = new ListItem("Ready For Delivery", "1");
                var list3 = new ListItem("Refund to Wallet", "2");
                var list4 = new ListItem("Delivered", "3");
                var list5 = new ListItem("__________________", "4");
                var list6 = new ListItem("Partial Delivery", "5");
                var list7 = new ListItem("Cancelled", "6");
                var list8 = new ListItem("Refund Issued", "7");
                var list9 = new ListItem("Order on Hold", "8");
                var list10 = new ListItem("Refused by Recipient", "9");
                var list11 = new ListItem("Partial Refund", "10");
                ddlOrderStatus.Items.Add(llist1);
                ddlOrderStatus.Items.Add(list2);
                ddlOrderStatus.Items.Add(list3);
                ddlOrderStatus.Items.Add(list4);
                ddlOrderStatus.Items.Add(list5);
                ddlOrderStatus.Items.Add(list6);
                ddlOrderStatus.Items.Add(list7);
                ddlOrderStatus.Items.Add(list8);
                ddlOrderStatus.Items.Add(list9);
                ddlOrderStatus.Items.Add(list10);
                ddlOrderStatus.Items.Add(list11);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void btnUpdateOrderStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlRefundReasonType.Visible == true)
                {
                    if (ddlRefundReasonType.SelectedItem.Text != "Select Refund Reason Type")
                    {
                        UpdateandSaveOrderstatus();
                    }
                    else
                    {
                        lblMsg.Text = "Please Select Refund Reason Type";
                    }

                }
                else
                {
                    UpdateandSaveOrderstatus();
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method to Update and Save Delivery Status of an Order.
        /// </summary>
        private void UpdateandSaveOrderstatus()
        {
            string invoice = "";
            try
            {

                DataSet dsinvoice = new DataSet();
                dsinvoice = ProductDl.Ins.SelectInvoiceByOrderId(Request.QueryString["ord"]);
                if (dsinvoice.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow Invoice in dsinvoice.Tables[0].Rows)
                    {
                        invoice = Invoice["SNo"].ToString();
                    }

                }
                if (ddlOrderStatus.SelectedIndex != 0)
                {
                    var ds = OrderDL.Ins.GetCustomerOrderHistorybyOrderidAdmin(Request.QueryString["ord"]);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["OrderStatus"].ToString() != "Delivered")
                        {
                            OrderDL.Ins.UpdateOrderStatusbyOid(Request.QueryString["ord"],
                                                               ddlOrderStatus.SelectedItem.Text);


                            if (ds.Tables[0].Rows[0]["OrderStatus"].ToString().Trim() !=
                                ddlOrderStatus.SelectedItem.Text)
                            {
                                if (ddlOrderStatus.SelectedItem.Text == "Refund Issued" || ddlOrderStatus.SelectedItem.Text == "Partial Refund" || ddlOrderStatus.SelectedItem.Text == "Cancelled")
                                {

                                    OrderDL.Ins.UpdateForRefund(Request.QueryString["ord"], txtRecipientmsg.Text, ddlRefundReasonType.SelectedItem.Text);
                                    lblrefundType.Text = string.Empty;
                                }
                                if (ddlOrderStatus.SelectedItem.Text == "Refund to Wallet" && Session["AdminName"].ToString() == "admin")
                                {
                                    OrderDL.Ins.UpdateForWallet(Request.QueryString["ord"], txtRecipientmsg.Text, Convert.ToDecimal(txtWalletAmount.Text));
                                }
                                OrderDL.Ins.InsertOrderStatus(invoice, Request.QueryString["ord"],
                                                              Session["AdminName"].ToString(),
                                                              ddlOrderStatus.SelectedItem.Text, txtRemarks.Text,
                                                              txtFirstName.Text, txtRecipientmsg.Text, txtDeliveryDate.Text);

                                if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                                {
                                    int Tempid = 7;
                                    string body = "";
                                    string smsbody = "";
                                    DataSet dsEmailTemplate = new DataSet();
                                    dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);

                                    if (dsEmailTemplate.Tables[0].Rows.Count > 0)
                                    {
                                        body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                                        body = body.Replace("CUSTOMERNAME", "" + txtFirstName.Text + "");
                                        body = body.Replace("ORDERNUMBER", "" + lblOrderId.Text + "");
                                    }
                                    MailMessage mailMsg = new MailMessage();
                                    mailMsg.To.Add(new MailAddress(ds.Tables[0].Rows[0]["CustomerEmail"].ToString()));
                                    mailMsg.From = new MailAddress("noreply@countryoven.com");
                                    mailMsg.Subject = dsEmailTemplate.Tables[0].Rows[0]["Subject"].ToString(); ;

                                    mailMsg.Body = body;
                                    mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
                                    SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
                                    //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
                                    System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("giftagift", "44cyberoam");

                                    smtpClient.Credentials = credentials;
                                    smtpClient.Send(mailMsg);


                                    //order delivered sms for customers
                                    if (ds.Tables[0].Rows[0]["CustomerPhone"].ToString() != "" && ds.Tables[0].Rows[0]["CustomerCountry"].ToString() != "")
                                    {
                                        if (ds.Tables[0].Rows[0]["CustomerCountry"].ToString() == "India")
                                        {

                                            string phonenumber = ds.Tables[0].Rows[0]["CustomerPhone"].ToString();       //customer phone number
                                            string Invoicenumber = ds.Tables[0].Rows[0]["SNo"].ToString();              //customer order number  


                                            DataSet dscontent = new DataSet();
                                            dscontent = ProjectDL.OrderDL.Ins.Getsmscontent(3, ds.Tables[0].Rows[0]["SNo"].ToString());

                                            smsbody = dscontent.Tables[0].Rows[0]["Smsbody"].ToString();

                                            smsbody = smsbody.Replace("INVOICENO", "" + Invoicenumber + "");

                                            SMSCAPI obj = new SMSCAPI();
                                            string strPostResponse;
                                            string username = ConfigurationManager.AppSettings["Username"].ToString();
                                            string password = ConfigurationManager.AppSettings["Password"].ToString();

                                            strPostResponse = obj.SendSMS(username, password, phonenumber, smsbody);
                                            Response.Write("Server Response " + strPostResponse);


                                        }
                                    }
                                }
                                CloseWindow();
                            }
                            else
                            {
#pragma warning disable 612,618
                                Page.RegisterStartupScript("Orderstatuss",
#pragma warning restore 612,618
 "<script>alert('all ready orderStatus exists is" +
                                                           ddlOrderStatus.SelectedItem.Text + "');</script>");
                            }
                        }
                        else
                        {
                            CloseWindow();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Updates and Saves Order Delivery Status when Button Clicked.
        /// </summary>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlRefundReasonType.Visible == true)
            {
                if (ddlRefundReasonType.SelectedItem.Text != "Select Refund Reason Type")
                {
                    UpdateandSaveOrderstatus();
                    ClearAll();
                    lblMsg.Text = "Successfully Sent";
                }
                else
                {
                    lblMsg.Text = "Please Select Refund Reason Type";
                    lblrefundType.Text = "Please Select Refund Reason Type";
                }

            }
            else
            {
                UpdateandSaveOrderstatus();
                ClearAll();
                lblMsg.Text = "Successfully Sent";
            }

        }

        /// <summary>
        /// Button to clear all the feilds when clicked.
        /// </summary>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        /// <summary>
        /// Method to Clear all the Feilds
        /// </summary>
        public void ClearAll()
        {
            ddlOrderStatus.SelectedIndex = 0;
            txtDeliveryDate.Text = txtRecipientmsg.Text = txtFirstName.Text = txtRemarks.Text = "";
        }
    }
}