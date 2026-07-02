using System;
using System.IO;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class VendorInvoice : System.Web.UI.Page
    {
        decimal totalPrice = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 36 &&
                        Session["PermissionString"].ToString().Substring(36 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            SelectAllBrands();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            btnExport.Visible = false;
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

        private void SelectAllBrands()
        {
            try
            {
                var ds = AdminDL.Ins.SelectAllBrands();
                if (ds.Tables[0].Rows.Count <= 0) return;
                ddlBrands.DataSource = ds;
                ddlBrands.DataTextField = "BrandName";
                ddlBrands.DataValueField = "BrandId";
                ddlBrands.DataBind();
                ddlBrands.Items.Insert(0, "Select Brand Name");

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void btnInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlBrands.SelectedItem.Value != "Select Brand Name")
                {
                    btnExport.Visible = true;
                    lblassociate.Visible = false;
                    var dsVendorInvoice = AdminDL.Ins.GetInvoicebyVendor(txtStartDate.Text, txtEndDate.Text, Convert.ToInt32(ddlBrands.SelectedValue));
                    if (dsVendorInvoice.Tables[0].Rows.Count > 0)
                    {
                        double amount = 0;
                        for (int i = 0; i < dsVendorInvoice.Tables[0].Rows.Count; i++)
                        {
                            amount = amount + Convert.ToDouble(dsVendorInvoice.Tables[0].Rows[i].ItemArray[12].ToString());
                        }
                        lblttlamnt.Text = amount.ToString(CultureInfo.InvariantCulture);
                        Label4.Visible = true;
                        lblttlamnt.Visible = true;
                        gvOrdersInvoice.Visible = true;
                        gvOrdersInvoice.DataSource = dsVendorInvoice;
                        gvOrdersInvoice.DataBind();
                    }
                    else
                    {
                        dsVendorInvoice.Tables[0].Rows.Add(dsVendorInvoice.Tables[0].NewRow());
                        gvOrdersInvoice.DataSource = dsVendorInvoice;
                        gvOrdersInvoice.DataBind();
                        var colCount = gvOrdersInvoice.Rows[0].Cells.Count;
                        gvOrdersInvoice.Rows[0].Cells.Clear();
                        gvOrdersInvoice.Rows[0].Cells.Add(new TableCell());
                        gvOrdersInvoice.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvOrdersInvoice.Rows[0].Cells[0].Text = "No Orders Found.";
                        gvOrdersInvoice.Visible = true;
                        btnExport.Visible = false;
                        Label4.Visible = false;
                        lblttlamnt.Visible = false;
                    }
                }
                else
                {
                    btnExport.Visible = false;
                    lblassociate.Visible = true;
                    lblassociate.Text = "Please Select Brand";
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            string todaydate = DateTime.Today.Date.ToString("dd/MM/yyyy");
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + ddlBrands.SelectedItem.Text + " Invoice " + (todaydate) + ".xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gvOrdersInvoice.AllowPaging = false;
            var dsVendorInvoice = AdminDL.Ins.GetInvoicebyVendor(txtStartDate.Text, txtEndDate.Text, Convert.ToInt32(ddlBrands.SelectedValue));
            if (dsVendorInvoice.Tables[0].Rows.Count > 0)
            {
                gvOrdersInvoice.Visible = true;
                gvOrdersInvoice.DataSource = dsVendorInvoice;
                gvOrdersInvoice.DataBind();
                gvOrdersInvoice.Columns[0].Visible = false;
            }
            //Change the Header Row back to white color
            gvOrdersInvoice.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < gvOrdersInvoice.HeaderRow.Cells.Count; i++)
            {
                gvOrdersInvoice.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            }
            gvOrdersInvoice.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
        protected void gvOrdersInvoice_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblPrice = (Label)e.Row.FindControl("lblPrice");
                if (lblPrice.Text != "")
                {
                    decimal price = Decimal.Parse(lblPrice.Text);
                    totalPrice += price;
                }
                else
                {
                    totalPrice = 0;
                }
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lblTotalPrice = (Label)e.Row.FindControl("lblTotalPrice");

                lblTotalPrice.Text = "Total Amount : " + totalPrice.ToString();
            }
        }
    }
}