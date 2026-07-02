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
    public partial class ManageSubCategories : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {

                    if (Session["PermissionString"].ToString().Length >= 20 &&
                        Session["PermissionString"].ToString().Substring(20 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindDdlCategories();
                            if (Request.QueryString["CategoryId"] != null)
                            {
                                ddlCategoryName.SelectedValue = Request.QueryString["CategoryId"];
                            }
                            BindgvSubCategories();
                        }
                        if (ddlCategoryName.SelectedItem.Value != "Select CategoryName")
                        {
                            BindgvSubCategories();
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

        protected void ddlCategoryName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlCategoryName.SelectedItem.Value != "Select CategoryName")
                {
                    BindgvSubCategories();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvSubCategories_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvSubCategories.PageIndex = e.NewPageIndex;
                BindgvSubCategories();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void gvSubCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var ds = new DataSet();
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    ViewState["SubCategoryID"] = Convert.ToInt32(e.CommandArgument.ToString());

                    ds = SubCategoryDL.Ins.SelectAllSubCategories();
                    var dr = ds.Tables[0].Select("SubCategoryId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        ddlCategoryName.SelectedValue = r["CategoryId"].ToString();
                        txtSubCategoryName.Text = r["SubCategoryName"].ToString();
                        txtSEOSubCategoryName.Text = r["SEOSubCategoryName"].ToString();
                        //txtKeywords.Text = r["SubCategoryMetaKeywords"].ToString();
                        //txtTitle.Text = r["SubCategorytittle"].ToString();
                        //txtContent.Text = r["SubCategoryFooterContent"].ToString();
                    }
                    btnAddSubCategory.Text = "Update SubCategory";
                }
                if (e.CommandName == "DeleteRow")
                {
                    lblMsg.Text = "";
                    var subcategoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["SubCategoryID"] = subcategoryId.ToString(CultureInfo.InvariantCulture);
                    SubCategoryDL.Ins.DeleteSubCategoriesBySubCategoryId(subcategoryId);
                    BindgvSubCategories();
                    lblMsg.Text = "SubCategory Deleted";
                    lblMsg.Visible = true;
                    txtSubCategoryName.Text = "";
                }
                if (e.CommandName == "ViewSubCategories")
                {
                    var subcategoryId = Convert.ToInt32(e.CommandArgument.ToString());
                    Response.Redirect("ManageProducts.aspx?SubCategoryId=" + subcategoryId + "", false);
                }
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    ds = SubCategoryDL.Ins.SelectAllSubCategories();
                    var dr = ds.Tables[0].Select("SubCategoryId='" + e.CommandArgument + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            SubCategoryDL.Ins.UpdateSubCategoryStatusBySubCatID(Convert.ToInt32(e.CommandArgument.ToString()), status, Session["UserName"].ToString());
                        }
                        else
                        {
                            const int status = 1;
                            SubCategoryDL.Ins.UpdateSubCategoryStatusBySubCatID(Convert.ToInt32(e.CommandArgument.ToString()), status, Session["UserName"].ToString());
                        }
                    }
                    BindgvSubCategories();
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

        private void BindDdlCategories()
        {
            try
            {
                lblMsg.Text = "";
                var dscategory = CategoryDl.Ins.SelectAllCategories();
                if (dscategory.Tables[0].Rows.Count > 0)
                {
                    ddlCategoryName.DataSource = dscategory;
                    ddlCategoryName.DataTextField = "CategoryName";
                    ddlCategoryName.DataValueField = "CategoryId";
                    ddlCategoryName.DataBind();
                    ddlCategoryName.Items.Insert(0, "Select CategoryName");
                }
                else
                {
                    ddlCategoryName.Items.Insert(0, "Select CategoryName");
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
                if (ddlCategoryName.SelectedItem.Value != "Select CategoryName")
                {
                    var ds =
                        SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(Convert.ToInt32(ddlCategoryName.SelectedValue));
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

        protected void btnAddSubCategory_Click(object sender, EventArgs e)
        {

            try
            {
                if (btnAddSubCategory.Text == "Add SubCategory")
                {
                    lblMsg.Text = "";
                    var r = fupSubCategoryImage.FileName;
                    var extension = Path.GetExtension(r);

                    if (extension != null)
                    {
                        var ext = extension.ToLower();
                        if (fupSubCategoryImage.FileName == "")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                "<script language='javascript' type='text/javascript' >alert('Upload Image');</script>",
                                                                false);
                        }
                        else if (fupSubCategoryImage.FileName != "")
                        {
                            if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                            {
                                var dsSubCategory = SubCategoryDL.Ins.SearchSubCategoryNameWithOutID(txtSubCategoryName.Text);
                                if (dsSubCategory.Tables[0].Rows.Count == 1)
                                {
                                    if (txtSubCategoryName.Text == dsSubCategory.Tables[0].Rows[0]["SubCategoryName"].ToString())
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                            "<script language='javascript' type='text/javascript' >alert('Sub Category Name Already Exists');</script>",
                                                                            false);
                                    }
                                }
                                else if (dsSubCategory.Tables[1].Rows[0][0].ToString() == "2")
                                {
                                    var ssavepath = ConfigurationManager.AppSettings["SubCategoryImagesPath"];
                                    var SubcategoryFile = fupSubCategoryImage.PostedFile;

                                    if (txtSubCategoryName.Text != string.Empty)
                                    {
                                        var fileExtension = Path.GetExtension(SubcategoryFile.FileName);
                                        SubCategoryDL.Ins.SaveSubCategory(Convert.ToInt32(ddlCategoryName.SelectedValue), txtSubCategoryName.Text, fileExtension,
                                                                    Session["UserName"].ToString(), txtSEOSubCategoryName.Text);
                                        dsSubCategory = SubCategoryDL.Ins.SelectSubCategoryMaxID();
                                        var subcategoryId = dsSubCategory.Tables[0].Rows[0]["SubCategoryID"].ToString();
                                        var subcatId = Convert.ToInt32(subcategoryId);
                                        fupSubCategoryImage.PostedFile.SaveAs(
                                            Server.MapPath(ssavepath + subcatId.ToString(CultureInfo.InvariantCulture) + fileExtension));
                                        lblMsg.Text = "New Category Created Successfully";
                                        lblMsg.Visible = true;
                                        txtSubCategoryName.Text = "";
                                        txtSEOSubCategoryName.Text = "";
                                        // txtTitle.Text = "";
                                        BindgvSubCategories();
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
                else
                {
                    lblMsg.Text = "";
                    Server.MapPath("ProductImages");
                    var r = fupSubCategoryImage.FileName;
                    var extension = Path.GetExtension(r);
                    if (extension != null)
                    {
                        var ext = extension.ToLower();
                        var ssavepath = ConfigurationManager.AppSettings["SubCategoryImagesPath"];
                        var subCategoryFile = fupSubCategoryImage.PostedFile;
                        if (txtSubCategoryName.Text != string.Empty)
                        {
                            if (fupSubCategoryImage.FileName != "")
                            {
                                if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                                {
                                    string fileExtension = Path.GetExtension(subCategoryFile.FileName);
                                    fupSubCategoryImage.PostedFile.SaveAs(
                                        Server.MapPath(ssavepath + ViewState["SubCategoryID"].ToString()));
                                    SubCategoryDL.Ins.UpdateSubCategoryBySubCatID(
                                        Convert.ToInt32(ViewState["SubCategoryID"].ToString()),
                                        Convert.ToInt32(ddlCategoryName.SelectedValue), txtSubCategoryName.Text, txtSEOSubCategoryName.Text,
                                        Session["userName"].ToString());
                                    txtSubCategoryName.Text = string.Empty;
                                    lblMsg.Text = "Updated Successfully";
                                    lblMsg.Visible = true;
                                    txtSubCategoryName.Text = string.Empty;
                                    txtSEOSubCategoryName.Text = string.Empty;
                                    btnAddSubCategory.Visible = true;
                                    btnAddSubCategory.Text = "Add Sub Category";
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                        "<script language='javascript' type='text/javascript' >alert('Uplaod Only ImageFiles');</script>",
                                                                        false);
                                }
                            }
                            else if (fupSubCategoryImage.FileName == "")
                            {
                                SubCategoryDL.Ins.UpdateSubCategoryBySubCatID(
                                    Convert.ToInt32(ViewState["SubCategoryID"].ToString()),
                                    Convert.ToInt32(ddlCategoryName.SelectedValue), txtSubCategoryName.Text, txtSEOSubCategoryName.Text,
                                    Session["userName"].ToString());
                                txtSubCategoryName.Text = string.Empty;
                                lblMsg.Text = "Updated Successfully";
                                lblMsg.Visible = true;
                                txtSubCategoryName.Text = string.Empty;
                                txtSEOSubCategoryName.Text = string.Empty;
                                btnAddSubCategory.Text = "Add Sub Category";
                            }
                        }

                    }
                }
                BindgvSubCategories();
               // ddlCategoryName.SelectedIndex = -1;
            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageSubCategories.aspx");
            try
            {
                txtSubCategoryName.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }



        //protected void btnUpdate_click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (btnUpdateSubCategory.Text=="Update SubCategory")
        //        {
        //            lblMsg.Text = "";
        //            Server.MapPath("ProductImages");
        //            var r = fupSubCategoryImage.FileName;
        //            var extension = Path.GetExtension(r);
        //            if (extension != null)
        //            {
        //                var ext = extension.ToLower();
        //                if (fupSubCategoryImage.FileName == "")
        //                {
        //                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
        //                                                        "<script language='javascript' type='text/javascript' >alert('Upload Image');</script>",
        //                                                        false);
        //                }
        //                else if(fupSubCategoryImage.FileName != "")
        //                    {
        //                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
        //                    {
        //                        var dsCategory =
        //                         SubCategoryDL.Ins.SearchSubCategoryNameWithOutID(txtSubCategoryName.Text);
        //                        if (dsCategory.Tables[0].Rows.Count == 1)
        //                        {
        //                            if (txtSubCategoryName.Text ==
        //                                dsCategory.Tables[0].Rows[0]["SubCategoryName"].ToString())
        //                            {
        //                                ScriptManager.RegisterStartupScript(this, GetType(), "as",
        //                                                                   "<script language='javascript' type='text/javascript' >alert('CategoryName Already Exists');</script>",
        //                                                                   false);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            var ssavepath = ConfigurationManager.AppSettings["SubCategoryImagesPath"];
        //                            var subCategoryFile = fupSubCategoryImage.PostedFile;


        //                            var ds = SubCategoryDL.Ins.SelectSubCategoryMaxID();
        //                            var subCategoryId = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();

        //                            if (subCategoryId == string.Empty)
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch(Exception ex)
        //    {

        //    }
        //}
    }
}