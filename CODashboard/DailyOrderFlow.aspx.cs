using ProjectDL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class DailyOrderFlow : System.Web.UI.Page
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
                            btnExcel.Visible = false;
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
            Session["StartDate1"] = txtStartDate.Text;
            Session["EndDate1"] = txtEndDate.Text;
            if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
            {
                if (rdoDeliveryDate.Checked)
                {
                    Session["ExporttoExcel"] = "DeliveryDate";
                    BindSalesByDelivberyDate();
                }
                else if (rdoRecivedDate.Checked)
                {
                    Session["ExporttoExcel"] = "ReceivedDate";
                    BindSalesByReceivedDate();
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
            }

            //BindSalesPieChart();

        }

        private void BindSalesByReceivedDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetDaywiseOrderbyReceivedDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    btnExcel.Visible = true;
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                }
                else
                {
                    btnExcel.Visible = false;
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                    var colCount = GvNewVsOldOrders.Rows[0].Cells.Count;
                    GvNewVsOldOrders.Rows[0].Cells.Clear();
                    GvNewVsOldOrders.Rows[0].Cells.Add(new TableCell());
                    GvNewVsOldOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvNewVsOldOrders.Rows[0].Cells[0].Text = "No Orders Found.";
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        private void BindSalesByDelivberyDate()
        {
            try
            {

                var dsOrders = OrderDL.Ins.GetDaywiseOrderByDelivberyDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    btnExcel.Visible = true;
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                }
                else
                {
                    btnExcel.Visible = false;
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                    var colCount = GvNewVsOldOrders.Rows[0].Cells.Count;
                    GvNewVsOldOrders.Rows[0].Cells.Clear();
                    GvNewVsOldOrders.Rows[0].Cells.Add(new TableCell());
                    GvNewVsOldOrders.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvNewVsOldOrders.Rows[0].Cells[0].Text = "No Orders Found.";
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
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " Daywise-Order-Flow-With-Revenue.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvNewVsOldOrders.AllowPaging = false;
            if (Session["ExporttoExcel"].ToString() == "DeliveryDate")
            {
                var dsOrders = OrderDL.Ins.GetDaywiseOrderByDelivberyDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                    //GvNewVsOldOrders.Columns[0].Visible = false;
                }
            }
            else if (Session["ExporttoExcel"].ToString() == "ReceivedDate")
            {
                var dsOrders = OrderDL.Ins.GetDaywiseOrderbyReceivedDate(txtStartDate.Text, txtEndDate.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvNewVsOldOrders.DataSource = dsOrders;
                    GvNewVsOldOrders.DataBind();
                    //GvNewVsOldOrders.Columns[0].Visible = false;
                }
            }
           
            //Change the Header Row back to white color
            GvNewVsOldOrders.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < GvNewVsOldOrders.HeaderRow.Cells.Count; i++)
            {

                GvNewVsOldOrders.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GvNewVsOldOrders.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvNewVsOldOrders.Rows.Count; j++)
            {
                GvNewVsOldOrders.Rows[j].Style.Add("background-color", "#FFFFFF");
                GvNewVsOldOrders.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GvNewVsOldOrders.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GvNewVsOldOrders.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}