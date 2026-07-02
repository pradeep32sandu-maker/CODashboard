using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using ProjectDL;
using System.IO;

namespace CODashboard
{
    public partial class HomeProductsSalesPerformance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 24 &&
                        Session["PermissionString"].ToString().Substring(24 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            rdoRecivedDate.Checked = true;
                            GetallAssociates();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            txtBStartDate.Text = DateTime.Today.Date.AddDays(-1).ToString("MM/dd/yyy");
                            txtBEndDate.Text = DateTime.Today.Date.AddDays(-1).ToString("MM/dd/yyy");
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
                    ddlAssociate.DataSource = dsAssociate;
                    ddlAssociate.DataTextField = "AssociateName";
                    ddlAssociate.DataValueField = "Username";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Add("Outside Associate");
                    ddlAssociate.Items.Add("Other Countries");
                    ddlAssociate.Items.Insert(0, "All");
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
                if (ddlCategory.SelectedItem.Text != "Select Category")
                {
                    if (!string.IsNullOrEmpty(txtEndDate.Text) && !string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtBStartDate.Text) && !string.IsNullOrEmpty(txtBEndDate.Text))
                    {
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
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Select Date');</script>", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                  "<script language='javascript' type='text/javascript' >alert('Please Select Category');</script>",
                                                                  false);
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

                var dsOrders = OrderDL.Ins.GetHomePageSales(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlCategory.SelectedValue, ddlAssociate.SelectedItem.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvHomePageSales.DataSource = dsOrders;
                    GvHomePageSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvHomePageSales.DataSource = dsOrders;
                    GvHomePageSales.DataBind();
                    var colCount = GvHomePageSales.Rows[0].Cells.Count;
                    GvHomePageSales.Rows[0].Cells.Clear();
                    GvHomePageSales.Rows[0].Cells.Add(new TableCell());
                    GvHomePageSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvHomePageSales.Rows[0].Cells[0].Text = "No Orders Found.";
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

                var dsOrders = OrderDL.Ins.GetHomePageSalesByReceivedDate(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlCategory.SelectedValue, ddlAssociate.SelectedItem.Text);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvHomePageSales.DataSource = dsOrders;
                    GvHomePageSales.DataBind();
                }
                else
                {
                    dsOrders.Tables[0].Rows.Add(dsOrders.Tables[0].NewRow());
                    GvHomePageSales.DataSource = dsOrders;
                    GvHomePageSales.DataBind();
                    var colCount = GvHomePageSales.Rows[0].Cells.Count;
                    GvHomePageSales.Rows[0].Cells.Clear();
                    GvHomePageSales.Rows[0].Cells.Add(new TableCell());
                    GvHomePageSales.Rows[0].Cells[0].ColumnSpan = colCount;
                    GvHomePageSales.Rows[0].Cells[0].Text = "No Orders Found.";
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
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", " HomePageSale.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvHomePageSales.AllowPaging = false;
            var dsOrders = OrderDL.Ins.GetHomePageSales(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlCategory.SelectedValue, ddlAssociate.SelectedValue);
            if (dsOrders.Tables[0].Rows.Count > 0)
            {
                GvHomePageSales.DataSource = dsOrders;
                GvHomePageSales.DataBind();
                GvHomePageSales.Columns[0].Visible = false;
            }
            //Change the Header Row back to white color
            GvHomePageSales.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < GvHomePageSales.HeaderRow.Cells.Count; i++)
            {

                GvHomePageSales.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GvHomePageSales.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvHomePageSales.Rows.Count; j++)
            {
                GvHomePageSales.Rows[j].Style.Add("background-color", "#FFFFFF");
                GvHomePageSales.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GvHomePageSales.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GvHomePageSales.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
    }
}