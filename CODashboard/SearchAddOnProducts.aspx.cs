using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class SearchAddOnProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {

                    if (!IsPostBack)
                    {
                        BindDdlSubCategories();
                        if (ddlSubCategroyName.SelectedIndex != 0)
                        {
                            GVProducts.Visible = true;
                            BindProducts();
                        }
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
                var dsSubCategoryName = SubCategoryDL.Ins.SelectSubCategoriesBySubCategoryName();
                if (dsSubCategoryName.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = dsSubCategoryName;
                    ddlSubCategroyName.DataTextField = "subcategoryname";
                    ddlSubCategroyName.DataValueField = "SubCategoryId";
                    ddlSubCategroyName.DataBind();
                }
                ddlSubCategroyName.Items.Insert(0, "Select SubCategoryName");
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
                var ds = SubCategoryDL.Ins.BindSubCategoriesforAdmin(Convert.ToInt32(ddlSubCategroyName.SelectedValue));
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    GVProducts.DataSource = ds.Tables[0];
                    GVProducts.DataBind();
                    var colCount = GVProducts.Rows[0].Cells.Count;
                    GVProducts.Rows[0].Cells.Clear();
                    GVProducts.Rows[0].Cells.Add(new TableCell());
                    GVProducts.Rows[0].Cells[0].ColumnSpan = colCount;
                    GVProducts.Rows[0].Cells[0].Text = "No Products Found.";
                }
                else
                {
                    GVProducts.DataSource = ds;
                    GVProducts.DataBind();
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


        protected void GVProducts_SelectedIndexChanged(object sender, EventArgs e)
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


        protected void GVProducts_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Status")
                {

                    var ds =
                        ProductDl.Ins.SelectAddonProductsByProductId(e.CommandArgument.ToString());
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        var dr = ds.Tables[0].Select("AddOnProductId='" + e.CommandArgument + "'");
                        foreach (var row in dr)
                        {
                            if (Convert.ToInt32(row["Status"]) == 1)
                            {
                                const int status = 0;
                                ProductDl.Ins.UpdateProductStatusByAddonProductId(e.CommandArgument.ToString(), status);
                            }
                            else
                            {
                                const int status = 1;
                                ProductDl.Ins.UpdateProductStatusByAddonProductId(e.CommandArgument.ToString(), status);
                            }
                        }
                        BindProducts();
                    }

                }
                if (e.CommandName == "EditRow")
                {
                    string[] arg = new string[2];
                    arg = e.CommandArgument.ToString().Split(';');
                    string ProductId = Convert.ToString(arg[0]);
                    string ProductName = arg[1];
                    Response.Redirect("ManageAddonProduct.aspx?ProductId=" + ProductId + "&UserName=" + ProductName, false);
                }
                if (e.CommandName == "DeleteRow")
                {
                    var id = Convert.ToString(e.CommandArgument.ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >returnconfirm('Are You Sure To Delete the {0} record');</script>",
                                                        false);
                    ProductDl.Ins.DeleteAddonproductByProductid(id);
                    BindProducts();
                }
            }



            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSeachProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProduct.Text != string.Empty)
                {
                    var ds = ProductDl.Ins.SelectAddonProductsByProductId(txtSearchProduct.Text);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        GVProducts.Visible = true;
                        GVProducts.DataSource = ds;
                        GVProducts.DataBind();
                        txtSearchProduct.Text = "";
                    }
                    else
                    {
                        GVProducts.Visible = false;
                        txtSearchProduct.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert(' ProductId does not exists');</script>",
                                                            false);
                    }
                }

                else
                {
                    GVProducts.Visible = false;
                    txtSearchProduct.Text = "";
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
    }
}