using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;

namespace CODashboard
{
    public partial class AssociatesPhotoCake : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    rdoRecivedDate.Checked = true;
                    if (Session["PermissionString"].ToString().Length >= 23 &&
                        Session["PermissionString"].ToString().Substring(23 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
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



        protected void btnSearchOrders_Click(object sender, EventArgs e)
        {
            try
            {

                if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
                {
                    if (rdoDeliveryDate.Checked)
                    {
                        BindPhotoCakeOrderbyDeliveryDate();
                    }
                    else if (rdoRecivedDate.Checked)
                    {
                        BindPhotoCakeOrderbyReceivedDate();
                    }


                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                  "<script language='javascript' type='text/javascript' >alert('Please Select Radio Button');</script>",
                                                                  false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindPhotoCakeOrderbyDeliveryDate()
        {
            try
            {
                var dsOrders = DashboardDL.Ins.GetPhotoCakeOrders(txtStartDate.Text, txtEndDate.Text, Convert.ToInt32(Session["AssociateId"].ToString()));
                if (dsOrders.Tables[1].Rows.Count > 0)
                {
                    GvOrders.DataSource = dsOrders.Tables[1];
                    GvOrders.DataBind();
                }
                else
                {
                    dsOrders.Tables[1].Rows.Add(dsOrders.Tables[1].NewRow());
                    GvOrders.DataSource = dsOrders.Tables[1];
                    GvOrders.DataBind();
                    GvOrders.Rows[0].Cells[0].Text = "No Order Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindPhotoCakeOrderbyReceivedDate()
        {
            try
            {
                var dsOrders = DashboardDL.Ins.GetPhotoCakeOrders(txtStartDate.Text, txtEndDate.Text, Convert.ToInt32(Session["AssociateId"].ToString()));
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvOrders.DataSource = dsOrders.Tables[0];
                    GvOrders.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvOrders.DataSource = dsOrders.Tables[0];
                    GvOrders.DataBind();
                    GvOrders.Rows[0].Cells[0].Text = "No Order Found.";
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