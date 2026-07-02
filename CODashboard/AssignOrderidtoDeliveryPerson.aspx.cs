using System;
using System.Data;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class AssignOrderidtoDeliveryPerson : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 31 &&
                        Session["PermissionString"].ToString().Substring(31 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            GetallAssociates();

                            if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                            {
                                txtStartDate.Text = Session["StartDate1"].ToString();
                                txtEndDate.Text = Session["EndDate1"].ToString();
                            }
                            else
                            {
                                txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                                txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            }

                            if (Session["DropdownCity"] != null)
                            {
                                ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                            }

                            BindDispatchedOrders();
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

        private void GetallAssociates()
        {
            try
            {
                DataSet dsAssociate = AdminDL.Ins.selectAllAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlcities.DataSource = dsAssociate;
                    ddlcities.DataTextField = "AssociateName";
                    ddlcities.DataValueField = "AssociateName";
                    ddlcities.DataBind();
                    ddlcities.Items.Insert(0, "All Associates");
                    if (Session["UserType"].ToString() == "Associate")
                    {
                        Session["DropdownCity"] = Session["Associate"];
                        ddlcities.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindDispatchedOrders()
        {
            try
            {
                string associate;

                if (Session["DropdownCity"] != "No Associate")
                {
                    associate = Session["DropdownCity"].ToString();
                }
                else
                {
                    associate = "0";
                }
                var dsDispatchedOrders = DashboardDL.Ins.GetDispatchedOrdersbyDates(txtStartDate.Text, txtEndDate.Text, associate);

                if (dsDispatchedOrders.Tables[0].Rows.Count > 0)
                {
                    GvCurrentOrders.DataSource = dsDispatchedOrders;
                    GvCurrentOrders.DataBind();

                    lbltotalorders.Text = dsDispatchedOrders.Tables[0].Rows.Count.ToString();

                    foreach (GridViewRow row in GvCurrentOrders.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                        var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                        var placeholdmessage = (PlaceHolder)(row.Cells[4].FindControl("placeholdmessage"));
                        var lnkOrderNo = (HiddenField)(row.Cells[1].FindControl("HiddenField1"));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                            {
                                lblOrderHistory.Text = "New";
                            }
                            else
                            {
                                lblOrderHistory.Text = "R-" + (dsCustCount.Tables[0].Rows[0]["custcount"].ToString());
                            }
                        }
                        var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkOrderNo.Value);
                        foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                        {
                            var lblprodid = new Label();
                            var lblpromsg = new Label();
                            lblprodid.Text = ordproduct["ProductId"] + " : " + "(" + ordproduct["Quantity"] + ")";
                            lblpromsg.Text = ordproduct["Message"].ToString();
                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblprodid);
                            placeholdmessage.Controls.Add(new LiteralControl("</br>"));
                            placeholdmessage.Controls.Add(lblpromsg);
                        }
                    }
                }
                else
                {
                    lbltotalorders.Text = dsDispatchedOrders.Tables[0].Rows.Count.ToString();
                    dsDispatchedOrders.Tables[0].Rows.Add(dsDispatchedOrders.Tables[0].NewRow());
                    GvCurrentOrders.DataSource = dsDispatchedOrders;
                    GvCurrentOrders.DataBind();
                    var colCount = GvCurrentOrders.Rows[0].Cells.Count;
                    GvCurrentOrders.Rows[0].Cells.Clear();
                    GvCurrentOrders.Rows[0].Cells.Add(new TableCell());
                    GvCurrentOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvCurrentOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void GvCurrentOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewOrder")
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("OpenOrderform",
#pragma warning restore 612,618
 "<script>window.open('../Cust_orderdetails.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                    BindDispatchedOrders();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void GvCurrentOrders_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                var dt = GvCurrentOrders.DataSource as DataTable;
                if (dt != null)
                {
                    var dataView = new DataView(dt);
                    dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection);

                    GvCurrentOrders.DataSource = dataView;
                    GvCurrentOrders.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private string ConvertSortDirectionToSql(SortDirection sortDirection)
        {
            string newSortDirection = String.Empty;

            switch (sortDirection)
            {
                case SortDirection.Ascending:
                    newSortDirection = "ASC";
                    break;

                case SortDirection.Descending:
                    newSortDirection = "DESC";
                    break;
            }

            return newSortDirection;
        }
        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            if (ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString())) != ddlcities.SelectedIndex)
            {
                if (ddlcities.SelectedIndex == 0)
                {
                    Session["DropdownCity"] = "No Associate";
                    BindDispatchedOrders();
                }
                else
                {
                    Session["DropdownCity"] = ddlcities.SelectedItem;
                    BindDispatchedOrders();
                }
            }
            else
            {
                BindDispatchedOrders();
            }
        }

        private void Binddlordstatus()
        {
            try
            {
                var llist1 = new ListItem("Select Delivery Status", "0");
                var list2 = new ListItem("Ready For Delivery", "1");
                var list3 = new ListItem("Dispatched", "2");
                var list4 = new ListItem("Delivered", "3");
                var list5 = new ListItem("__________________", "4");
                var list6 = new ListItem("Order on Hold", "5");
                var list7 = new ListItem("Refused by Recipient", "6");

                ddlOrderStatus.Items.Add(llist1);
                ddlOrderStatus.Items.Add(list2);
                ddlOrderStatus.Items.Add(list3);
                ddlOrderStatus.Items.Add(list4);
                ddlOrderStatus.Items.Add(list5);
                ddlOrderStatus.Items.Add(list6);
                ddlOrderStatus.Items.Add(list7);
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btndeliveredstatus_Click(object sender, EventArgs e)
        {
            try
            {
                var totalorderids = string.Empty;

                light.Visible = true;
                Binddlordstatus();
                BindDeliveryPerson();
                BindDispatchedOrders();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        protected void btnsendmail_Click(object sender, EventArgs e)
        {

            if (ddlOrderStatus.SelectedIndex != 0)
            {
                string orderidlist = txtorderid.Text.TrimEnd(',');
                var emaillist = OrderDL.Ins.GetEmailList(orderidlist);

                if (emaillist.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow ordemails in emaillist.Tables[0].Rows)
                    {

                        //order delivery mail for customer
                        string FirstName = ordemails["Customerfirstname"].ToString();
                        String OrderId = ordemails["orderid"].ToString();
                        string emailid = ordemails["customeremail"].ToString();

                        if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered" || ddlOrderStatus.SelectedItem.Text.ToLower() == "dispatched")
                        {
                            int Tempid = 0;
                            string body = "";
                            string smsbody = "";
                            DataSet dsEmailTemplate = new DataSet();
                            if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                            {

                                Tempid = 7;
                                dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
                                if (ddlDeliveryPerson.SelectedItem.Text.ToLower() == "others")
                                {
                                    DashboardDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text, txtDeliveryBoyName.Text);
                                }
                                else
                                {
                                    DashboardDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text, ddlDeliveryPerson.SelectedItem.Text);
                                }
                            }
                            else if (ddlOrderStatus.SelectedItem.Text.ToLower() == "dispatched")
                            {
                                Tempid = 28;

                                dsEmailTemplate = CustomerRegistrationDL.Ins.SearchEmailTemplate(Tempid);
                                if (ddlDeliveryPerson.SelectedItem.Text.ToLower() == "others")
                                {
                                    DashboardDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text, txtDeliveryBoyName.Text);
                                }
                                else
                                {
                                    DashboardDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text, ddlDeliveryPerson.SelectedItem.Text);
                                }
                            }
                            OrderDL.Ins.InsertOrderStatus(OrderId, OrderId, Session["AdminName"].ToString(), ddlOrderStatus.SelectedItem.Text, "", "", "", "");

                            if (dsEmailTemplate.Tables[0].Rows.Count > 0)
                            {
                                body = dsEmailTemplate.Tables[0].Rows[0]["Body"].ToString();
                                body = body.Replace("CUSTOMERNAME", "" + FirstName + "");
                                body = body.Replace("ORDERNUMBER", "" + OrderId + "");
                            }
                            MailMessage mailMsg = new MailMessage();
                            mailMsg.To.Add(new MailAddress(emailid));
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
                            if (ordemails["customerphone"].ToString() != "")
                            {
                                string phonenumber = ordemails["customerphone"].ToString();       //customer phone number
                                string Invoicenumber = ordemails["sno"].ToString();              //customer order number  
                                DataSet dscontent = new DataSet();
                                if (ddlOrderStatus.SelectedItem.Text.ToLower() == "delivered")
                                {
                                    dscontent = ProjectDL.OrderDL.Ins.Getsmscontent(3, emaillist.Tables[0].Rows[0]["SNo"].ToString());
                                }
                                else if (ddlOrderStatus.SelectedItem.Text.ToLower() == "dispatched")
                                {
                                    dscontent = ProjectDL.OrderDL.Ins.Getsmscontent(7, emaillist.Tables[0].Rows[0]["SNo"].ToString());
                                }

                                smsbody = dscontent.Tables[0].Rows[0]["Smsbody"].ToString();

                                smsbody = smsbody.Replace("INVOICENO", "" + Invoicenumber + "");

                                SMSCAPI obj = new SMSCAPI();
                                string strPostResponse;
                                string username = ConfigurationManager.AppSettings["Username"].ToString();
                                string password = ConfigurationManager.AppSettings["Password"].ToString();

                                strPostResponse = obj.SendSMS(username, password, phonenumber, smsbody);
                                //Response.Write("Server Response " + strPostResponse);
                            }
                        }

                        else
                        {
                            ProjectDL.DashboardDL.Ins.UpdateOrderStatusbyOid(OrderId, ddlOrderStatus.SelectedItem.Text, ddlDeliveryPerson.SelectedItem.Text);
                        }


                    }
                }
                else
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("asdssads", "<script>alert('NO orders found');</script>");
#pragma warning restore 612,618
                }
                lblmailsent.Text = emaillist.Tables[0].Rows.Count.ToString() + "  orders updated successfully";
                BindDispatchedOrders();
            }

            else
            {
#pragma warning disable 612,618
                Page.RegisterStartupScript("asdssads", "<script>alert('Select DeliveryStatus');</script>");
#pragma warning restore 612,618
            }


        }
        private void BindDeliveryPerson()
        {
            try
            {
                string empId = "";
                var dsEmpDetails = DashboardDL.Ins.getemployeedetails(empId);
                if (dsEmpDetails.Tables[1].Rows.Count <= 0) return;
                ddlDeliveryPerson.DataSource = dsEmpDetails.Tables[1];
                ddlDeliveryPerson.DataTextField = "EmpNickName";
                ddlDeliveryPerson.DataValueField = "Sno";
                ddlDeliveryPerson.DataBind();
                ddlDeliveryPerson.Items.Insert(0, "Select Delivery Person");
                ddlDeliveryPerson.Items.Insert(1, "Others");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlDeliveryPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlDeliveryPerson.SelectedItem.Text == "Others")
                {
                    trDeliveryPersonName.Visible = true;
                }
                else
                {
                    trDeliveryPersonName.Visible = false;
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