using ProjectDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class CashOnDelivery : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GetallAssociates();
            Response.AppendHeader("Refresh", "300");
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 28 &&
                        Session["PermissionString"].ToString().Substring(28 - 1, 1) == "1")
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
                            BindOrders();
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


        private void BindOrders()
        {
            try
            {

                var dsOrders = OrderDL.Ins.CashOnDeliveryCustomers(txtStartDate.Text, txtEndDate.Text);

                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvUnOrder.DataSource = dsOrders.Tables[0];
                    GvUnOrder.DataBind();
                    lbltotalorders.Text = dsOrders.Tables[0].Rows.Count.ToString();
                    foreach (GridViewRow row in GvUnOrder.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[3].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[3].FindControl("lblOrderHistory"));
                        DataSet dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 0)
                            {
                                lblOrderHistory.Text = "New Customer";
                            }
                            else
                            {
                                lblOrderHistory.Text = "R-" + (dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) + " Customer";
                            }
                        }
                    }

                }
                else
                {
                    lbltotalorders.Text = dsOrders.Tables[0].Rows.Count.ToString();
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvUnOrder.DataSource = dsOrders.Tables[0];
                    GvUnOrder.DataBind();
                    var colCount = GvUnOrder.Rows[0].Cells.Count;
                    GvUnOrder.Rows[0].Cells.Clear();
                    GvUnOrder.Rows[0].Cells.Add(new TableCell());
                    GvUnOrder.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvUnOrder.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            BindOrders();
            lblMsg.Visible = false;

        }


        protected void GvUnOrder_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "ViewOrder")
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("OpenOrderform",
#pragma warning restore 612,618
 "<script>window.open('../Cust_Un_Orderdetails.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                }

                BindOrders();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void lnkEdit_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lnk = (LinkButton)sender;
                for (int i = 0; i < GvUnOrder.Rows.Count; i++)
                {
                    LinkButton lnkUpdate = (LinkButton)GvUnOrder.Rows[i].FindControl("lnkEdit");
                    TextBox txtReason = (TextBox)GvUnOrder.Rows[i].FindControl("txtReason");
                    LinkButton lnkOrderNo = (LinkButton)GvUnOrder.Rows[i].FindControl("lnkOrderNo");
                    if (txtReason.Text != string.Empty)
                    {
                        if (lnk.UniqueID == lnkUpdate.UniqueID)
                        {
                            string sno = lnkOrderNo.Text;
                            string reason = txtReason.Text;

                            String CODTransactionID = "CODTXN" + sno;

                            OrderDL.Ins.UpdateCODCustomerTXNID(Convert.ToInt32(sno), reason, Session["userName"].ToString(), CODTransactionID);
                        }

                    }
                }
                lblMsg.Visible = true;
                lblMsg.Text = "CashOn Delivery Confirmed ";

                BindOrders();
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void LinkCancel_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lnk = (LinkButton)sender;
                for (int i = 0; i < GvUnOrder.Rows.Count; i++)
                {
                    LinkButton lnkUpdate = (LinkButton)GvUnOrder.Rows[i].FindControl("lnkEdit");
                    TextBox txtReason = (TextBox)GvUnOrder.Rows[i].FindControl("txtReason");
                    LinkButton lnkOrderNo = (LinkButton)GvUnOrder.Rows[i].FindControl("lnkOrderNo");
                    if (txtReason.Text != string.Empty)
                    {
                        string sno = lnkOrderNo.Text;
                        string reason = txtReason.Text;
                        OrderDL.Ins.UpdateCODCustomerTXNID(Convert.ToInt32(sno), reason, Session["userName"].ToString(), "CODCancelled");

                    }
                }
                lblMsg.Visible = true;
                lblMsg.Text = "Customer Transaction Cancelled";

                BindOrders();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}