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
    public partial class ReadyforDelivery : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 3 &&
                        Session["PermissionString"].ToString().Substring(3 - 1, 1) == "1")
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

                            BindReadyForDeliveryOrders();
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


        private void BindReadyForDeliveryOrders()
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
                var dsCurrentDayOrders = DashboardDL.Ins.GetReadyForDeliveryOrdersbyDates(txtStartDate.Text, txtEndDate.Text, associate);

                if (dsCurrentDayOrders.Tables[0].Rows.Count > 0)
                {
                    GvCurrentOrders.DataSource = dsCurrentDayOrders;
                    GvCurrentOrders.DataBind();

                    lbltotalorders.Text = dsCurrentDayOrders.Tables[0].Rows.Count.ToString();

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
                    lbltotalorders.Text = dsCurrentDayOrders.Tables[0].Rows.Count.ToString();
                    dsCurrentDayOrders.Tables[0].Rows.Add(dsCurrentDayOrders.Tables[0].NewRow());
                    GvCurrentOrders.DataSource = dsCurrentDayOrders;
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
                    BindReadyForDeliveryOrders();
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
                    BindReadyForDeliveryOrders();
                }
                else
                {
                    Session["DropdownCity"] = ddlcities.SelectedItem;
                    BindReadyForDeliveryOrders();
                }
            }
            else
            {
                BindReadyForDeliveryOrders();
            }
        }
    }
}