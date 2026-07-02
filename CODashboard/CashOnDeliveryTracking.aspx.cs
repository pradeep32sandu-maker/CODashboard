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
using System.IO;

namespace CODashboard
{
    public partial class CashOnDeliveryTracking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 9 &&
                        Session["PermissionString"].ToString().Substring(9 - 1, 1) == "1")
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

                            //if (Session["DropdownCity"] != null)
                            //{
                            //    ddlcities.SelectedIndex = ddlcities.Items.IndexOf(ddlcities.Items.FindByText(Session["DropdownCity"].ToString()));
                            //}

                            BindInstantOrders();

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

        private void BindInstantOrders()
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

                var dsMidnightOrders = DashboardDL.Ins.GetMidnightOrdersbyDates(txtStartDate.Text, txtEndDate.Text, associate);

                if (dsMidnightOrders.Tables[2].Rows.Count > 0)
                {
                    btnExcel.Visible = true;
                    GvCurrentOrders.DataSource = dsMidnightOrders.Tables[2];
                    GvCurrentOrders.DataBind();

                    lbltotalorders.Text = dsMidnightOrders.Tables[2].Rows.Count.ToString();
                    lblCODRevenue.Text = dsMidnightOrders.Tables[3].Rows[0]["revenue"].ToString();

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
                    lblCODRevenue.Text = dsMidnightOrders.Tables[3].Rows[0]["revenue"].ToString();
                    lbltotalorders.Text = dsMidnightOrders.Tables[2].Rows.Count.ToString();
                    dsMidnightOrders.Tables[2].Rows.Add(dsMidnightOrders.Tables[2].NewRow());
                    GvCurrentOrders.DataSource = dsMidnightOrders.Tables[2];
                    GvCurrentOrders.DataBind();
                    var colCount = GvCurrentOrders.Rows[0].Cells.Count;
                    GvCurrentOrders.Rows[0].Cells.Clear();
                    GvCurrentOrders.Rows[0].Cells.Add(new TableCell());
                    GvCurrentOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvCurrentOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
                ViewState["CurrentDayOrders"] = "Ordersview";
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
                    BindInstantOrders();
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
                    BindInstantOrders();
                }
                else
                {
                    Session["DropdownCity"] = ddlcities.SelectedItem;
                    BindInstantOrders();
                }
            }
            else
            {
                BindInstantOrders();
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            string associate;

            if (ddlcities.SelectedIndex == 0)
            {
                associate = "0";
            }
            else
            {
                associate = ddlcities.SelectedItem.Text;

            }



            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " CODOrders.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            ExportGridview.AllowPaging = false;
            var dsMidnightOrders = DashboardDL.Ins.GetMidnightOrdersbyDates(txtStartDate.Text, txtEndDate.Text, associate);
            if (dsMidnightOrders.Tables[2].Rows.Count > 0)
            {
                ExportGridview.DataSource = dsMidnightOrders.Tables[2];
                ExportGridview.DataBind();
                //GvCurrentOrders.Columns[0].Visible = false;
                foreach (GridViewRow row in ExportGridview.Rows)
                {
                    var placeholdgiftitemss = (PlaceHolder)(row.Cells[12].FindControl("placeholdgiftitemss"));
                    var lnkOrderNoo = (HiddenField)(row.Cells[0].FindControl("HiddenFieldd"));
                    var dsorderproducts = OrderDL.Ins.ShowOrderProducts(lnkOrderNoo.Value);
                    foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                    {
                        var lblprodid = new Label();
                        lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["ProductName"] + "-" + ordproduct["Quantity"] + "Qty" + ",";
                        placeholdgiftitemss.Controls.Add(new LiteralControl("</br>"));
                        placeholdgiftitemss.Controls.Add(lblprodid);
                    }
                }
            }
            //Change the Header Row back to white color
            ExportGridview.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < ExportGridview.HeaderRow.Cells.Count; i++)
            {

                ExportGridview.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                ExportGridview.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvCurrentOrders.Rows.Count; j++)
            {
                ExportGridview.Rows[j].Style.Add("background-color", "#FFFFFF");
                ExportGridview.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                ExportGridview.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            ExportGridview.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}