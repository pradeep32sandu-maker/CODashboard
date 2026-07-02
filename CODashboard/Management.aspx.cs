using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Globalization;
using ProjectDL;


namespace CODashboard
{
    public partial class Management : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 2 &&
                        Session["PermissionString"].ToString().Substring(2 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {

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

                            ReceivedOrders();
                            rdoRecivedDate.Checked = true;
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
        private void ReceivedOrders()
        {
            try
            {
                var dsgagrecived = DashboardDL.Ins.GetrecOrders(txtStartDate.Text, txtEndDate.Text);
                dsgagrecived.Tables[0].Columns.Add("Site", typeof(string));
                for (int i = 0; i <= dsgagrecived.Tables[0].Rows.Count - 1; i++)
                {
                        int sum = 0;
                        double amount = 0;
                        dsgagrecived.Tables[0].Rows[i]["Site"] = "CountryOven";
                     sum = Convert.ToInt32(dsgagrecived.Tables[0].Compute("SUM(Orders)", string.Empty));
                     amount = Convert.ToDouble(dsgagrecived.Tables[0].Compute("SUM(Totalamount)", string.Empty));
                     lbltotal.Visible = true;
                     lblorders.Text = sum.ToString(CultureInfo.InvariantCulture);
                     ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                    lblMsg.Visible = true;
                    lblMsg.Text = "NOTE: Excluding Wallet Amount";
                }

                dsgagrecived.Tables[0].DefaultView.Sort = "AssociateName";

                GVOrders.Visible = true;
                GVOrders.DataSource = dsgagrecived.Tables[0].DefaultView;
                GVOrders.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {

            if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
            {
                if (rdoDeliveryDate.Checked)
                {
                    Session["StartDate1"] = txtStartDate.Text;
                    Session["EndDate1"] = txtEndDate.Text;
                    Session["Searchmethod"] = rdoDeliveryDate.Text;
                    BindOrders();
                }
                else if (rdoRecivedDate.Checked)
                {
                    Session["StartDate1"] = txtStartDate.Text;
                    Session["EndDate1"] = txtEndDate.Text;
                    Session["Searchmethod"] = rdoRecivedDate.Text;
                    ReceivedOrders();
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
            }

        }

        private void BindOrders()
        {
            try
            {
                var dscoDeliveryorders = DashboardDL.Ins.GetrecOrders(txtStartDate.Text, txtEndDate.Text);
                dscoDeliveryorders.Tables[2].Columns.Add("Site", typeof(string));
                for (int i = 0; i <= dscoDeliveryorders.Tables[2].Rows.Count - 1; i++)
                {
                    double sum = 0;
                    double amount = 0;
                    dscoDeliveryorders.Tables[2].Rows[i]["Site"] = "CountryOven";
                    sum = Convert.ToInt32(dscoDeliveryorders.Tables[2].Compute("SUM(Orders)", string.Empty));
                    amount = Convert.ToInt32(dscoDeliveryorders.Tables[2].Compute("SUM(Totalamount)", string.Empty));
                    lbltotal.Visible = true;
                    lblorders.Text = sum.ToString(CultureInfo.InvariantCulture);
                    ttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                }

                dscoDeliveryorders.Tables[2].DefaultView.Sort = "AssociateName";

                GVOrders.Visible = true;
                GVOrders.DataSource = dscoDeliveryorders.Tables[2].DefaultView;
                GVOrders.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}