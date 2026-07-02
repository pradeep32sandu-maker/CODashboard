using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.IO;

namespace CODashboard
{
    public partial class Vendor_Main : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 25 &&
                        Session["PermissionString"].ToString().Substring(25 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            rdbtnRecivedOrders.Checked = true;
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
                lblCount.Visible = true;
                lblStartDate.Visible = true;
                lblEndDate.Visible = true;
                BindOrdersView();
                btnExcel.Visible = true;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// To Bind Vendor Orders based on Selected Dates
        /// </summary>
        private void BindOrdersView()
        {
            try
            {
                if (rdbtnRecivedOrders.Checked)
                {

                    var dsrecived = AdminDL.Ins.GetOrderbyBrands(txtStartDate.Text, txtEndDate.Text,
                                                                      Session["Username"].ToString());
                    lblCount.Text = dsrecived.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture) + " Orders Found On ";
                    lblStartDate.Text = txtStartDate.Text.ToString() + " to ";
                    lblEndDate.Text = txtEndDate.Text;
                    if (dsrecived.Tables[0].Rows.Count > 0)
                    {
                        GvOrders.DataSource = dsrecived;
                        GvOrders.DataBind();

                        foreach (GridViewRow row in GvOrders.Rows)
                        {
                            var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                            var lnkupdate = (LinkButton)(row.Cells[6].FindControl("lnkupdate"));
                            var lnkcourier = (LinkButton)(row.Cells[6].FindControl("lnkOrderStatus"));
                            var dscourier = AdminDL.Ins.GetCourierOrderHistorybyOrderid(lnkorderId.Text, Session["username"].ToString());
                            if (dscourier.Tables[0].Rows.Count > 0)
                            {
                                lnkupdate.Visible = true;
                                lnkcourier.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        dsrecived.Tables[0].Rows.Add(dsrecived.Tables[0].NewRow());
                        GvOrders.DataSource = dsrecived.Tables[0];
                        GvOrders.DataBind();
                        var colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
                else
                {
                    var dsDelivery = AdminDL.Ins.GetOrderbyBrandsDeliveryDate(txtStartDate.Text, txtEndDate.Text,
                                                                                   Session["Username"].ToString());
                    lblCount.Text = dsDelivery.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture) + " Orders Found On ";
                    lblStartDate.Text = txtStartDate.Text;
                    lblEndDate.Text = txtEndDate.Text;
                    if (dsDelivery.Tables[0].Rows.Count > 0)
                    {
                        GvOrders.DataSource = dsDelivery;
                        GvOrders.DataBind();

                        foreach (GridViewRow row in GvOrders.Rows)
                        {
                            var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                            var lnkupdate = (LinkButton)(row.Cells[6].FindControl("lnkupdate"));
                            var lnkcourier = (LinkButton)(row.Cells[6].FindControl("lnkOrderStatus"));
                            var dscourier = AdminDL.Ins.GetCourierOrderHistorybyOrderid(lnkorderId.Text,
                                                                                            Session["username"].ToString
                                                                                                ());
                            if (dscourier.Tables[0].Rows.Count > 0)
                            {
                                lnkupdate.Visible = true;
                                lnkcourier.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        dsDelivery.Tables[0].Rows.Add(dsDelivery.Tables[0].NewRow());
                        GvOrders.DataSource = dsDelivery.Tables[0];
                        GvOrders.DataBind();
                        var colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
                ViewState["Futureorders"] = "Ordersview";
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        /// <summary>
        /// To Bind Future Orders to grid
        /// </summary>
        private void BindFutureOrders()
        {
            try
            {
                var dsFutured = AdminDL.Ins.getFutureordersforAssociate(Session["Username"].ToString());
                lblCount.Text = dsFutured.Tables[0].Rows.Count + " Futureorders Found";
                if (dsFutured.Tables[0].Rows.Count > 0)
                {
                    GvOrders.DataSource = dsFutured;
                    GvOrders.DataBind();
                    foreach (GridViewRow row in GvOrders.Rows)
                    {
                        var lnkorderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderId"));
                        var hdfCustomerId = (HiddenField)(row.Cells[2].FindControl("HiddenField2"));
                        var lblStar = (Label)(row.Cells[2].FindControl("lblStar"));
                        var lblshippingcost = (Label)(row.Cells[4].FindControl("lblshippingcost"));
                        var shippingcost = Convert.ToDecimal(lblshippingcost.Text);
                        var placeholdgiftitems = (PlaceHolder)(row.Cells[4].FindControl("placeholdgiftitems"));
                        var dsCustCount = AdminDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                            {
                                lblStar.Visible = true;
                            }
                        }
                        var dsorderproducts = AdminDL.Ins.ShowOrderProducts(lnkorderId.Text);
                        decimal total = 0;
                        foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
                        {
                            var lblprodid = new Label();
                            var subtotal = Convert.ToDecimal(ordproduct["ProductCost"].ToString()) *
                                               Convert.ToDecimal(ordproduct["Quantity"].ToString());
                            total += subtotal;

                            lblprodid.ForeColor = Color.Green;
                            lblprodid.Text = ordproduct["ProductId"] + "-" + ordproduct["ProductCost"] + "(" +
                                             ordproduct["Quantity"] + ")" + " = " + subtotal.ToString(CultureInfo.InvariantCulture);


                            placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                            placeholdgiftitems.Controls.Add(lblprodid);
                        }
                        var lbltotal = new Label();

                        lbltotal.ForeColor = Color.Red;
                        lbltotal.Text = "Total =" + total.ToString(CultureInfo.InvariantCulture);
                        var lblGarndTotal = new Label
                        {
                            Text = "Grand Total =" + decimal.Round(total + shippingcost, 2).ToString(CultureInfo.InvariantCulture)
                        };

                        placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                        placeholdgiftitems.Controls.Add(lbltotal);
                        placeholdgiftitems.Controls.Add(new LiteralControl("</br>"));
                        placeholdgiftitems.Controls.Add(lblGarndTotal);
                    }
                    ViewState["Futureorders"] = "futureorder";
                }
                else
                {
                    dsFutured.Tables[0].Rows.Add(dsFutured.Tables[0].NewRow());
                    GvOrders.DataSource = dsFutured.Tables[0];
                    GvOrders.DataBind();
                    var colCount = GvOrders.Rows[0].Cells.Count;
                    GvOrders.Rows[0].Cells.Clear();
                    GvOrders.Rows[0].Cells.Add(new TableCell());
                    GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void GvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            {
                try
                {
                    GvOrders.PageIndex = e.NewPageIndex;
                    if (ViewState["Futureorders"].ToString() == "futureorder")
                    {
                        BindFutureOrders();
                    }
                    else if (ViewState["Futureorders"].ToString() == "Ordersview")
                    {
                        BindOrdersView();
                    }
                }
                catch (Exception ex)
                {
                    Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                    Response.Redirect("ErrorMessage.aspx");
                }
            }
        }

        protected void GvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewOrder")
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("Openform", "<script>window.open('../VendorOrderView.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                }
                if (e.CommandName == "OrderStatus")
                {
                    BindOrdersView();
                    Response.Redirect("Vendor_Courier.aspx?oi=" + e.CommandArgument + "", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdateSatus_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " - " + Session["Username"].ToString() + " Productlist.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvOrders.AllowPaging = false;
            var dsOrders = new DataSet();
            if (rdbtnRecivedOrders.Checked)
            {
                dsOrders = AdminDL.Ins.GetOrderbyBrands(txtStartDate.Text, txtEndDate.Text, Session["Username"].ToString());
            }
            else
            {
                dsOrders = AdminDL.Ins.GetOrderbyBrandsDeliveryDate(txtStartDate.Text, txtEndDate.Text, Session["Username"].ToString());
            }
            if (dsOrders.Tables[0].Rows.Count > 0)
            {
                ExportGridview.DataSource = dsOrders;
                ExportGridview.DataBind();
                //GvCurrentOrders.Columns[0].Visible = false;
                foreach (GridViewRow row in ExportGridview.Rows)
                {
                    var placeholdgiftitemss = (PlaceHolder)(row.Cells[12].FindControl("placeholdgiftitemss"));
                    var lnkOrderNoo = (HiddenField)(row.Cells[0].FindControl("HiddenFieldd"));
                    var dsorderproducts = AdminDL.Ins.ShowOrderProductsByBrands(lnkOrderNoo.Value, Session["username"].ToString());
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
            for (int j = 0; j < ExportGridview.Rows.Count; j++)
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