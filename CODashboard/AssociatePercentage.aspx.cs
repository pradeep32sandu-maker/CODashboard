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
    public partial class AssociatePercentage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 33 &&
                        Session["PermissionString"].ToString().Substring(33 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            GetallAssociates();
                            Bindcheckboxlist();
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

        protected void Bindcheckboxlist()
        {
            try
            {
                var chebx = SubCategoryDL.Ins.SelectSubCategories();
                if (chebx.Tables[0].Rows.Count > 0)
                {
                    chebx.Tables[0].Rows.Add(-1,1, "DeliveryCharges");
                    chebx.Tables[0].Rows.Add(-2,1, "AddOns");
                    chkblist.DataSource = chebx;

                    chkblist.DataTextField = chebx.Tables[0].Columns["SubCategoryName"].ToString();
                    chkblist.DataValueField = chebx.Tables[0].Columns["SubCategoryId"].ToString();
                    chkblist.DataBind();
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
                    ddlAssociate.DataValueField = "AssociateId";
                    ddlAssociate.DataBind();
                    ddlAssociate.Items.Insert(0, "Select Associate");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlAssociate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlAssociate.SelectedItem.Value != "Select Associate")
                {
                    gvSubCategories.Visible = true;
                    lblMsg.Visible = false;
                    lblassociate.Visible = false;
                    lblMessage.Visible = false;
                    BindgvSubCategories();
                }
                else
                {
                    lblMessage.Visible = false;
                    lblassociate.Visible = true;
                    gvSubCategories.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindgvSubCategories()
        {
            try
            {
                if (ddlAssociate.SelectedItem.Value != "Select Associate")
                {
                    var ds = SubCategoryDL.Ins.SelectSubCategoriesByAssociateId(Convert.ToInt32(ddlAssociate.SelectedValue));
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                        gvSubCategories.DataSource = ds;
                        gvSubCategories.DataBind();
                        var colCount = gvSubCategories.Rows[0].Cells.Count;
                        gvSubCategories.Rows[0].Cells.Clear();
                        gvSubCategories.Rows[0].Cells.Add(new TableCell());
                        gvSubCategories.Rows[0].Cells[0].ColumnSpan = colCount;
                        gvSubCategories.Rows[0].Cells[0].Text = "No SubCategories Found.";
                        lblCityName.Text = "";
                    }
                    else
                    {
                        gvSubCategories.DataSource = ds;
                        gvSubCategories.DataBind();
                        lblCityName.Text = "Delivery Cities : " + ds.Tables[0].Rows[0]["CityNames"].ToString();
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
                    // If Associate Id not selected then validation message will display
                    if (ddlAssociate.SelectedItem.Value != "Select Associate")
                    {
                        var checkboxlist = "";
                        var checkboxlistname = "";
                        for (var i = 0; i <= chkblist.Items.Count - 1; i++)
                        {
                            if (chkblist.Items[i].Selected)
                            {
                                checkboxlist = chkblist.Items[i].Value;
                                checkboxlistname = chkblist.Items[i].Text;

                                //Validating Category and Dates
                                DataSet dsRecords = ProductDl.Ins.ValidateAssociatePercentage(Convert.ToInt32(ddlAssociate.SelectedValue), Convert.ToInt32(checkboxlist).ToString(),
                                                           txtStartDate.Text, txtEndDate.Text);

                                // If Success Insert record else skip that record and show alert message
                                if (dsRecords.Tables[0].Rows.Count == 0)
                                {
                                    ProductDl.Ins.addAssociatePercentage(Convert.ToInt32(ddlAssociate.SelectedValue), ddlAssociate.SelectedItem.Text, Convert.ToInt32(checkboxlist).ToString(), Convert.ToDecimal(txtPercentage.Text),
                                                               txtStartDate.Text, txtEndDate.Text, checkboxlistname);
                                }
                                else
                                {
                                    strErrors = strErrors + checkboxlistname + " , ";
                                }

                            }
                        }
                        lblMessage.Visible = true;
                        lblMessage.Text = "Percentage Added Successfully !";
                        //ddlAssociate.SelectedIndex = 0;
                        txtPercentage.Text = "";
                        chkblist.SelectedIndex = -1;
                        //Bindcheckboxlist();
                        BindgvSubCategories();
                        if (!string.IsNullOrEmpty(strErrors))
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = strErrors + " Percentage(s) Not Added ! Please change the 'From Date'";
                        }
                    }
                    else
                    {
                        lblassociate.Visible = true;
                        ddlAssociate.SelectedIndex = 0;
                    }
                }
                else
                {
                    lblstartdate.Visible = false;
                    lblenddate.Visible = false;
                    DateTime startdate = DateTime.ParseExact(Session["StartDate"].ToString(), "MM/dd/yyyy", null);
                    DateTime enddate = DateTime.ParseExact(Session["EndDate"].ToString(), "MM/dd/yyyy", null);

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

                            ProductDl.Ins.UpdateAssociatePercentageDatebySNo(Convert.ToInt32(Session["SNo"]), txtEndDate.Text, Session["userName"].ToString());

                            txtSubCategoryName.Visible = false;
                            subcategorychck.Visible = true;
                            lblMsg.Text = "Updated Successfully";
                            lblMsg.Visible = true;
                            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = txtSubCategoryName.Text = string.Empty;
                            btnAdd.Text = "ADD";
                            BindgvSubCategories();
                        }

                    }
                    else

                    //if(txtPercentage.Text!= Session["Percentage"].ToString())
                    {

                        int result = DateTime.Compare(enddate, Convert.ToDateTime(txtEndDate.Text));
                        if (result >= 0)

                        //if (Convert.ToDateTime(txtEndDate.Text) <= enddate)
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
                            ProductDl.Ins.UpdateAssociatePercentagebySubCatID(Convert.ToInt32(ddlAssociate.SelectedValue), ddlAssociate.SelectedItem.Text, Convert.ToInt32(ViewState["SubCategoryID"].ToString()),
                                                      Convert.ToDecimal(txtPercentage.Text), txtStartDate.Text, txtEndDate.Text, Session["userName"].ToString(), txtSubCategoryName.Text);

                            txtSubCategoryName.Visible = false;
                            subcategorychck.Visible = true;
                            lblMsg.Text = "Updated Successfully";
                            lblMsg.Visible = true;
                            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = txtSubCategoryName.Text = string.Empty;
                            btnAdd.Text = "ADD";
                            BindgvSubCategories();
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

        protected void gvSubCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    lblMessage.Visible = false;
                    txtSubCategoryName.Visible = true;
                    subcategorychck.Visible = false;

                    ViewState["S.No"] = Convert.ToInt32(e.CommandArgument.ToString());

                    ds = SubCategoryDL.Ins.SelectAllAssociatePercentageSubCategories(Convert.ToInt32(e.CommandArgument.ToString()));
                    var dr = ds.Tables[0].Select("sno='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        ViewState["SubCategoryID"] = r["SubCategoryID"].ToString();
                        ddlAssociate.SelectedValue = r["AssociateId"].ToString();
                        txtSubCategoryName.Text = r["SubCategoryName"].ToString();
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

        protected void btnreset_Click(object sender, EventArgs e)
        {
            txtPercentage.Text = txtStartDate.Text = txtEndDate.Text = txtSubCategoryName.Text = string.Empty;
            ddlAssociate.SelectedIndex = 0;
            txtSubCategoryName.Visible = false;
            subcategorychck.Visible = true;
            chkblist.Items.Clear();
            Bindcheckboxlist();
            gvSubCategories.Visible = false;
            lblMessage.Visible = false;
            btnAdd.Text = "ADD";
            lblMsg.Visible = false;
            lblenddate.Visible = false;
            lblstartdate.Visible = false;
        }

        protected void txtSubCategoryName_TextChanged(object sender, EventArgs e)
        {

        }

      
    }
}