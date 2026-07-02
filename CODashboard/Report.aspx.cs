using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class Report : System.Web.UI.Page
    {
        int status = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            lblTAmount.Visible = false;
            lbltotalamount.Visible = false;
            lblttlamnt.Visible = false;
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
                            BindOrderCount();

                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            //rdoDeliveryDate.Checked = true;
                        }
                        ddlAssociate.Visible = false;
                        lblassosciate.Visible = false;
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
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "Username";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Add("Outside Associate");

                    ddlAssociate.Items.Insert(0, "--------/All/--------");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void GetallCoupons()
        {

            try
            {
                if (ddlsort.SelectedItem.Value == "Active")
                {
                    status = 1;

                }
                else if (ddlsort.SelectedItem.Value == "Inactive")
                {
                    status = 0;
                }
                DataSet dsCoupons = AdminDL.Ins.SelectAllCoupons(status);
                if (dsCoupons.Tables[0].Rows.Count > 0)
                {
                    ddlcoupons.DataSource = dsCoupons;
                    ddlcoupons.DataTextField = "couponcode";

                    ddlcoupons.DataBind();


                    ddlcoupons.Items.Insert(0, "--------/All/--------");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void LnkUpdateRefund_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lnk = (LinkButton)sender;
                for (int i = 0; i < gvrefundreport.Rows.Count; i++)
                {
                    LinkButton lnkUpdate = (LinkButton)gvrefundreport.Rows[i].FindControl("lnkUpdate");
                    TextBox txtRefund = (TextBox)gvrefundreport.Rows[i].FindControl("txtrefundAmount");
                    TextBox txtReason = (TextBox)gvrefundreport.Rows[i].FindControl("txtReason");
                    LinkButton lnkOrderNo = (LinkButton)gvrefundreport.Rows[i].FindControl("lnkInvoiceNo");
                    if (txtRefund.Text != string.Empty || txtReason.Text != string.Empty)
                    {
                        if (lnk.UniqueID == lnkUpdate.UniqueID)
                        {
                            decimal Refund = Convert.ToDecimal(txtRefund.Text);
                            string orderid1 = lnkOrderNo.Text;
                            string reason = txtReason.Text;

                            OrderDL.Ins.UpdateRefundByorderId(orderid1, Refund, reason);
                        }

                    }
                }
                if (txtOrderid.Text != null)
                {
                    DataSet dsorder = OrderDL.Ins.GetrefundsbyOrderid(txtOrderid.Text);
                    if (dsorder.Tables[0].Rows.Count > 0)
                    {
                        gvrefundreport.DataSource = dsorder;
                        gvrefundreport.DataBind();
                    }
                }
                else
                {
                    BindRefundReports();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void gvrefundreport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewOrder")
                {
#pragma warning disable 612, 618
                    Page.RegisterStartupScript("OpenOrderform",
#pragma warning restore 612, 618
 "<script>window.open('../Cust_orderdetails.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                }
                if (e.CommandName == "OrderStatus")
                {
#pragma warning disable 612, 618
                    Page.RegisterStartupScript("Updateorder",
#pragma warning restore 612, 618
 "<script>window.open('../Cust_UpdateOrderStatus.aspx?ord=" +
                                               e.CommandArgument + "')</script>");
                }

                //if (e.CommandName == "Editt")
                //{
                //    var orderid = e.CommandArgument.ToString();
                //    //OrderBL.Ins.UpdateRefundByorderId(orderid);
                //    ViewState["OrderID"] = (e.CommandArgument.ToString());
                //    var ds = new DataSet();
                //    ds = OrderBL.Ins.GetAllrefunds();
                //    var dr = ds.Tables[0].Select("OrderID='" + e.CommandArgument.ToString() + "'");
                //    foreach (var r in dr)
                //    {
                //        string orderid1 = r["OrderId"].ToString();
                //        string refundAmount = r["RefundAmmount"].ToString();
                //        string reason = r["Reason"].ToString();
                //        string User = Session["AdminName"].ToString();

                //        OrderBL.Ins.UpdateRefundByorderId(orderid1, Convert.ToDecimal(refundAmount), reason, User);
                //    }
                //    lblmsg.Visible = true;
                //    lblmsg.Text = "Update Sucessfully";

                //}
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindRefundReports()
        {
            lblTAmount.Visible = true;
            lbltotalamount.Visible = true;
            try
            {
                string associate;
                if (Session["Associate"].ToString() != "No Associate" && Session["Associate"].ToString() != "--------/All/--------")
                {
                    associate = Session["Associate"].ToString();
                }
                else
                {
                    associate = "0";
                }
                var dsOrders = OrderDL.Ins.GetrefundsbyDates(txtStartDate.Text, txtEndDate.Text, associate);
                lbltotalamount.Text = dsOrders.Tables[1].Rows[0][0].ToString();
                lblTotalOrders.Text = dsOrders.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    gvrefundreport.DataSource = dsOrders;
                    gvrefundreport.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    gvrefundreport.DataSource = dsOrders;
                    gvrefundreport.DataBind();
                    var colCount = gvrefundreport.Rows[0].Cells.Count;
                    gvrefundreport.Rows[0].Cells.Clear();
                    gvrefundreport.Rows[0].Cells.Add(new TableCell());
                    gvrefundreport.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvrefundreport.Rows[0].Cells[0].Text = "No Refunds Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindCouponReports()
        {
            int flag = 0;

            try
            {
                string associate;
                string CouponName;
                if (ddlsort.SelectedItem.Value != "Select Status")
                {
                    flag = 1;

                }
                if (flag == 1)
                {

                    if (ddlsort.SelectedItem.Value == "Active")
                    {
                        status = 1;

                    }
                    else if (ddlsort.SelectedItem.Value == "Inactive")
                    {
                        status = 0;
                    }

                    if (ddlcoupons.SelectedItem.Value != "--------/All/--------")
                    {
                        CouponName = ddlcoupons.SelectedItem.Text;
                    }
                    else
                    {
                        CouponName = "0";
                    }


                    //{
                    if (Session["Associate"].ToString() != "No Associate" && Session["Associate"].ToString() != "--------/All/--------")
                    {
                        associate = ddlAssociate.SelectedItem.Text;
                    }
                    else
                    {
                        associate = "0";
                    }

                    var dsOrders = OrderDL.Ins.GetcouponsbyDates(txtStartDate.Text, txtEndDate.Text, associate, CouponName, status);

                    lblTotalOrders.Text = dsOrders.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                    if (dsOrders.Tables[0].Rows.Count > 0)
                    {
                        double amount = 0;
                        for (int i = 0; i < dsOrders.Tables[0].Rows.Count; i++)
                        {
                            amount = amount + Convert.ToDouble(dsOrders.Tables[0].Rows[i].ItemArray[15].ToString());
                        }
                        lblttlamnt.Text = "Total Coupons Amount : "+amount.ToString(CultureInfo.InvariantCulture);
                        lblttlamnt.Visible = true;
                        gvcouponreport.DataSource = dsOrders;
                        gvcouponreport.DataBind();
                        foreach (GridViewRow row in gvcouponreport.Rows)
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
                        gvcouponreport.DataSource = dsOrders;
                        gvcouponreport.DataBind();
                        var colCount = gvcouponreport.Rows[0].Cells.Count;
                        gvcouponreport.Rows[0].Cells.Clear();
                        gvcouponreport.Rows[0].Cells.Add(new TableCell());
                        gvcouponreport.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvcouponreport.Rows[0].Cells[0].Text = "No Coupons Found.";
                    }

                }
                else
                {
                    labeltext.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                        "<script language='javascript' type='text/javascript' >alert('Please Select Status');</script>",
                                                                        false);

                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvcouponreport_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                var dt = gvcouponreport.DataSource as DataTable;
                if (dt != null)
                {
                    var dataView = new DataView(dt);
                    dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection);

                    gvcouponreport.DataSource = dataView;
                    gvcouponreport.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        private void BindTopsellingsReports()
        {
            try
            {
                DataSet dsOrders = new DataSet();
                if (ddlSubCategroyName.SelectedItem.Text == "--------/All/--------")
                {
                    dsOrders = OrderDL.Ins.GettopsellingsbyDates(txtStartDate.Text, txtEndDate.Text, 0);
                }
                else
                {
                    dsOrders = OrderDL.Ins.GettopsellingsbyDates(txtStartDate.Text, txtEndDate.Text, Convert.ToInt32(ddlSubCategroyName.SelectedItem.Value));
                }




                lblTotalOrders.Text = dsOrders.Tables[0].Rows.Count.ToString(CultureInfo.InvariantCulture);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    gvtopsellings.DataSource = dsOrders;
                    gvtopsellings.DataBind();

                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    gvtopsellings.DataSource = dsOrders;
                    gvtopsellings.DataBind();
                    var colCount = gvtopsellings.Rows[0].Cells.Count;
                    gvtopsellings.Rows[0].Cells.Clear();
                    gvtopsellings.Rows[0].Cells.Add(new TableCell());
                    gvtopsellings.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvtopsellings.Rows[0].Cells[0].Text = "No Products Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvtopsellings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvtopsellings.PageIndex = e.NewPageIndex;
                if (Request.QueryString["OA"] != null)
                {
                    OutsideAssociates();
                }
                else
                {
                    BindTopsellingsReports();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvtopsellings_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                var dt = gvtopsellings.DataSource as DataTable;
                if (dt != null)
                {
                    var dataView = new DataView(dt);
                    dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection);

                    gvtopsellings.DataSource = dataView;
                    gvtopsellings.DataBind();
                }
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


        protected void gvrefundreport_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                var dt = gvrefundreport.DataSource as DataTable;
                if (dt != null)
                {
                    var dataView = new DataView(dt);
                    dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection);

                    gvrefundreport.DataSource = dataView;
                    gvrefundreport.DataBind();
                }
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

                const string associate = "0";
                DataSet dsOrders1 =
                    OrderDL.Ins.GetrefundsbyDates((txtStartDate.Text),
                                                 (txtEndDate.Text),
                                                 associate);
                DataTable dt = dsOrders1.Tables[0].Copy();
                dt.Clear();
                if (dsOrders1.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow r in dsOrders1.Tables[0].Rows)
                    {
                        if (r["RecipientCityName"].ToString().ToLower().Trim() != "hyderabad" &&
                            r["RecipientCityName"].ToString().ToLower().Trim() != "secunderabad")
                        {
                            dt.Rows.Add(r.ItemArray);
                        }
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    lblTotalOrders.Text = dt.Rows.Count.ToString(CultureInfo.InvariantCulture);
                    gvrefundreport.DataSource = dt;
                    gvrefundreport.DataBind();
                    foreach (GridViewRow row in gvrefundreport.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("HiddenField2"));
                        var lblStar = (Label)(row.Cells[5].FindControl("lblStar"));
                        var dsCustCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        if (dsCustCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustCount.Tables[0].Rows[0]["custcount"].ToString()) >= 10)
                            {
                                lblStar.Visible = true;
                            }
                        }
                    }
                }
                else
                {
                    dt.Rows.Add(dt.NewRow());
                    gvrefundreport.DataSource = dt;
                    gvrefundreport.DataBind();
                    int colCount = gvrefundreport.Rows[0].Cells.Count;
                    gvrefundreport.Rows[0].Cells.Clear();
                    gvrefundreport.Rows[0].Cells.Add(new TableCell());
                    gvrefundreport.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvrefundreport.Rows[0].Cells[0].Text = "No Orders Found.";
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
            lblStartDate.Text = txtStartDate.Text;
            lblEndDate.Text = txtEndDate.Text;
            lblto.Visible = true;


            try
            {
                if (txtEndDate.Text != string.Empty && txtStartDate.Text != string.Empty)
                {


                    if (ddlAssociate.SelectedItem.Text == "Outside Associate")
                    {
                        OutsideAssociates();
                    }
                    else if (ddlreports.SelectedItem.Text == "Refund Report")
                    {
                        Session["Associate"] = ddlAssociate.SelectedItem;
                        gvrefundreport.Visible = true;
                        gvcouponreport.Visible = false;
                        gvtopsellings.Visible = false;
                        lbltext.Text = "Refunds Found On";

                        BindRefundReports();
                    }
                    else if (ddlreports.SelectedItem.Text == "Coupon Report")
                    {
                        Session["Associate"] = ddlAssociate.SelectedItem;
                        gvcouponreport.Visible = true;
                        gvtopsellings.Visible = false;
                        gvrefundreport.Visible = false;
                        lbltext.Text = "Coupons Found On";
                        BindCouponReports();
                        BindOrderCount();
                    }

                    else if (ddlreports.SelectedItem.Text == "Most Ordered products")
                    {
                        gvtopsellings.Visible = true;
                        gvcouponreport.Visible = false;
                        gvrefundreport.Visible = false;

                        lbltext.Text = "Products Found On";
                        BindTopsellingsReports();
                    }



                }
                else
                {
                    Page.RegisterStartupScript("Dates2", "<script>alert('Please enter Dates');</script>");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlsort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetallCoupons();
                ddlcoupons.Visible = true;
                lblcoupons.Visible = true;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlreports_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlreports.SelectedItem.Text == "Refund Report")
                {
                    ddlAssociate.Visible = true;
                    lblassosciate.Visible = true;
                    divspan.Visible = false;


                }
                else
                {
                    ddlAssociate.Visible = false;
                    lblassosciate.Visible = false;
                    divspan.Visible = false;

                }

                if (ddlreports.SelectedItem.Text == "Coupon Report")
                {
                    divspan.Visible = true;

                }

                if (ddlreports.SelectedItem.Text == "Most Ordered products")
                {
                    trcategoryname.Visible = true;
                    BindDDlSubCategories();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnSearchorder_Click(object sender, EventArgs e)
        {
            if (txtOrderid.Text != null)
            {
                DataSet dsorder = OrderDL.Ins.GetrefundsbyOrderid(txtOrderid.Text);
                if (dsorder.Tables[0].Rows.Count > 0)
                {
                    gvrefundreport.DataSource = dsorder;
                    gvrefundreport.DataBind();
                }
            }
            else
            {
                BindRefundReports();
            }

        }

        private void BindDDlSubCategories()
        {
            try
            {

                var ds = SubCategoryDL.Ins.SelectAllSubCategoriesByStatus();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = ds;
                    ddlSubCategroyName.DataTextField = "SubCategoryName";
                    ddlSubCategroyName.DataValueField = "SubCategoryID";
                    ddlSubCategroyName.DataBind();
                    ddlSubCategroyName.Items.Insert(0, "--------/All/--------");

                }
                else
                {
                    ddlSubCategroyName.Items.Insert(0, "Select SubCategory");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlSubCategroyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //ProductIdIncreement();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindOrderCount()
        {
            int flag = 0;
            try
            {
                string CouponName;
                if (ddlsort.SelectedItem.Value != "Select Status")
                {
                    flag = 1;

                }
                if (flag == 1)
                {



                    if (ddlcoupons.SelectedItem.Value != "--------/All/--------")
                    {
                        CouponName = ddlcoupons.SelectedItem.Text;
                    }
                    else
                    {
                        CouponName = "0";
                    }
                    //DataSet dscouponcount = AdminDL.Ins.CouponOrdersAndTotalAmountCount(txtStartDate.Text, txtEndDate.Text, CouponName);
                    //if (dscouponcount.Tables[0].Rows.Count > 0)
                    //{
                    //    gvOrdersCount.DataSource = dscouponcount;
                    //    gvOrdersCount.DataBind();
                    //}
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