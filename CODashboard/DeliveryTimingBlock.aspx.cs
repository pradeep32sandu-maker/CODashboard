using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Net.Mail;
using System.Xml.Linq;
using System.IO;
using System.Configuration;
using System.Net.Mime;
using System.Linq;

namespace CODashboard
{
    public partial class DeliveryTimingBlock : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 17 &&
                         Session["PermissionString"].ToString().Substring(17 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            btnUpdateDate.Visible = false;
                            gvTimingDelivery.Visible = false;
                            lblHeaderName.Visible = false;
                            lblCityName.Visible = false;
                            lblcityNames.Visible = false;
                            txtStartDate.Visible = false;
                            txtReason.Visible = false;
                            lblfromdate.Visible = false;
                            imgStartDate.Visible = false;
                            lblReason.Visible = false;
                            btnAddDate.Visible = false;
                            btnUpdateDate.Visible = false;
                            btnReset.Visible = false;
                            BindSameDayDelivery();
                            //BindTimingDelivery();
                            //BindStopDelivery();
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

        protected void GvSameDayTime_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    // lblPlace1.Text = string.Empty;
                    DdlTime.SelectedItem.Text = "Choose Block Time";
                    txtBlockReason.Text = string.Empty;
                    lblPlace1.Visible = true;
                    DdlTime.Visible = true;
                    btnUpdateTime.Visible = true;
                    txtBlockReason.Visible = true;
                    lblPlace.Visible = true;
                    lblRemarks.Visible = true;
                    lblReasonName.Visible = true;
                    btnUpdateTime.Visible = true;
                    lblMsg.Visible = false;
                    txtBlockReason.Visible = true;


                    ViewState["CityId"] = Convert.ToInt32(e.CommandArgument.ToString());

                    ds = OrderDL.Ins.GetSameDaytiming();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");


                    foreach (var r in dr)
                    {

                        lblPlace1.Text = r["CityName"].ToString();
                        //DdlTime.SelectedItem.Text=r["Time12hours"].ToString();

                    }
                    btnUpdateTime.Text = "Update Time";

                }
                if (e.CommandName == "TimingOption")
                {
                    ds = OrderDL.Ins.GetSameDaytiming();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Deliverytime"].ToString()) == 1)
                        {
                            const int deliverytime = 0;
                            AdminDL.Ins.UpdateDeliverytime(Convert.ToInt32(e.CommandArgument.ToString()), deliverytime);
                        }
                        else
                        {
                            const int deliverytime = 1;
                            AdminDL.Ins.UpdateDeliverytime(Convert.ToInt32(e.CommandArgument.ToString()), deliverytime);
                        }
                    }


                }
                if (e.CommandName == "Midnight")
                {
                    ds = AdminDL.Ins.SelectAllCities();
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToBoolean(r["Midnight"]))
                        {
                            const int midnight = 0;
                            AdminDL.Ins.UpdateMidnightStatusbycityid(Convert.ToInt32(e.CommandArgument.ToString()), midnight);
                        }
                        else
                        {
                            const int midnight = 1;
                            AdminDL.Ins.UpdateMidnightStatusbycityid(Convert.ToInt32(e.CommandArgument.ToString()), midnight);
                        }
                        BindSameDayDelivery();
                    }
                }
                if (e.CommandName == "EditRowForTimingBlock")
                {

                    ds = OrderDL.Ins.GetSameDaytiming();
                    gvTimingDelivery.Visible = true;
                    txtBlockReason.Text = string.Empty;
                    txtBlockReason.Visible = false;
                    lblHeaderName.Visible = true;
                    lblCityName.Visible = true;
                    lblcityNames.Visible = true;
                    txtStartDate.Visible = true;
                    lblfromdate.Visible = true;
                    imgStartDate.Visible = true;
                    lblReason.Visible = true;
                    btnAddDate.Visible = true;
                    // btnUpdateDate.Visible = true;
                    btnReset.Visible = true;
                    txtReason.Visible = true;

                    lblHeaderName.Text = "Timing Delivery Block Date List";
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");

                    foreach (var r in dr)
                    {
                        lblcityNames.Text = r["CityName"].ToString();
                    }

                    BindTimingDelivery();

                }
                if (e.CommandName == "StopDeliveryDates")
                {
                    ds = OrderDL.Ins.GetSameDaytiming();
                    gvTimingDelivery.Visible = true;
                    txtBlockReason.Text = string.Empty;
                    lblHeaderName.Visible = true;
                    lblCityName.Visible = true;
                    lblcityNames.Visible = true;
                    txtStartDate.Visible = true;
                    lblfromdate.Visible = true;
                    imgStartDate.Visible = true;
                    lblReason.Visible = true;
                    btnAddDate.Visible = true;
                    // btnUpdateDate.Visible = true;
                    btnReset.Visible = true;
                    txtReason.Visible = true;
                    txtBlockReason.Visible = false;
                    lblHeaderName.Text = "Stop Delivery Date List";
                    var dr = ds.Tables[0].Select("CityId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        lblcityNames.Text = r["CityName"].ToString();
                    }

                    BindStopDelivery();


                }

            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdateTime_Click(object sender, EventArgs e)
        {

            try
            {
                if (btnUpdateTime.Text == "Update Time")
                {


                    lblMsg.Text = "";
                    OrderDL.Ins.UpdateSameDayTiming(Convert.ToInt32(ViewState["CityId"].ToString()), DdlTime.SelectedValue.ToString(), Session["userName"].ToString(), DdlTime.SelectedItem.Text);
                    lblMsg.Text = "Same Day Delivery Block After " + DdlTime.SelectedItem.Text + " for " + lblPlace1.Text;
                    lblMsg.Visible = true;
                    OrderDL.Ins.InsertintoSamedayBlock(lblPlace1.Text, DdlTime.SelectedItem.Text, Session["userName"].ToString(), txtBlockReason.Text);
                    BindSameDayDelivery();
                    lblPlace1.Visible = true;
                    DdlTime.Visible = true;
                    btnUpdateTime.Visible = true;
                    txtBlockReason.Visible = true;
                    lblPlace.Visible = true;
                    lblRemarks.Visible = true;
                    lblReasonName.Visible = true;




                }

                if (lblPlace1.Text == "Hyderabad")
                {
                    SendMailToManagement();
                }

                lblPlace1.Text = string.Empty;
                //DdlTime.SelectedItem.Text = string.Empty;
                txtBlockReason.Text = string.Empty;
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        private void BindSameDayDelivery()
        {
            try
            {

                var dsSameDayTime = OrderDL.Ins.GetSameDaytiming();
                if (dsSameDayTime.Tables[0].Rows.Count > 0)
                {
                    GvSameDayTime.DataSource = dsSameDayTime;
                    GvSameDayTime.DataBind();
                }
                else
                {
                    dsSameDayTime.Tables[0].Rows.Add(dsSameDayTime.Tables[0].NewRow());
                    GvSameDayTime.DataSource = dsSameDayTime;
                    GvSameDayTime.DataBind();
                    var colCount = GvSameDayTime.Rows[0].Cells.Count;
                    GvSameDayTime.Rows[0].Cells.Clear();
                    GvSameDayTime.Rows[0].Cells.Add(new TableCell());
                    GvSameDayTime.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvSameDayTime.Rows[0].Cells[0].Text = "No Data Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindTimingDelivery()
        {
            try
            {

                var dsTimingDelivery = OrderDL.Ins.GetTimingDeliveryExclusionDates();
                if (dsTimingDelivery.Tables[0].Rows.Count > 0)
                {
                    gvTimingDelivery.DataSource = dsTimingDelivery;
                    gvTimingDelivery.DataBind();
                }
                else
                {
                    dsTimingDelivery.Tables[0].Rows.Add(dsTimingDelivery.Tables[0].NewRow());
                    gvTimingDelivery.DataSource = dsTimingDelivery;
                    gvTimingDelivery.DataBind();
                    var colCount = gvTimingDelivery.Rows[0].Cells.Count;
                    gvTimingDelivery.Rows[0].Cells.Clear();
                    gvTimingDelivery.Rows[0].Cells.Add(new TableCell());
                    gvTimingDelivery.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvTimingDelivery.Rows[0].Cells[0].Text = "No Data Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindStopDelivery()
        {
            try
            {

                var dsTimingDelivery = OrderDL.Ins.GetStopDeliveryExclusiveDates();
                if (dsTimingDelivery.Tables[0].Rows.Count > 0)
                {
                    gvTimingDelivery.DataSource = dsTimingDelivery;
                    gvTimingDelivery.DataBind();
                }
                else
                {
                    dsTimingDelivery.Tables[0].Rows.Add(dsTimingDelivery.Tables[0].NewRow());
                    gvTimingDelivery.DataSource = dsTimingDelivery;
                    gvTimingDelivery.DataBind();
                    var colCount = gvTimingDelivery.Rows[0].Cells.Count;
                    gvTimingDelivery.Rows[0].Cells.Clear();
                    gvTimingDelivery.Rows[0].Cells.Add(new TableCell());
                    gvTimingDelivery.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvTimingDelivery.Rows[0].Cells[0].Text = "No Data Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        protected void btnAddDate_Click(object sender, EventArgs e)
        {
            Session["Date"] = txtStartDate.Text;



            try
            {
                if (lblHeaderName.Text == "Stop Delivery Date List")
                {
                    lblMsg1.Text = "";

                    OrderDL.Ins.InsertintoStopDeliveryExclusiveDates(lblcityNames.Text, Session["Date"].ToString(), Session["userName"].ToString(), txtReason.Text);
                    BindStopDelivery();
                    lblMsg1.Text = "Date " + txtStartDate.Text + " Added for Stop Delivery to "+ lblcityNames.Text;
                }
                else
                {
                    OrderDL.Ins.AddTimingDeliveryBlock(lblcityNames.Text, Session["Date"].ToString(), txtReason.Text, Session["userName"].ToString());
                    BindTimingDelivery();
                    lblMsg1.Text = "Date " + txtStartDate.Text + " Added for Stop Showing Timing Delivery Options to " + lblcityNames.Text;
                }

                txtReason.Text = string.Empty;
                txtStartDate.Text = string.Empty;
                lblMsg1.Visible = true;
                lblcityNames.Text = string.Empty;
                txtStartDate.Focus();
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }


        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("DeliveryTimingBlock.aspx");
            try
            {
                lblcityNames.Text = string.Empty;
                txtStartDate.Text = string.Empty;
                txtReason.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvTimingDelivery_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    btnReset.Visible = true;
                    btnUpdateDate.Visible = true;
                    btnAddDate.Visible = false;
                    lblMsg1.Visible = false;
                    ViewState["SNo"] = Convert.ToInt32(e.CommandArgument.ToString());

                    if (lblHeaderName.Text == "Stop Delivery Date List")
                    {
                        ds = OrderDL.Ins.GetStopDeliveryExclusiveDates();
                        var dr = ds.Tables[0].Select("SNo='" + e.CommandArgument + "'");
                        foreach (var r in dr)
                        {
                            lblcityNames.Text = r["CityName"].ToString();
                            txtStartDate.Text = Convert.ToDateTime(r["Date"]).ToString("dd-MMM-yyyy");
                            txtReason.Text = r["Reason"].ToString();
                        }
                        btnUpdateDate.Text = "Update Date";
                        BindStopDelivery();
                    }
                    else
                    {
                        ds = OrderDL.Ins.GetTimingDeliveryExclusionDates();
                        var dr = ds.Tables[0].Select("SNo='" + e.CommandArgument + "'");
                        foreach (var r in dr)
                        {
                            lblcityNames.Text = r["CityName"].ToString();
                            txtStartDate.Text = Convert.ToDateTime(r["Date"]).ToString("dd-MMM-yyyy");
                            txtReason.Text = r["Reason"].ToString();
                        }
                        btnUpdateDate.Text = "Update Date";
                        BindTimingDelivery();
                    }

                }

                if (e.CommandName == "DeleteRow")
                {
                    if (lblHeaderName.Text == "Stop Delivery Date List")
                    {
                        lblMsg1.Text = "";
                        var Sno = Convert.ToInt32(e.CommandArgument.ToString());
                        ViewState["Sno"] = Sno.ToString(CultureInfo.InvariantCulture);
                        OrderDL.Ins.DeleteStopDeliveryExclusionDates(Sno);
                        BindStopDelivery();
                        lblMsg1.Text = txtStartDate.Text + " Deleted Successfully";
                        lblMsg1.Visible = true;
                    }
                    else
                    {
                        lblMsg1.Text = "";
                        var Sno = Convert.ToInt32(e.CommandArgument.ToString());
                        ViewState["Sno"] = Sno.ToString(CultureInfo.InvariantCulture);
                        OrderDL.Ins.DeleteTimingDeliveryExclusionDates(Sno);
                        BindTimingDelivery();
                        lblMsg1.Text = txtStartDate.Text + " Deleted Successfully";
                        lblMsg1.Visible = true;
                    }
                }




            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdateDate_Click(object sender, EventArgs e)
        {

            try
            {
                if (btnUpdateDate.Text == "Update Date")
                {

                    if (lblHeaderName.Text == "Stop Delivery Date List")
                    {
                        lblMsg1.Text = "";
                        OrderDL.Ins.UpdateStopDeliveryTiming(Convert.ToInt32(ViewState["SNo"].ToString()), txtStartDate.Text, Session["userName"].ToString(), txtReason.Text);
                        lblMsg1.Text = txtStartDate.Text + " Date Added for Stop Delivery  ";
                        lblMsg1.Visible = true;
                        btnUpdateDate.Visible = true;
                        btnReset.Visible = true;
                        BindStopDelivery();
                    }
                    else
                    {
                        lblMsg1.Text = "";
                        OrderDL.Ins.UpdateTimingDeliveryDate(Convert.ToInt32(ViewState["SNo"].ToString()), txtStartDate.Text, txtReason.Text, Session["userName"].ToString());
                        lblMsg1.Text = txtStartDate.Text + " Date Added for Stop Timing Delivery Options ";
                        lblMsg1.Visible = true;
                        btnUpdateDate.Visible = true;
                        btnReset.Visible = true;
                        BindTimingDelivery();

                    }
                    lblcityNames.Text = string.Empty;
                    txtReason.Text = string.Empty;
                    txtStartDate.Text = string.Empty;

                }


            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        public void SendMailToManagement()
        {

            var date = DateTime.Now;
            string dt = (date.ToString("dd/MM/yyyy"));
            DataSet dsBlockDetails = new DataSet();
            dsBlockDetails = ProjectDL.OrderDL.Ins.GetSamedayBlock();
            string body = string.Empty;
            int Tempid = 17;
            DataSet dsEmailTemplate = new DataSet();
            dsEmailTemplate = ProjectDL.CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
            {
                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                body = body.Replace("REASON", "" + txtBlockReason.Text + "");
                body = body.Replace("CITY", "" + lblPlace1.Text + "");
                body = body.Replace("TIME", "" + DdlTime.SelectedItem.Text + "");
                body = body.Replace("DATE", "" + dt + "");
            }
            MailMessage mailMsg = new MailMessage();
            mailMsg.To.Add(new MailAddress("sunil@countryoven.com"));
            mailMsg.CC.Add(new MailAddress("Anisha@countryoven.com"));
            mailMsg.CC.Add(new MailAddress("contact@countryoven.com"));
            mailMsg.CC.Add(new MailAddress("lakshman.katika@niha.com "));
            mailMsg.CC.Add(new MailAddress("aman@countryoven.com"));
            //mailMsg.CC.Add(new MailAddress("venkat.k@niha.com"));
            //mailMsg.Bcc.Add(new MailAddress("anirudhyamaity@gmail.com"));



            // mailMsg.Bcc.Add(new MailAddress("contact@countryoven.com"));
            mailMsg.From = new MailAddress("SameDayBlock@countryoven.com");

            mailMsg.Subject = dsEmailTemplate.Tables[0].Rows[0]["Subject"].ToString();
            mailMsg.Body = body;
            mailMsg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html));
            SmtpClient smtpClient = new SmtpClient("smtp.sendgrid.net", Convert.ToInt32(587));
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("countryoven", "44cyberroam");
            smtpClient.Credentials = credentials;
            smtpClient.Send(mailMsg);

            sendMessageToManagement(dt);

        }
        public void sendMessageToManagement(string dt)
        {

            string smsbody = string.Empty;

            DataSet dscontent = new DataSet();
            dscontent = ProjectDL.OrderDL.Ins.GetSamedayBlocksmscontent(6);
            if (dscontent.Tables[0].Rows.Count > 0)
            {
                string smscontent = dscontent.Tables[0].Rows[0]["Smsbody"].ToString();
                smsbody = dscontent.Tables[0].Rows[0]["Smsbody"].ToString();

                smsbody = smsbody.Replace("CITY", "" + lblPlace1.Text + "");
                smsbody = smsbody.Replace("TIME", "" + DdlTime.SelectedItem.Text + "");
                smsbody = smsbody.Replace("DATE", "" + dt + "");

                SMSCAPI obj = new SMSCAPI();
                string strPostResponse;
                string username = ConfigurationManager.AppSettings["Username"].ToString();
                string password = ConfigurationManager.AppSettings["Password"].ToString();
                string MobileNumbers = "7207796696,9502584134,9160000934,9848155821,9848155830";
                string[] SplitmobileNumbers = MobileNumbers.Split(',');
                for (int i = 0; i < SplitmobileNumbers.Count(); i++)

                {

                    SplitmobileNumbers[i] = SplitmobileNumbers[i];
                    strPostResponse = obj.SendSMS(username, password, SplitmobileNumbers[i], smsbody);

                }

               
                //strPostResponse = obj.SendSMS(username, password, "8008220567", smsbody);
            }
        }

        protected void GvSameDayTime_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}