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
	public partial class DeliveryPersonUpdateOrderStatus : System.Web.UI.Page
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
                var list1 = new ListItem("Select DeliveryStatus", "0");
                var list2 = new ListItem("Delivered", "1");
               var list3 = new ListItem("Partial Delivery", "2");
               var list4 = new ListItem("Customer rejected", "3");

                ddlOrderStatus.Items.Add(list1);
                ddlOrderStatus.Items.Add(list2);
               ddlOrderStatus.Items.Add(list3);
               ddlOrderStatus.Items.Add(list4);
               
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
                var ds = ProjectDL.DeliveryPersonDl.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["oi"]);
                if (ds.Tables[0].Rows.Count <= 0) return;
                lblOrderId.Text = ds.Tables[0].Rows[0]["OrderID"].ToString();
                lblOrderstatus.Text = ds.Tables[0].Rows[0]["OrderStatus"].ToString();
                txtFirstName.Text = ds.Tables[0].Rows[0]["RecipientFirstName"].ToString() + " " + ds.Tables[0].Rows[0]["RecipientLastName"].ToString();
                //txtDeliveryDate.Text = ds.Tables[0].Rows[0]["DeliveryDate"].ToString();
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
                Response.Redirect("ManageDeliveryPerson.aspx", false);

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void SaveOrderStatus()
        {
            try
            {
                var dsorstatus = ProjectDL.DeliveryPersonDl.Ins.GetCustomerOrderHistorybyOrderid(Request.QueryString["oi"]);
                if (ddlOrderStatus.SelectedIndex != 0)
                {
                   
                    if (lblOrderstatus.Text.Trim() != ddlOrderStatus.SelectedItem.Text)
                    {
                        ProjectDL.DeliveryPersonDl.Ins.DeliveryUpdateOrderStatusbyOid(lblOrderId.Text, Session["AdminName"].ToString(), ddlOrderStatus.SelectedItem.Text,txtFirstName.Text,txtRecipientmsg.Text);


                        if (dsorstatus.Tables[0].Rows[0]["OrderStatus"].ToString() != ddlOrderStatus.SelectedItem.Text)
                        {
                           
                        }
                        if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                        {

                           int Tempid = 7;
                            string body = "";
                            DataSet dsEmailTemplate = new DataSet();
                            dsEmailTemplate = DeliveryPersonDl.Ins.SearchEmailTemplate(Tempid);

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
             

                    }
                                   }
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
                Response.Write("<script>parent.close_window();</script>");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

    }
}