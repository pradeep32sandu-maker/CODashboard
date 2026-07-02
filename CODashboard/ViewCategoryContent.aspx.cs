using ProjectDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CODashboard
{
    public partial class ViewCategoryContent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 18 &&
                        Session["PermissionString"].ToString().Substring(18 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            txtSubcategoryName.Visible = false;
                            txtSubcategoryName.Text = "";
                            BindDDlSubCategories();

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

        private void BindgvCityWiseSubCategoryContent()
        {
            try
            {
                var ds = CategoryDl.Ins.SelectCityWiseCategoryContent(Convert.ToInt32(Session["SubCategoryId"].ToString()));
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    gvCityWiseSubCategoryContent.DataSource = ds;
                    gvCityWiseSubCategoryContent.DataBind();
                    var colCount = gvCityWiseSubCategoryContent.Rows[0].Cells.Count;
                    gvCityWiseSubCategoryContent.Rows[0].Cells.Clear();
                    gvCityWiseSubCategoryContent.Rows[0].Cells.Add(new TableCell());
                    gvCityWiseSubCategoryContent.Rows[0].Cells[0].ColumnSpan = colCount;
                    gvCityWiseSubCategoryContent.Rows[0].Cells[0].Text = "No City Based Content Found.";
                }
                else
                {
                    gvCityWiseSubCategoryContent.DataSource = ds;
                    gvCityWiseSubCategoryContent.DataBind();
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        private void BindDDlSubCategories()
        {
            try
            {
                var ds = CategoryDl.Ins.SelectAllCategories();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = ds;
                    ddlSubCategroyName.DataTextField = "CategoryName";
                    ddlSubCategroyName.DataValueField = "CategoryId";
                    ddlSubCategroyName.DataBind();
                    ddlSubCategroyName.Items.Insert(0, "Select Category Name");
                }
                else
                {
                    ddlSubCategroyName.Items.Insert(0, "Select Category Name");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlSubCategroyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlSubCategroyName.SelectedIndex == 0) return;
                var dsSubCategoryName = CategoryDl.Ins.SelectAllCategories();
                if (dsSubCategoryName.Tables[0].Rows.Count != 0)
                {
                    tdProducts.Visible = true;
                    var datarow = dsSubCategoryName.Tables[0].Select("CategoryId='" + ddlSubCategroyName.SelectedValue + "'");
                    foreach (var r in datarow)
                    {
                        var Subcategoryid = r["CategoryId"].ToString();
                        txtSubcategoryName.Visible = true;
                        txtSubcategoryName.Text = ddlSubCategroyName.SelectedItem + "(" + Subcategoryid + ")";
                        Session["SubCategoryId"] = Subcategoryid.ToString();
                    }
                }

                BindgvCityWiseSubCategoryContent();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }
    }
}