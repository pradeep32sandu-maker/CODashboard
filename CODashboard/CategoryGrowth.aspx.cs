using ProjectDL;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;



namespace CODashboard
{
    public partial class CategoryGrowth : System.Web.UI.Page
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

        private void GetallCategory()
        {
            try
            {
                DataSet dsCategory = CategoryDl.Ins.SelectAllCategoriesStatus();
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
                if (ddlCategory.SelectedItem.Text != "Select Category" && txtEndDate.Text != string.Empty && txtStartDate.Text != string.Empty)
                {
                    if (rdoDeliveryDate.Checked || rdoRecivedDate.Checked)
                    {
                        if (rdoDeliveryDate.Checked)
                        {
                            BindCategoryGrowthByDeliveryDate();
                        }
                        else if (rdoRecivedDate.Checked)
                        {
                            BindCategoryGrowthByReceivedDate();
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

        private void BindCategoryGrowthByDeliveryDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetCategoryGroth(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlCategory.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    lblAtimeSpan.Text = txtStartDate.Text + " to " + txtEndDate.Text;
                    lblBtimeSpan.Text = txtBStartDate.Text + " to " + txtBEndDate.Text;
                    lblAqty.Text = dsOrders.Tables[0].Rows[0]["TotalOrders"].ToString();
                    lblBqty.Text = dsOrders.Tables[1].Rows[0]["TotalOrders"].ToString();
                    lblASales.Text = dsOrders.Tables[0].Rows[0]["Sales"].ToString();
                    lblBSales.Text = dsOrders.Tables[1].Rows[0]["Sales"].ToString();
                    lblGrowthQty.Text = dsOrders.Tables[2].Rows[0]["GrowthinQty"].ToString() + "&nbsp;%"; ;
                    lblGrowthSale.Text = dsOrders.Tables[2].Rows[0]["GrowthinSales"].ToString() + "&nbsp;%";

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindCategoryGrowthByReceivedDate()
        {
            try
            {
                var dsOrders = OrderDL.Ins.GetCategoryGrowthByReceivedDate(txtStartDate.Text, txtEndDate.Text, txtBStartDate.Text, txtBEndDate.Text, ddlCategory.SelectedValue);
                if (dsOrders.Tables[0].Rows.Count > 0)
                {
                    lblAtimeSpan.Text = txtStartDate.Text + " to " + txtEndDate.Text;
                    lblBtimeSpan.Text = txtBStartDate.Text + " to " + txtBEndDate.Text;
                    lblAqty.Text = dsOrders.Tables[0].Rows[0]["TotalOrders"].ToString();
                    lblBqty.Text = dsOrders.Tables[1].Rows[0]["TotalOrders"].ToString();
                    lblASales.Text = dsOrders.Tables[0].Rows[0]["Sales"].ToString();
                    lblBSales.Text = dsOrders.Tables[1].Rows[0]["Sales"].ToString();
                    lblGrowthQty.Text = dsOrders.Tables[2].Rows[0]["GrowthinQty"].ToString() + "&nbsp;%"; ;
                    lblGrowthSale.Text = dsOrders.Tables[2].Rows[0]["GrowthinSales"].ToString() + "&nbsp;%";

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void btnExcel_Click(object sender, EventArgs e)
        {
            Response.ContentType = "application/x-msexcel";
            Response.AddHeader("Content-Disposition", "attachment; filename=CategoryGrowth.xls");
            Response.ContentEncoding = Encoding.UTF8;
            StringWriter tw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(tw);
            tbl.RenderControl(hw);
            Response.Write(tw.ToString());
            Response.End();
        }
    }
}