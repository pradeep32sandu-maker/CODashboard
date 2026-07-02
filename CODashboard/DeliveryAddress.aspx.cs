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

namespace CODashboard
{
    public partial class DeliveryAddress : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 26 &&
                                       Session["PermissionString"].ToString().Substring(26 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            if (Session["StartDate1"] != null && Session["EndDate1"] != null)
                            {
                                //txtStartDate.Text = Session["StartDate1"].ToString();
                                //txtEndDate.Text = Session["EndDate1"].ToString();
                            }
                            else
                            {
                                //txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                                //txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            }

                            if (Session["DropdownCity"] != null)
                            {
                                //ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                            }

                            //BindCurrentDayOrders();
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
        protected void btnSend_Click(object sender, EventArgs e)
        {
            Session["DeliveryDate"] = txtStartDate.Text;
#pragma warning disable 612,618
            Page.RegisterStartupScript("str",
#pragma warning restore 612,618
 "<script language='javascript'>window.open('DeliveryAddressfull.aspx');</script>");
        }
    }
}