using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class UnorderCustomers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
                if (e.CommandName == "Editttt")
                {
                    lblMsg.Visible = false;
                    ViewState["SNo"] = Convert.ToInt32(e.CommandArgument.ToString());

                    ds = OrderDL.Ins.GetUnOrderCustomers(txtStartDate.Text, txtEndDate.Text);
                    var dr = ds.Tables[0].Select("SNo='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {

                    }
                }
                BindOrders();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        //public void ShowPopup(object sender, EventArgs e)
        //{
        //    var lnk = sender as LinkButton;
        //    if (lnk != null)
        //    {
        //        var row = (GridViewRow)lnk.NamingContainer;
        //        var lbtn = (LinkButton)row.FindControl("lnkOrderNo");

        //    }
        //    if (lnk != null) TextBox4.Text = lnk.Text;
        //    Button1_ModalPopupExtender.Show();
        //}

        //protected void btnAddRemarks_Click(object sender, EventArgs e)
        //{

        //    try
        //    {
        //        if (btnAddRemarks.Text == "Update Remarks" || btnAddRemarks.Text == "Add Remarks")
        //        {
        //            lblMsg.Text = "";
        //            OrderBL.Ins.UpdateUnOrderCustomerRemarks(Convert.ToInt32(ViewState["SNo"].ToString()), txtRemarks.Text, Session["userName"].ToString());
        //            txtRemarks.Text = string.Empty;
        //            lblMsg.Text = "Customer Remarks Updated Successfully";
        //            lblMsg.Visible = true;
        //            lblSLNo1.Text = string.Empty;

        //        }
        //        btnAddRemarks.Visible = false;
        //        BindOrders();

        //    }

        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }

        //}

        private void BindOrders()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetUnOrderCustomers(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvUnOrder.DataSource = dsOrders;
                    GvUnOrder.DataBind();
                    foreach (GridViewRow row in GvUnOrder.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblOrderHistory = (Label)(row.Cells[3].FindControl("lblOrderHistory"));
                        DataSet dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) == 0)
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
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvUnOrder.DataSource = dsOrders;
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
                            OrderDL.Ins.UpdateUnOrderCustomerRemarks(Convert.ToInt32(sno), reason, Session["userName"].ToString());
                        }


                    }
                }
                lblMsg.Visible = true;
                lblMsg.Text = "Customer Remarks Updated Successfully";

                BindOrders();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}