using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Net.Mail;
using System.Net.Mime;
using System.Configuration;

namespace CODashboard
{
    public partial class ManageDeliveryPerson : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                    txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                    gvOrdersdelivered.Visible = true;
                    BindFutureOrders();
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblFutureOrders.Visible = false;
                lblTotalOrders.Visible = true;
                lblFutureOrders.Visible = true;
                gvOrdersdelivered.Visible = true;
                BindFutureOrders();


            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindFutureOrders()
        {
            try
            {
                var dsFutured = DeliveryPersonDl.Ins.getordersforDeliveryPerson(Session["userName"].ToString(), txtStartDate.Text, txtEndDate.Text);
                // lblCount.Text = dsFutured.Tables[0].Rows.Count + " Futureorders Found";
                if (dsFutured.Tables[0].Rows.Count > 0)
                {
                    gvOrdersdelivered.DataSource = dsFutured;
                    gvOrdersdelivered.DataBind();
                    lblTotalOrders.Text = dsFutured.Tables[0].Rows.Count.ToString();
                    foreach (GridViewRow row in gvOrdersdelivered.Rows)
                    {
                        var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                        var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                    }
                }
                else
                {
                    lblTotalOrders.Text = dsFutured.Tables[0].Rows.Count.ToString();
                    dsFutured.Tables[0].Rows.Add(dsFutured.Tables[0].NewRow());
                    gvOrdersdelivered.DataSource = dsFutured.Tables[0];
                    gvOrdersdelivered.DataBind();
                    var colCount = gvOrdersdelivered.Rows[0].Cells.Count;
                    gvOrdersdelivered.Rows[0].Cells.Clear();
                    gvOrdersdelivered.Rows[0].Cells.Add(new TableCell());
                    gvOrdersdelivered.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvOrdersdelivered.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindFutureOrdersByOrderId(string OrderNo)
        {
            try
            {
                var dsFutured = DeliveryPersonDl.Ins.getordersforDeliveryPersonByOrderID(Session["userName"].ToString(), OrderNo);
                // lblCount.Text = dsFutured.Tables[0].Rows.Count + " Futureorders Found";
                if (dsFutured.Tables[0].Rows.Count > 0)
                {
                    gvOrdersdelivered.DataSource = dsFutured;
                    gvOrdersdelivered.DataBind();
                    lblTotalOrders.Text = dsFutured.Tables[0].Rows.Count.ToString();
                    foreach (GridViewRow row in gvOrdersdelivered.Rows)
                    {
                        var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkSNo"));
                        var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField3"));
                        var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                       
                    }
                }
                else
                {
                    dsFutured.Tables[0].Rows.Add(dsFutured.Tables[0].NewRow());
                    gvOrdersdelivered.DataSource = dsFutured.Tables[0];
                    gvOrdersdelivered.DataBind();
                    var colCount = gvOrdersdelivered.Rows[0].Cells.Count;
                    gvOrdersdelivered.Rows[0].Cells.Clear();
                    gvOrdersdelivered.Rows[0].Cells.Add(new TableCell());
                    gvOrdersdelivered.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvOrdersdelivered.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSearchOrderNo_Click(object sender, EventArgs e)
        {
            if (txtOrderNo.Text == "")
            {
                lblMsg.Visible = true;
            }
            else
            {
                lblFutureOrders.Visible = false;
                lblTotalOrders.Visible = true;
                lblFutureOrders.Visible = true;
                gvOrdersdelivered.Visible = true;
                BindFutureOrdersByOrderId(txtOrderNo.Text);
            }
        }

        protected void gvOrdersdelivered_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewOrder")
                {
                    Page.RegisterStartupScript("Openform", "<script>window.open('../OrdersView.aspx?ord=" + e.CommandArgument + "')</script>");
                }
                if (e.CommandName == "OrderStatus")
                {
                    Page.RegisterStartupScript("Updateorder", "<script>window.open('../DeliveryPersonUpdateOrderStatus.aspx?oi=" + e.CommandArgument + "')</script>");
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