using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Threading;
using System.IO; 

namespace CODashboard
{
    public partial class CategoryWiseSales : System.Web.UI.Page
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
                            rdoRecivedDate.Checked = true;
                            BindSalesByReceivedDate();
                            BindSalesPieChartByReceivedDate();
                            InitializeCulture();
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
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo("en-IN");
            ci.NumberFormat.CurrencySymbol = "₹";
            Thread.CurrentThread.CurrentCulture = ci;

            base.InitializeCulture();
        }
        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
            {
                if (rdoDeliveryDate.Checked)
                {
                    Session["StartDate1"] = txtStartDate.Text;
                    Session["EndDate1"] = txtEndDate.Text;
                    BindSalesByDeliverydDate();
                    BindSalesPieChartByDeliverydDate();
                }
                else if (rdoRecivedDate.Checked)
                {
                    Session["StartDate1"] = txtStartDate.Text;
                    Session["EndDate1"] = txtEndDate.Text;
                    BindSalesByReceivedDate();
                    BindSalesPieChartByReceivedDate();
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
            }

        }

        private void BindSalesByDeliverydDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetCategoryWiseSales(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvCategoryWiseSales.DataSource = dsOrders;
                    GvCategoryWiseSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvCategoryWiseSales.DataSource = dsOrders;
                    GvCategoryWiseSales.DataBind();
                    var colCount = GvCategoryWiseSales.Rows[0].Cells.Count;
                    GvCategoryWiseSales.Rows[0].Cells.Clear();
                    GvCategoryWiseSales.Rows[0].Cells.Add(new TableCell());
                    GvCategoryWiseSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvCategoryWiseSales.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSalesByReceivedDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetCategoryWiseSalesByReceivedDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvCategoryWiseSales.DataSource = dsOrders;
                    GvCategoryWiseSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvCategoryWiseSales.DataSource = dsOrders;
                    GvCategoryWiseSales.DataBind();
                    var colCount = GvCategoryWiseSales.Rows[0].Cells.Count;
                    GvCategoryWiseSales.Rows[0].Cells.Clear();
                    GvCategoryWiseSales.Rows[0].Cells.Add(new TableCell());
                    GvCategoryWiseSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvCategoryWiseSales.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSalesPieChartByDeliverydDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetCategoryWiseSales(txtStartDate.Text, txtEndDate.Text);

                string[] x = new string[dsOrders.Tables[0].Rows.Count];
                decimal[] y = new decimal[dsOrders.Tables[0].Rows.Count];
                for (int i = 0; i < dsOrders.Tables[0].Rows.Count; i++)
                {
                    x[i] = dsOrders.Tables[0].Rows[i]["CategoryName"].ToString();
                    y[i] = Convert.ToInt32(dsOrders.Tables[0].Rows[i]["TotalOrders"]);
                }
                BarChart1.Series.Add(new AjaxControlToolkit.BarChartSeries { Data = y });
                BarChart1.ChartTitle = "Category Wise Sales";
                BarChart1.CategoriesAxis = string.Join(",", x);
                if (x.Length > 3)
                {
                    BarChart1.ChartWidth = (x.Length * 100).ToString();
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSalesPieChartByReceivedDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetCategoryWiseSalesByReceivedDate(txtStartDate.Text, txtEndDate.Text);

                string[] x = new string[dsOrders.Tables[0].Rows.Count];
                decimal[] y = new decimal[dsOrders.Tables[0].Rows.Count];
                for (int i = 0; i < dsOrders.Tables[0].Rows.Count; i++)
                {
                    x[i] = dsOrders.Tables[0].Rows[i]["CategoryName"].ToString();
                    y[i] = Convert.ToInt32(dsOrders.Tables[0].Rows[i]["TotalOrders"]);
                }
                BarChart1.Series.Add(new AjaxControlToolkit.BarChartSeries { Data = y });
                BarChart1.ChartTitle = "Category Wise Sales";
                BarChart1.CategoriesAxis = string.Join(",", x);
                if (x.Length > 3)
                {
                    BarChart1.ChartWidth = (x.Length * 100).ToString();
                }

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
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " CategorySales.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvCategoryWiseSales.AllowPaging = false;
            var dsOrders = OrderDL.Ins.GetCategoryWiseSales(txtStartDate.Text, txtEndDate.Text);
            if (dsOrders.Tables[0].Rows.Count > 0)
            {
                GvCategoryWiseSales.DataSource = dsOrders;
                GvCategoryWiseSales.DataBind();
                GvCategoryWiseSales.Columns[0].Visible = false;
            }
            //Change the Header Row back to white color
            GvCategoryWiseSales.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < GvCategoryWiseSales.HeaderRow.Cells.Count; i++)
            {

                GvCategoryWiseSales.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GvCategoryWiseSales.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvCategoryWiseSales.Rows.Count; j++)
            {
                GvCategoryWiseSales.Rows[j].Style.Add("background-color", "#FFFFFF");
                GvCategoryWiseSales.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GvCategoryWiseSales.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GvCategoryWiseSales.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}