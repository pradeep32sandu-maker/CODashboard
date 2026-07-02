using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class SearchProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 26 &&
                        Session["PermissionString"].ToString().Substring(26 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindDdlSubCategories();

                            if (ddlSubCategroyName.SelectedIndex != 0)
                            {
                                BindProducts();
                            }
                        }
                        if (ddlSubCategroyName.SelectedIndex != 0)
                        {
                            txtsort.Visible = true;
                            BindProducts();
                        }
                        else
                        {
                            txtsort.Visible = false;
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

        private void BindDdlSubCategories()
        {
            try
            {
                DataSet dsSubSubCategoryName = SubCategoryDL.Ins.BindDropdownSubCategories();
                if (dsSubSubCategoryName.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = dsSubSubCategoryName;
                    ddlSubCategroyName.DataTextField = "SubCatName";
                    ddlSubCategroyName.DataValueField = "SubCategoryID";
                    ddlSubCategroyName.DataBind();
                }
                ddlSubCategroyName.Items.Insert(0, "Select SubCategoryName");
                ddlSubCategroyName.Items.Insert(1, "All");
                ddlSubCategroyName.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindProducts()
        {
            try
            {
                if (ddlSubCategroyName.SelectedIndex != 0)
                {
                    DataSet ds = null;
                    if (ddlSubCategroyName.SelectedIndex == 1)
                    {
                        ds = ProductDl.Ins.SelectAdminProductsBySubCategoryId(200000);
                        {
                            GDAllProducts.Visible = true;
                            GVProducts.Visible = false;
                            GDAllProducts.DataSource = ds.Tables[0];
                            GDAllProducts.DataBind();
                        }
                    }
                    else
                    {
                        GDAllProducts.Visible = false;
                        GVProducts.Visible = true;
                        ds = ProductDl.Ins.SelectAdminProductsBySubCategoryId(Convert.ToInt32(ddlSubCategroyName.SelectedValue));

                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                            GVProducts.DataSource = ds.Tables[0];
                            GVProducts.DataBind();
                            int colCount = GVProducts.Rows[0].Cells.Count;
                            GVProducts.Rows[0].Cells.Clear();
                            GVProducts.Rows[0].Cells.Add(new TableCell());
                            GVProducts.Rows[0].Cells[0].ColumnSpan = colCount;
                            GVProducts.Rows[0].Cells[0].Text = "No Products Found.";
                        }
                        else
                        {
                            GVProducts.DataSource = ds;
                            if (Session["UserType"].ToString() == "Officer")
                            {
                                GVProducts.Columns[8].Visible = false;
                                GVProducts.Columns[9].Visible = false;
                            }
                            else
                            {
                                GVProducts.Columns[8].Visible = true;
                                GVProducts.Columns[9].Visible = true;
                            }
                            GVProducts.DataBind();
                        }
                    }
                }
                else
                {
                    DataSet ds = ProductDl.Ins.SelectProductsByProductId(hdftxtid.Value);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        GVProducts.Visible = true;
                        GVProducts.DataSource = ds;
                        if (Session["UserType"].ToString() == "Officer")
                        {
                            GVProducts.Columns[8].Visible = false;
                            GVProducts.Columns[9].Visible = false;
                        }
                        else
                        {
                            GVProducts.Columns[8].Visible = true;
                            GVProducts.Columns[9].Visible = true;
                        }
                        GVProducts.DataBind();
                        txtSearchProduct.Text = "";
                    }
                    else
                    {
                        GVProducts.Visible = false;
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert(' ProductId does not exists');</script>",
                                                            false);
                    }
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
                GVProducts.Visible = true;
                if (ddlSubCategroyName.SelectedIndex != 0)
                {
                    BindProducts();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void btnSeachProduct_Click1(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProduct.Text != string.Empty)
                {
                    hdftxtid.Value = txtSearchProduct.Text;
                    DataSet ds = ProductDl.Ins.SelectProductsByProductId(txtSearchProduct.Text);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        GVProducts.Visible = true;
                        GVProducts.DataSource = ds;
                        if (Session["UserType"].ToString() == "Officer")
                        {
                            GVProducts.Columns[8].Visible = false;
                            GVProducts.Columns[9].Visible = false;
                        }
                        else
                        {
                            GVProducts.Columns[8].Visible = true;
                            GVProducts.Columns[9].Visible = true;
                        }
                        GVProducts.DataBind();
                        txtSearchProduct.Text = "";
                    }
                    else
                    {
                        GVProducts.Visible = false;
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert(' ProductId does not exists');</script>",
                                                            false);
                    }
                }
                else
                {
                    GVProducts.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Enter ProductId');</script>",
                                                        false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void GVProducts_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Status")
                {

                    ProductDl.Ins.UpdateProductStatusByProductId(e.CommandArgument.ToString());

                    BindProducts();
                }

                if (e.CommandName == "EditRow")
                {
                    string productid = e.CommandArgument.ToString();
                    Response.Redirect("ManageProducts.aspx?ProductId=" + productid + "", false);
                }
                if (e.CommandName == "DeleteRow")
                {
                    string id = Convert.ToString(e.CommandArgument.ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >returnconfirm('Are You Sure To Delete the {0} record');</script>",
                                                        false);
                    ProductDl.Ins.DeleteSubcatagoryByProductid(id);
                    BindProducts();
                }
                if (e.CommandName == "TopSelling")
                {
                    DataSet ds =
                        ProductDl.Ins.SelectProductsBySubCategoryId(
                            Convert.ToInt32(ddlSubCategroyName.SelectedValue));
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        DataRow[] dr = ds.Tables[0].Select("ProductId='" + e.CommandArgument + "'");
                        foreach (DataRow row in dr)
                        {
                            if (Convert.ToInt32(row["Bestselling"].ToString()) == 1)
                            {
                                const int bestsel = 0;

                                ProductDl.Ins.UpdateBestselByProductId(e.CommandArgument.ToString(), bestsel);
                            }
                            else
                            {
                                const int bestsel = 1;
                                ProductDl.Ins.UpdateBestselByProductId(e.CommandArgument.ToString(), bestsel);
                            }
                        }
                        BindProducts();
                    }
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void GVProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GVProducts.PageIndex = e.NewPageIndex;
                BindProducts();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void BindActive()
        {
            try
            {
                if (ddlsort.SelectedValue == "Active")
                {
                    const int status = 1;
                    var ds = ProductDl.Ins.SortingbyStatus(status, Convert.ToInt32(ddlSubCategroyName.SelectedValue));
                    GVProducts.DataSource = ds;
                    if (Session["UserType"].ToString() == "Officer")
                    {
                        GVProducts.Columns[8].Visible = false;
                        GVProducts.Columns[9].Visible = false;
                    }
                    else
                    {
                        GVProducts.Columns[8].Visible = true;
                        GVProducts.Columns[9].Visible = true;
                    }
                    GVProducts.DataBind();
                }
                else if (ddlsort.SelectedValue == "Inactive")
                {
                    const int status = 0;
                    var ds = ProductDl.Ins.SortingbyStatus(status, Convert.ToInt32(ddlSubCategroyName.SelectedValue));
                    GVProducts.DataSource = ds;
                    if (Session["UserType"].ToString() == "Officer")
                    {
                        GVProducts.Columns[8].Visible = false;
                        GVProducts.Columns[9].Visible = false;
                    }
                    else
                    {
                        GVProducts.Columns[8].Visible = true;
                        GVProducts.Columns[9].Visible = true;
                    }
                    GVProducts.DataBind();
                }
                else
                {
                    BindProducts();
                }
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ddlsort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindActive();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void gdvViewProductsByInv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gdvViewProductsByInv.PageIndex = e.NewPageIndex;

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gdvViewProductsByInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    Response.Redirect("ManageProducts.aspx?ProductId=" + e.CommandArgument + "");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}