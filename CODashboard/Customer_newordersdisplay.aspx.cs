using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.IO;

namespace CODashboard
{
    public partial class Customer_newordersdisplay : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!IsPostBack)
                {
                    GetallAssociate();
                    lblStartDate.Text = Session["StartDate"].ToString();
                    lblEndDate.Text = Session["EndDate"].ToString();
                    if (Request.QueryString["OA"] != null)
                    {
                        OutsideAssociates();
                    }
                    else
                    {
                        if (Session["Keyword"].ToString() != string.Empty)
                        {
                            SearchDeliveryOrder();
                        }
                        else
                        {
                            BindOrders();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method for Getting Associates from Drop Down on Button Click
        /// </summary>
        private void GetallAssociate()
        {
            try
            {
                var dsAssociate = AdminDL.Ins.selectAllAssociates();
                if (dsAssociate.Tables[0].Rows.Count > 0)
                {
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "Username";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Add("Outside Associate");
                    ddlAssociate.Items.Add("Other Countries");
                    ddlAssociate.Items.Insert(0, "Select Associate");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        /// <summary>
        /// Method for Binding Order History and Orders Count of Customer into GridView
        /// </summary>
        private void BindOrders()
        {
            try
            {

                string associate;
                if (Session["Searchmethod"].ToString() == "Receive Date")
                {
                    if (Session["Associate"].ToString() != "No Associate")
                    {
                        associate = Session["Associate"].ToString();
                    }
                    else
                    {
                        associate = "0";
                    }
                    var dsOrders = OrderDL.Ins.GetOrdersbyDates(Session["StartDate"].ToString(), Session["EndDate"].ToString(), associate);
                    lblTotalOrders.Text = dsOrders.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                    if (dsOrders.Tables[0].Rows.Count > 0)
                    {
                        GvOrders.DataSource = dsOrders;
                        GvOrders.DataBind();
                        foreach (GridViewRow row in GvOrders.Rows)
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
                        dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                        GvOrders.DataSource = dsOrders;
                        GvOrders.DataBind();
                        var colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
                else if (Session["Searchmethod"].ToString() == "Delivery Date")
                {
                    if (Session["Associate"].ToString() != "No Associate")
                    {
                        associate = Session["Associate"].ToString();
                    }
                    else
                    {
                        if (ddlAssociate.SelectedIndex != 0)
                        {
                            associate = ddlAssociate.SelectedItem.Text;
                        }
                        else
                        {
                            associate = "0";
                        }
                    }
                    DataSet dsOrderDelivery =
                        OrderDL.Ins.GetOrdersbyDeliveryDate(
                            (Session["StartDate"].ToString()).ToString(CultureInfo.InvariantCulture),
                           (Session["EndDate"].ToString()), associate);
                    lblTotalOrders.Text = dsOrderDelivery.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                    if (dsOrderDelivery.Tables[0].Rows.Count > 0)
                    {
                        GvOrders.DataSource = dsOrderDelivery;
                        GvOrders.DataBind();
                        foreach (GridViewRow row in GvOrders.Rows)
                        {
                            var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                            var lblStar = (Label)(row.Cells[5].FindControl("lblStar"));
                            var lblOrderHistory = (Label)(row.Cells[6].FindControl("lblOrderHistory"));
                            DataSet dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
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
                        dsOrderDelivery.Tables[0].Rows.Add(dsOrderDelivery.Tables[0].NewRow());
                        GvOrders.DataSource = dsOrderDelivery;
                        GvOrders.DataBind();
                        int colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        public void ShowPopup(object sender, EventArgs e)
        {
            var lnk = sender as LinkButton;
            if (lnk != null)
            {
                var row = (GridViewRow)lnk.NamingContainer;
                var lbtn = (LinkButton)row.FindControl("lnkOrderNo");
                Id.Text = lbtn.Text;
                TextBox2.Text = row.Cells[3].Text;
                TextBox3.Text = row.Cells[5].Text;
            }
            if (lnk != null) TextBox4.Text = lnk.Text;
            Button1_ModalPopupExtender.Show();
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

                if (e.CommandName == "OrderStatus")
                {
#pragma warning disable 612,618
                    Page.RegisterStartupScript("Updateorder",
#pragma warning restore 612,618
 "<script>window.open('../Cust_UpdateOrderStatus.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                }
                if (e.CommandName == "Modifyorder")
                {
                    Response.Redirect("Customer_ModifyOrder.aspx?OD=" + e.CommandArgument + "", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSearchbyAssociate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlAssociate.SelectedItem.Text == "Outside Associate")
                {
                    OutsideAssociates();
                }
                else
                {
                    Session["Associate"] = ddlAssociate.SelectedItem;
                    BindOrders();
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
                Session["Keyword"] = txtSearch.Text;
                SearchDeliveryOrder();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void SearchDeliveryOrder()
        {
            try
            {
                string sKeyword;
                if (Session["Keyword"] != null)
                {
                    sKeyword = Session["Keyword"].ToString();
                }
                else
                {
                    sKeyword = txtSearch.Text;
                }
                DataSet dssearchord = OrderDL.Ins.SearchOrdersbyOidTranId(sKeyword);
                lblTotalOrders.Text = dssearchord.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                if (dssearchord.Tables[0].Rows.Count > 0)
                {
                    GvOrders.DataSource = dssearchord;
                    GvOrders.DataBind();

                    foreach (GridViewRow row in GvOrders.Rows)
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
                    dssearchord.Tables[0].Rows.Add(dssearchord.Tables[0].NewRow());
                    GvOrders.DataSource = dssearchord;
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

        protected void btnForward_Click(object sender, EventArgs e)
        {
            try
            {
                var strorderids = string.Empty;
                foreach (GridViewRow row in GvOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[2].FindControl("CheckBox1"))).Checked)
                    {
                        var lnkorid = (LinkButton)(row.Cells[1].FindControl("lnkOrderNo"));

                        strorderids += lnkorid.Text + ",";
                        //GvOrders.Rows[2].Visible = true;
                    }

                }
#pragma warning disable 612,618
                Page.RegisterStartupScript("Openfarmess",
#pragma warning restore 612,618
 "<script>window.open('../Cust_ForwardMessage.aspx?om=" + strorderids +
                                           "')</script>");

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private static string ConvertSortDirectionToSql(SortDirection sortDirection)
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

        protected void GvOrders_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                var dt = GvOrders.DataSource as DataTable;
                if (dt != null)
                {
                    var dataView = new DataView(dt);
                    dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection);

                    GvOrders.DataSource = dataView;
                    GvOrders.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        //protected void GvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    try
        //    {
        //        GvOrders.PageIndex = e.NewPageIndex;
        //        if (Request.QueryString["OA"] != null)
        //        {
        //            OutsideAssociates();
        //        }
        //        else
        //        {
        //            BindOrders();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}

        protected void lnkOutsideAssociate_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("Customer_newordersdisplay.aspx?OA=1");
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void OutsideAssociates()
        {
            try
            {
                if (Session["Searchmethod"].ToString() == "Receive Date")
                {
                    const string associste = "0";
                    DataSet dsOrders1 =
                        OrderDL.Ins.GetOrdersbyDates((Session["StartDate"].ToString()),
                                                     (Session["EndDate"].ToString()),
                                                     associste);
                    DataTable dt = dsOrders1.Tables[0].Copy();
                    dt.Clear();
                    if (dsOrders1.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow r in dsOrders1.Tables[0].Rows)
                        {
                            if (r["RecipientCityName"].ToString().ToLower().Trim() != "hyderabad" &&
                                r["RecipientCityName"].ToString().ToLower().Trim() != "madhapur-hyderabad" &&
                                r["RecipientCityName"].ToString().ToLower().Trim() != "kukatpally-hyderabad")
                            {
                                dt.Rows.Add(r.ItemArray);
                            }
                        }
                    }
                    if (dt.Rows.Count > 0)
                    {
                        lblTotalOrders.Text = dt.Rows.Count.ToString(CultureInfo.InvariantCulture);
                        GvOrders.DataSource = dt;
                        GvOrders.DataBind();
                        foreach (GridViewRow row in GvOrders.Rows)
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
                        dt.Rows.Add(dt.NewRow());
                        GvOrders.DataSource = dt;
                        GvOrders.DataBind();
                        int colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
                else if (Session["Searchmethod"].ToString() == "Delivery Date")
                {
                    const string associste = "0";
                    var dsOrderDelivery1 =
                        OrderDL.Ins.GetOrdersbyDeliveryDate(
                           (Session["StartDate"].ToString()).ToString(CultureInfo.InvariantCulture),
                            (Session["EndDate"].ToString()).ToString(CultureInfo.InvariantCulture), associste);
                    DataTable dtdelivery = dsOrderDelivery1.Tables[0].Copy();
                    dtdelivery.Clear();
                    if (dsOrderDelivery1.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in dsOrderDelivery1.Tables[0].Rows)
                        {
                            if (row["RecipientCityName"].ToString().ToLower().Trim() != "hyderabad" &&
                                row["RecipientCityName"].ToString().ToLower().Trim() != "madhapur-hyderabad" &&
                                row["RecipientCityName"].ToString().ToLower().Trim() != "kukatpally-hyderabad")
                            {
                                dtdelivery.Rows.Add(row.ItemArray);
                            }
                        }
                    }
                    if (dtdelivery.Rows.Count > 0)
                    {
                        lblTotalOrders.Text = dtdelivery.Rows.Count.ToString(CultureInfo.InvariantCulture);
                        GvOrders.DataSource = dtdelivery;
                        GvOrders.DataBind();
                        foreach (GridViewRow row in GvOrders.Rows)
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
                        dtdelivery.Rows.Add(dtdelivery.NewRow());
                        GvOrders.DataSource = dtdelivery;
                        GvOrders.DataBind();
                        var colCount = GvOrders.Rows[0].Cells.Count;
                        GvOrders.Rows[0].Cells.Clear();
                        GvOrders.Rows[0].Cells.Add(new TableCell());
                        GvOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                        GvOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in GvOrders.Rows)
                {

                    if (((CheckBox)(row.Cells[2].FindControl("CheckBox1"))).Checked)
                    {
                        var hdf = (HiddenField)(row.Cells[2].FindControl("HiddenField1"));
                        var lnkOrderstatus = (LinkButton)(row.Cells[7].FindControl("lnkOrderSatus"));
                        if (lnkOrderstatus.Text == "Order Received")
                        {
                            const string str = "Ready For Delivery";
                            OrderDL.Ins.UpdateOrderStatusbyOid(hdf.Value, str);
#pragma warning disable 612,618
                            Page.RegisterStartupScript("updatestatus1", "<script>visbleity();</script>");
#pragma warning restore 612,618
                        }
                        else
                            Page.RegisterStartupScript("Dates2", "<script>alert('Status can only be updated on order is received');</script>");
                    }

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnYellowPagePrint_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in GvOrders.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        //var hdf = (HiddenField)(row.Cells[0].FindControl("HiddenField1"));
                        var OrderId = (LinkButton)(row.Cells[1].FindControl("lnkOrderNo"));
#pragma warning disable 612,618
                        Page.RegisterStartupScript("Openform",
#pragma warning restore 612,618
 "<script>window.open('../YellowPage.aspx?orderid=" + OrderId.CommandArgument +
                                                   "')</script>");
                    }

                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                    //                                                  "<script language='javascript' type='text/javascript' >alert('Please Select the Checkbox');</script>",
                    //                                                  false);
                    //}

                }
                BindOrders();
                btnYellowPagePrint.Visible = true;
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

        //protected void btnExcel_Click(object sender, EventArgs e)
        //{
        //    //if (txtDate.Text != "")
        //    //{
        //        string associate;
        //        {
        //            associate = "0";
        //        }

        //        Response.ClearContent();
        //        Response.Buffer = true;
        //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtDate.Text + " Orders.xls"));
        //        Response.ContentType = "application/ms-excel";
        //        StringWriter sw = new StringWriter();
        //        HtmlTextWriter htw = new HtmlTextWriter(sw);
        //        ExportGridview.AllowPaging = false;
        //        //var dsDeliverOrders = OrderBL.Ins.GetOrdersbyDeliveryDate(txtDate.Text, txtDate.Text, associate);
        //        var dsDeliverOrders = DashboardBL.Ins.GetCurrentDayOrdersbyDates(txtDate.Text, txtDate.Text, associate);
        //        if (dsDeliverOrders.Tables[1].Rows.Count > 0)
        //        {
        //            ExportGridview.DataSource = dsDeliverOrders.Tables[1];
        //            ExportGridview.DataBind();
        //            //GvCurrentOrders.Columns[0].Visible = false;

        //            foreach (GridViewRow row in ExportGridview.Rows)
        //            {
        //                var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("CustHiddenField2"));
        //                var dsCustomerOrderCount = OrderBL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
        //                var lblOrderCount = (Label)(row.Cells[6].FindControl("lblOrderCount"));
        //                if (dsCustomerOrderCount.Tables[0].Rows.Count > 0)
        //                {
        //                    if (Convert.ToInt32(dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
        //                    {
        //                        lblOrderCount.Text = "New";
        //                    }
        //                    else
        //                    {
        //                        lblOrderCount.Text = "R-" + (dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString());
        //                    }
        //                }
        //                var placeholdgiftitemss = (PlaceHolder)(row.Cells[12].FindControl("placeholdgiftitemss"));
        //                var lnkOrderNoo = (HiddenField)(row.Cells[0].FindControl("HiddenFieldd"));
        //                var dsorderproducts = OrderBL.Ins.ShowOrderProducts(lnkOrderNoo.Value);
        //                foreach (DataRow ordproduct in dsorderproducts.Tables[0].Rows)
        //                {
        //                    var lblprodid = new Label();
        //                    lblprodid.Text = ordproduct["ProductId"] + ",";
        //                    placeholdgiftitemss.Controls.Add(new LiteralControl("</br>"));
        //                    placeholdgiftitemss.Controls.Add(lblprodid);
        //                }
        //            }
        //        }
        //        //Change the Header Row back to white color
        //        ExportGridview.HeaderRow.Style.Add("background-color", "#FFFFFF");
        //        //Applying stlye to gridview header cells
        //        for (int i = 0; i < ExportGridview.HeaderRow.Cells.Count; i++)
        //        {

        //            ExportGridview.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
        //            ExportGridview.HeaderRow.Cells[i].Style.Add("Height", "50px");
        //        }
        //        for (int j = 0; j < ExportGridview.Rows.Count; j++)
        //        {
        //            ExportGridview.Rows[j].Style.Add("background-color", "#FFFFFF");
        //            ExportGridview.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
        //            ExportGridview.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
        //        }
        //        ExportGridview.RenderControl(htw);
        //        Response.Write(sw.ToString());
        //        Response.End();
        //    //}
        //    //else
        //    //{
        //    //    ScriptManager.RegisterStartupScript(this, GetType(), "as",
        //    //                                            "<script language='javascript' type='text/javascript' >alert('Select Dalivery Date ');</script>",
        //    //                                            false);
        //    //}
        //}
    }
}