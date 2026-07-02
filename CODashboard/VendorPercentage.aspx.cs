using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class VendorPercentage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 34 &&
                        Session["PermissionString"].ToString().Substring(34 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            SelectAllBrands();
                            txtStartDate.Text = DateTime.Today.Date.ToString("MM/dd/yyyy");
                            txtEndDate.Text = DateTime.Today.Date.ToString("MM/dd/yyy");
                            btnreset.Visible = true;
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


        protected void ddlBrands_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlBrands.SelectedItem.Value != "Select Brand Name")
                {
                    gvSubCategories.Visible = true;
                    lblMsg.Visible = false;
                    lblvendor.Visible = false;
                    lblMessage.Visible = false;
                    BindgvVendorpercentage();
                }
                else
                {
                    lblMessage.Visible = false;
                    lblvendor.Visible = true;
                    gvSubCategories.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindgvVendorpercentage()
        {
            try
            {
                if (ddlBrands.SelectedItem.Value != "Select Brand Name")
                {
                    var ds = SubCategoryDL.Ins.SelectVendorPercentageByBrandId(Convert.ToInt32(ddlBrands.SelectedValue));
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                        gvSubCategories.DataSource = ds;
                        gvSubCategories.DataBind();
                        var colCount = gvSubCategories.Rows[0].Cells.Count;
                        gvSubCategories.Rows[0].Cells.Clear();
                        gvSubCategories.Rows[0].Cells.Add(new TableCell());
                        gvSubCategories.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvSubCategories.Rows[0].Cells[0].Text = "No Records Found.";
                    }
                    else
                    {
                        gvSubCategories.DataSource = ds;
                        gvSubCategories.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Addpercentage()
        {
            try
            {
                if (btnAdd.Text == "ADD")
                {
                    string strErrors = string.Empty;
                    // If Brand Id not selected then validation message will display
                    if (ddlBrands.SelectedItem.Value != "Select Brand Name")
                    {

                        //Validating Brand and Dates
                        DataSet dsRecords = ProductDl.Ins.ValidateVendorPercentage(Convert.ToInt32(ddlBrands.SelectedValue), txtStartDate.Text, txtEndDate.Text);

                        // If Success Insert record else skip that record and show alert message
                        if (dsRecords.Tables[0].Rows.Count == 0)
                        {
                            ProductDl.Ins.addVendorPercentage(Convert.ToInt32(ddlBrands.SelectedValue), ddlBrands.SelectedItem.Text, Convert.ToDecimal(txtPercentage.Text),
                                                       txtStartDate.Text, txtEndDate.Text);
                        }
                        else
                        {
                            strErrors = strErrors + " , ";
                        }

                        lblMessage.Visible = true;
                        lblMessage.Text = "Percentage Added Successfully !";
                        //ddlAssociate.SelectedIndex = 0;
                        txtPercentage.Text = "";
                        BindgvVendorpercentage();
                        if (!string.IsNullOrEmpty(strErrors))
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = strErrors + " Percentage(s) Not Added ! Please change the 'From Date'";
                        }
                    }
                    else
                    {
                        lblvendor.Visible = true;
                        ddlBrands.SelectedIndex = 0;
                    }
                }
                else
                {
                    lblstartdate.Visible = false;
                    lblenddate.Visible = false;
                    DateTime startdate = Convert.ToDateTime(Session["StartDate"]);
                    DateTime enddate = Convert.ToDateTime(Session["EndDate"]);

                    // Checking Percentage is changed or not

                    if (txtPercentage.Text == Session["Percentage"].ToString())
                    {
                        if (txtStartDate.Text != Session["StartDate"].ToString())
                        {
                            lblstartdate.Visible = true;
                            lblstartdate.Text = "From-Date doesn't change";
                            txtStartDate.Text = Session["StartDate"].ToString();
                        }
                        else if (txtEndDate.Text == Session["EndDate"].ToString())
                        {
                            lblenddate.Visible = true;
                            lblenddate.Text = "To-Date sholud not be same as previous To-Date";
                            txtEndDate.Text = Session["EndDate"].ToString();
                        }
                        else // Updating To-Date with same percentage
                        {

                            ProductDl.Ins.UpdateVendorPercentageDatebySNo(Convert.ToInt32(Session["SNo"]), txtEndDate.Text, "Admin");

                            lblMsg.Text = "Updated Successfully";
                            lblMsg.Visible = true;
                            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = string.Empty;
                            btnAdd.Text = "ADD";
                            BindgvVendorpercentage();
                        }

                    }
                    else
                    {
                        int result = DateTime.Compare(enddate, Convert.ToDateTime(txtEndDate.Text));
                        if (result >= 0)
                        {
                            lblenddate.Visible = true;
                            lblenddate.Text = "Before updating the percentage please change the previous record of To-Date with today's before date";
                            txtPercentage.Text = Session["Percentage"].ToString();
                            txtStartDate.Text = Session["StartDate"].ToString();
                            txtEndDate.Text = Session["EndDate"].ToString();
                        }
                        else if (txtStartDate.Text == Session["StartDate"].ToString())
                        {
                            lblstartdate.Visible = true;
                            lblstartdate.Text = "From-Date should not be same as previous date. Please change the date with today's date";
                        }
                        else  // Inserting a New Record
                        {
                            ProductDl.Ins.UpdateVendorPercentagebyBrandID(Convert.ToInt32(ddlBrands.SelectedValue), ddlBrands.SelectedItem.Text, Convert.ToDecimal(txtPercentage.Text), txtStartDate.Text, txtEndDate.Text, Session["userName"].ToString());

                            lblMsg.Text = "Updated Successfully";
                            lblMsg.Visible = true;
                            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = string.Empty;
                            btnAdd.Text = "ADD";
                            BindgvVendorpercentage();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx", false);
            }
        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Addpercentage();
        }
        protected void btnreset_Click(object sender, EventArgs e)
        {
            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = string.Empty;
            ddlBrands.SelectedIndex = 0;
            gvSubCategories.Visible = false;
            lblMessage.Visible = false;
            btnAdd.Text = "ADD";
            lblMsg.Visible = false;
            lblenddate.Visible = false;
            lblstartdate.Visible = false;
        }
        protected void gvSubCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    lblMessage.Visible = false;
                    ViewState["S.No"] = Convert.ToInt32(e.CommandArgument.ToString());
                    ds = SubCategoryDL.Ins.SelectAllVendorPercentage();
                    var dr = ds.Tables[0].Select("BrandId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        ViewState["BrandID"] = r["BrandId"].ToString();
                        txtPercentage.Text = r["Percentage"].ToString();
                        txtStartDate.Text = r["FromDate"].ToString();
                        txtEndDate.Text = r["ToDate"].ToString();

                        Session["StartDate"] = r["FromDate"].ToString();
                        Session["EndDate"] = r["ToDate"].ToString();
                        Session["Percentage"] = r["Percentage"].ToString();
                        Session["SNo"] = r["SNo"].ToString();
                    }
                    btnAdd.Text = "UPDATE";
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
            finally
            {
                ds.Clear();
            }
        }
    }
}