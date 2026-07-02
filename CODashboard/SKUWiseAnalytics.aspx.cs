using ProjectDL;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class SKUWiseAnalytics : System.Web.UI.Page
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
                            GetallCategory();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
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

        private void GetallCategory()
        {
            try
            {
                DataSet dsCategory = CategoryDl.Ins.SelectAllCategories();
                if (dsCategory.Tables[0].Rows.Count > 0)
                {
                    ddlCategory.DataSource = dsCategory;
                    ddlCategory.DataTextField = "CategoryName";
                    ddlCategory.DataValueField = "CategoryId";
                    ddlCategory.DataBind();
                    ddlCategory.Items.Insert(0, "Select Category");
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
                    if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
                    {
                        if (rdoDeliveryDate.Checked)
                        {
                            BindSKUListByDeliveryDate();
                        }
                        else if (rdoRecivedDate.Checked)
                        {
                            BindSKUListByReceivedDate();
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

        private void BindSKUListByDeliveryDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetOrderProduct(txtStartDate.Text, txtEndDate.Text, ddlCategory.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvOrders.DataSource = dsOrders;
                    GvOrders.DataBind();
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
                    GvOrders.Rows[0].Cells[0].Text = "No Product Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindSKUListByReceivedDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetOrderProductByReceivedDate(txtStartDate.Text, txtEndDate.Text, ddlCategory.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    GvOrders.DataSource = dsOrders;
                    GvOrders.DataBind();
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
                    GvOrders.Rows[0].Cells[0].Text = "No Product Found.";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        public string Getfoldername(string str)
        {
            return "https://www.countryoven.com/ProductImages/small/" + str;
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "" + txtStartDate.Text + " to " + txtEndDate.Text + " Productlist.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GvOrders.AllowPaging = false;
            var dsOrders = new DataSet();
            if (rdoRecivedDate.Checked)
            {
                dsOrders = OrderDL.Ins.GetOrderProductByReceivedDate(txtStartDate.Text, txtEndDate.Text, ddlCategory.SelectedValue);
            }
            else
            {
                dsOrders = OrderDL.Ins.GetOrderProduct(txtStartDate.Text, txtEndDate.Text, ddlCategory.SelectedValue);
            }
            if (dsOrders.Tables[0].Rows.Count > 0)
            {
                GvOrders.DataSource = dsOrders;
                GvOrders.DataBind();
                GvOrders.Columns[0].Visible = false;
            }
            //Change the Header Row back to white color
            GvOrders.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < GvOrders.HeaderRow.Cells.Count; i++)
            {

                GvOrders.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                GvOrders.HeaderRow.Cells[i].Style.Add("Height", "50px");
            }
            for (int j = 0; j < GvOrders.Rows.Count; j++)
            {
                GvOrders.Rows[j].Style.Add("background-color", "#FFFFFF");
                GvOrders.Rows[j].Style.Add("BORDER-BOTTOM", "#aaccee 1px solid");
                GvOrders.Rows[j].Style.Add("BORDER-RIGHT", "#aaccee 1px solid");
            }
            GvOrders.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }

        protected void GvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GvOrders.PageIndex = e.NewPageIndex;
            if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
            {
                if (rdoDeliveryDate.Checked)
                {
                    BindSKUListByDeliveryDate();
                }
                else if (rdoRecivedDate.Checked)
                {
                    BindSKUListByReceivedDate();
                }

            }

        }
    }
}