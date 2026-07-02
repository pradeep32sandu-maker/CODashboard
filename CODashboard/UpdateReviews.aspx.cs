using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.IO;

namespace CODashboard
{
    public partial class UpdateReviews : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 38 &&
                        Session["PermissionString"].ToString().Substring(38 - 1, 1) == "1")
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

                            BindReviews();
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
         
        private void BindReviews()
        {
            try
            {
                var dsReviewsReceived = DashboardDL.Ins.GetrecReviews(txtStartDate.Text, txtEndDate.Text);
                if (dsReviewsReceived.Tables[0].Rows.Count > 0)
                {
                    GVOrders.DataSource = dsReviewsReceived;
                    GVOrders.DataBind();
                    foreach (GridViewRow row in GVOrders.Rows)
                    {
                        var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("CustHiddenField2"));
                        var dsCustomerOrderCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                        var lblOrderCount = (Label)(row.Cells[6].FindControl("lblOrderCount"));
                        if (dsCustomerOrderCount.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                            {
                                lblOrderCount.Text = "New";
                            }
                            else
                            {
                                lblOrderCount.Text = "R-" + (dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    dsReviewsReceived.Tables[0].Rows.Add(dsReviewsReceived.Tables[0].NewRow());
                    GVOrders.DataSource = dsReviewsReceived;
                    GVOrders.DataBind();
                    var colCount = GVOrders.Rows[0].Cells.Count;
                    GVOrders.Rows[0].Cells.Clear();
                    GVOrders.Rows[0].Cells.Add(new TableCell());
                    GVOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GVOrders.Rows[0].Cells[0].Text = "No Reviews Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void GVOrders_RowCommand(object sender, GridViewCommandEventArgs e)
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
                    BindReviews();
                }


                if (e.CommandName == "ViewStatus")
                {
                    var ReviewId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = DashboardDL.Ins.GetrecReviews(txtStartDate.Text, txtEndDate.Text);
                    var dr = ds.Tables[0].Select("Sno='" + ReviewId + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            DashboardDL.Ins.UpdateReviewStatus(ReviewId, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            DashboardDL.Ins.UpdateReviewStatus(ReviewId, status);
                        }
                    }
                    BindReviews();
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
            BindReviews();
        }



        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " Reviews.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GVOrders.AllowPaging = false;
            var dsDeliverOrders = DashboardDL.Ins.GetrecReviews(txtStartDate.Text, txtEndDate.Text);
            if (dsDeliverOrders.Tables[0].Rows.Count > 0)
            {
                GVOrders.DataSource = dsDeliverOrders;
                GVOrders.DataBind();
                GVOrders.Columns[11].Visible = false;
                foreach (GridViewRow row in GVOrders.Rows)
                {
                    var hdfCustomerId = (HiddenField)(row.Cells[5].FindControl("CustHiddenField2"));
                    var dsCustomerOrderCount = OrderDL.Ins.CustomerOrderCount(Convert.ToDecimal(hdfCustomerId.Value));
                    var lblOrderCount = (Label)(row.Cells[6].FindControl("lblOrderCount"));
                    if (dsCustomerOrderCount.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToInt32(dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString()) == 1)
                        {
                            lblOrderCount.Text = "New";
                        }
                        else
                        {
                            lblOrderCount.Text = "R-" + (dsCustomerOrderCount.Tables[0].Rows[0]["custcount"].ToString());
                        }
                    }
                }
            }
            //Change the Header Row back to white color
            GVOrders.HeaderRow.Style.Add("background-color", "#FFFFFF");
            // Applying stlye to gridview header cells
            for (int i = 0; i < GVOrders.HeaderRow.Cells.Count; i++)
            {

                GVOrders.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GVOrders.HeaderRow.Cells[i].Style.Add("Height", "50px");
                GVOrders.HeaderRow.Cells[i].Style.Add("Width", "70%");
                GVOrders.HeaderRow.Cells[i].Style.Add("font-Size", "14px");
            }
            GVOrders.HeaderRow.Cells[5].Style.Add("Height", "100%");
            for (int j = 0; j < GVOrders.Rows.Count; j++)
            {
                GVOrders.Rows[j].Style.Add("background-color", "#FFFFFF");
                GVOrders.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GVOrders.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GVOrders.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}