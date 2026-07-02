using System;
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
    public partial class LocationWiseOrderBreakUp : System.Web.UI.Page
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
                            rdoRecivedDate.Checked = true;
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
                            BindSalesByReceivedDate();
                            //BindSalesPieChart();
                            InitializeCulture();
                            BindLocationWiseSales();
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
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            trbarChart.Visible = false;
            if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
            {
                if (rdoDeliveryDate.Checked)
                {
                    BindSalesByDeliveryDate();
                }
                else if (rdoRecivedDate.Checked)
                {
                    BindSalesByReceivedDate();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
            }
        }

        private void BindSalesByReceivedDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetLocationWiseOrders(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvLocationWiseSales.DataSource = dsOrders;
                    GvLocationWiseSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvLocationWiseSales.DataSource = dsOrders;
                    GvLocationWiseSales.DataBind();
                    var colCount = GvLocationWiseSales.Rows[0].Cells.Count;
                    GvLocationWiseSales.Rows[0].Cells.Clear();
                    GvLocationWiseSales.Rows[0].Cells.Add(new TableCell());
                    GvLocationWiseSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvLocationWiseSales.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSalesByDeliveryDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetLocationWiseOrdersByDeliveryDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvLocationWiseSales.DataSource = dsOrders;
                    GvLocationWiseSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvLocationWiseSales.DataSource = dsOrders;
                    GvLocationWiseSales.DataBind();
                    var colCount = GvLocationWiseSales.Rows[0].Cells.Count;
                    GvLocationWiseSales.Rows[0].Cells.Clear();
                    GvLocationWiseSales.Rows[0].Cells.Add(new TableCell());
                    GvLocationWiseSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvLocationWiseSales.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        //private void BindSalesPieChart()
        //{
        //    try
        //    {

        //        var dsOrders = OrderBL.Ins.GetLocationWiseOrders(txtStartDate.Text, txtEndDate.Text);
        //        if (dsOrders.Tables[0].Rows.Count > 0)
        //        {
        //            foreach (DataRow dr in dsOrders.Tables[0].Rows)
        //            {
        //                countrychart.PieChartValues.Add(new AjaxControlToolkit.PieChartValue
        //                {
        //                    Category = dr["RecipientCityName"].ToString(),
        //                    Data = Convert.ToDecimal(dr["Contribution"]),
        //                });
        //            }
        //        }
        //        else
        //        {

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}
        private void BindLocationWiseSales()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetLocationWiseOrders(txtStartDate.Text, txtEndDate.Text);

                string[] x = new string[dsOrders.Tables[0].Rows.Count];
                decimal[] y = new decimal[dsOrders.Tables[0].Rows.Count];
                for (int i = 0; i < dsOrders.Tables[0].Rows.Count; i++)
                {
                    x[i] = dsOrders.Tables[0].Rows[i]["RecipientCityName"].ToString();
                    y[i] = Convert.ToInt32(dsOrders.Tables[0].Rows[i]["Revenue"]);
                }
                BarChart1.Series.Add(new AjaxControlToolkit.BarChartSeries { Data = y });
                BarChart1.ChartTitle = "Location Wise Sales";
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
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " Location Wise Sales.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvLocationWiseSales.AllowPaging = false;
            var dsOrders = OrderDL.Ins.GetCategoryWiseSales(txtStartDate.Text, txtEndDate.Text);
            if (dsOrders.Tables[0].Rows.Count > 0)
            {
                GvLocationWiseSales.DataSource = dsOrders;
                GvLocationWiseSales.DataBind();
                GvLocationWiseSales.Columns[0].Visible = false;
            }
            //Change the Header Row back to white color
            GvLocationWiseSales.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < GvLocationWiseSales.HeaderRow.Cells.Count; i++)
            {

                GvLocationWiseSales.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GvLocationWiseSales.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvLocationWiseSales.Rows.Count; j++)
            {
                GvLocationWiseSales.Rows[j].Style.Add("background-color", "#FFFFFF");
                GvLocationWiseSales.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GvLocationWiseSales.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GvLocationWiseSales.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}