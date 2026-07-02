using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;


namespace CODashboard
{
    public partial class Searchbymenu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomerDetails();
            }
        }


        private void BindCustomerDetails()
        {
            try
            {
                var dsDetails = DashboardDL.Ins.GetDetailsbysearchmenu(Convert.ToInt32(Session["SearchValue"].ToString()), Session["SearchText"].ToString());
                if (dsDetails.Tables[0].Rows.Count > 0)
                {
                    GVDetails.DataSource = dsDetails;
                    GVDetails.DataBind();
                    foreach (GridViewRow row in GVDetails.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblStar = (Label)(row.Cells[5].FindControl("lblStar"));
                        var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                        var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 100)
                            {
                                lblStar.Visible = true;
                            }
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                            {
                                lblOrderHistory.Text = "New";
                            }
                            else
                            {
                                lblOrderHistory.Text = "R-" + (dsCustCount.Tables[0].Rows[0]["custcount"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    dsDetails.Tables[0].Rows.Add(dsDetails.Tables[0].NewRow());
                    GVDetails.DataSource = dsDetails;
                    GVDetails.DataBind();
                    var colCount = GVDetails.Rows[0].Cells.Count;
                    GVDetails.Rows[0].Cells.Clear();
                    GVDetails.Rows[0].Cells.Add(new TableCell());
                    GVDetails.Rows[0].Cells[0].ColumnSpan = colCount;
                    GVDetails.Rows[0].Cells[0].Text = "No Records Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void GvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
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