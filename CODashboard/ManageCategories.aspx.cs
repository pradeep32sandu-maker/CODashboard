using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;


namespace CODashboard
{
    public partial class ManageCategories : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 19 &&
                        Session["PermissionString"].ToString().Substring(19 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindGvCategories();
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


        /// <summary>
        /// Binds all the categories to the GridView.
        /// </summary>
        private void BindGvCategories()
        {
            try
            {
                var dsCategory = CategoryDl.Ins.SelectAllCategories();
                if (dsCategory.Tables[0].Rows.Count > 0)
                {
                    gvCategories.DataSource = dsCategory;
                    gvCategories.DataBind();
                }
                else
                {
                    dsCategory.Tables[0].Rows.Add(dsCategory.Tables[0].NewRow());
                    gvCategories.Rows[0].Cells[0].Text = "No Categories Found";
                    gvCategories.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";
                var r = fupCategoryImage.FileName;
                var extension = Path.GetExtension(r);
                if (extension != null)
                {
                    var ext = extension.ToLower();

                    var ssavepath = ConfigurationManager.AppSettings["CategoryImagesPath"];
                    var categoryFile = fupCategoryImage.PostedFile;

                    if (txtCategoryName.Text != string.Empty)
                    {
                        if (fupCategoryImage.FileName != "")
                        {
                            if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                            {
                                var fileExtension = Path.GetExtension(categoryFile.FileName);
                                fupCategoryImage.PostedFile.SaveAs(
                                    Server.MapPath(ssavepath + ViewState["CategoryID"] + fileExtension));
                                CategoryDl.Ins.UpdateCategoriesByCategoryId(Convert.ToInt32(ViewState["CategoryID"].ToString()), fupCategoryImage.FileName, txtCategoryName.Text, txtSeoCategoryName.Text, Session["UserName"].ToString());
                                lblMsg.Text = "Category Updated Successfully";
                                lblMsg.Visible = true;
                                txtCategoryName.Text = "";
                                txtSeoCategoryName.Text = "";

                                btnUpdate.Visible = false;
                                btnAdd.Visible = true;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                    "<script language='javascript' type='text/javascript' >alert('Uplaod Only ImageFiles');</script>",
                                                                    false);
                            }
                        }
                        else
                        {
                            string fileExtension = Path.GetExtension(categoryFile.FileName);
                            //var dsCategory = CategoryDl.Ins.SearchCategoryNameWithOutId(txtCategoryName.Text);
                            //dsCategory = CategoryDl.Ins.SelectCategoryMaxID();
                            //var categoryId = dsCategory.Tables[0].Rows[0]["CategoryID"].ToString();
                            fupCategoryImage.PostedFile.SaveAs(
                                Server.MapPath(ssavepath + ViewState["CategoryID"] + fileExtension));
                            CategoryDl.Ins.UpdateCategoriesByCategoryId(Convert.ToInt32(ViewState["CategoryID"].ToString()), fupCategoryImage.FileName, txtCategoryName.Text, txtSeoCategoryName.Text,
                                Session["UserName"].ToString());
                            lblMsg.Text = "Category Updated Successfully";
                            lblMsg.Visible = true;
                            txtCategoryName.Text = "";
                            txtSeoCategoryName.Text = "";

                            btnUpdate.Visible = false;
                            btnAdd.Visible = true;
                        }
                    }
                }

                BindGvCategories();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("managecategories.aspx");
            try
            {
                txtCategoryName.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    var categoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["CategoryID"] = categoryId.ToString(CultureInfo.InvariantCulture);
                    var ds = CategoryDl.Ins.SelectCategoriesByCategoryId(categoryId);
                    txtCategoryName.Text = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                    txtSeoCategoryName.Text = ds.Tables[0].Rows[0]["SEOCategoryName"].ToString();
                    // txtKeywords.Text = ds.Tables[0].Rows[0]["CategoryMetaKeywords"].ToString();
                    // txtTitle.Text = ds.Tables[0].Rows[0]["CategoryTitle"].ToString();
                    // txtContent.Text = ds.Tables[0].Rows[0]["CategoryFooterDescription"].ToString();
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                }
                if (e.CommandName == "DeleteRow")
                 {
                    lblMsg.Text = "";
                    var categoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = CategoryDl.Ins.WithinCatSubCatExistsCantDeleted(categoryId);
                    if(ds.Tables[0].Rows.Count>0)
                    {
                        lblMsg1.Visible = true;
                        lblMsg1.Text = "Category Cannot be Deleted";
                    
                    }
                    else
                    {
                        ViewState["CategoryID"] = categoryId.ToString(CultureInfo.InvariantCulture);
                        CategoryDl.Ins.DeleteCategoriesByCategoryId(categoryId);
                        BindGvCategories();
                        lblMsg.Text = "Category Deleted Successfully";
                        lblMsg.Visible = true;
                        txtCategoryName.Text = "";
                        btnUpdate.Visible = false;
                        btnAdd.Visible = true;
                        lblMsg1.Visible = false;
                    }
                    
                }
                if (e.CommandName == "ViewSubCategories")
                {
                    var categoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    Response.Redirect("ManageSubCategories.aspx?CategoryId=" + categoryId + "", false);
                }
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    var categoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = CategoryDl.Ins.SelectAllCategories();
                    var dr = ds.Tables[0].Select("CategoryId='" + categoryId + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            
                            CategoryDl.Ins.UpdateCategoryStatusByCategoryid(categoryId, status, Session["UserName"].ToString());
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            CategoryDl.Ins.UpdateCategoryStatusByCategoryid(categoryId, status, Session["UserName"].ToString());
                        }
                    }
                }
                BindGvCategories();
            }
            catch (Exception ex)
            {
               Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
               Response.Redirect("ErrorMessage.aspx");

            }
        }

        protected void gvCategories_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvCategories.PageIndex = e.NewPageIndex;
                BindGvCategories();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";
                var r = fupCategoryImage.FileName;
                var extension = Path.GetExtension(r);
                if (extension != null)
                {
                    var ext = extension.ToLower();
                    if (fupCategoryImage.FileName == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Upload Image');</script>",
                                                            false);
                    }
                    else if (fupCategoryImage.FileName != "")
                    {
                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                        {
                            var dsCategory = CategoryDl.Ins.SearchCategoryNameWithOutId(txtCategoryName.Text);
                            if (dsCategory.Tables[0].Rows.Count == 1)
                            {
                                if (txtCategoryName.Text == dsCategory.Tables[0].Rows[0]["CategoryName"].ToString())
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                        "<script language='javascript' type='text/javascript' >alert('CategoryName Already Exists');</script>",
                                                                        false);
                                }
                            }
                            else if (dsCategory.Tables[1].Rows[0][0].ToString() == "2")
                            {
                                var ssavepath = ConfigurationManager.AppSettings["CategoryImagesPath"];
                                var categoryFile = fupCategoryImage.PostedFile;

                                if (txtCategoryName.Text != string.Empty)
                                {
                                    var fileExtension = Path.GetExtension(categoryFile.FileName);
                                    CategoryDl.Ins.SaveCategory(txtCategoryName.Text, fileExtension,
                                                                Session["UserName"].ToString(), txtSeoCategoryName.Text);
                                    dsCategory = CategoryDl.Ins.SelectCategoryMaxID();
                                    var categoryId = dsCategory.Tables[0].Rows[0]["CategoryID"].ToString();
                                    var catId = Convert.ToInt32(categoryId);
                                    fupCategoryImage.PostedFile.SaveAs(
                                        Server.MapPath(ssavepath + catId.ToString(CultureInfo.InvariantCulture) + fileExtension));
                                    lblMsg.Text = "New Category Created Successfully";
                                    lblMsg.Visible = true;
                                    txtCategoryName.Text = "";
                                    txtSeoCategoryName.Text = "";
                                    // txtKeywords.Text = "";
                                    // txtTitle.Text = "";
                                    BindGvCategories();
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                    "<script language='javascript' type='text/javascript' >alert('Can't blank CategoryName');</script>",
                                                                    false);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('Upload Only .jpeg,.jpg,.gif Files');</script>",
                                                                false);
                        }
                    }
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