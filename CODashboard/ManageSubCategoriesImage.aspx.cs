using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using ProjectDL;

namespace CODashboard
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 17 &&
                        Session["PermissionString"].ToString().Substring(17 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            BindgvSubCategoriesImage();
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
        /// Bind All the Home Page Banners
        /// </summary>
        private void BindgvSubCategoriesImage()
        {
            try
            {
                var dsBanner = HomeBannerDL.Ins.SelectAllSubCategoryImage();
                if (dsBanner.Tables[0].Rows.Count > 0)
                {
                    gvSubCategoriesImage.DataSource = dsBanner;
                    gvSubCategoriesImage.DataBind();
                }
                else
                {
                    //dsBanner.Tables[0].Rows.Add(dsBanner.Tables[0].NewRow());
                    //gvHomeBanner.Rows[0].Cells[0].Text = "No Banners Found";
                    //gvHomeBanner.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }


        protected void btnReset_Click(object sender, EventArgs e)
        {
            //Response.Redirect("HomePage_Banners.aspx");
            try
            {
                ClearData();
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
                if (fupBannerImage.FileName != "")
                {
                    var fileExtension = Path.GetExtension(fupBannerImage.FileName);
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["BannerImagesPath"];
                        fupBannerImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtImageName.Text + fileExtension));
                        HomeBannerDL.Ins.UpdateSubCategoryImage(Convert.ToInt32(ViewState["BId"].ToString()), txtImageName.Text, txtImageName.Text + fileExtension, txtAltImage.Text, txtImageLink.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString());
                        lblMsg.Text = "SubCategory Image Updated Successfully";
                        lblMsg.Visible = true;
                        ClearData();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Uplaod Only .jpg .jpeg .gifFiles');</script>",
                                                            false);
                    }
                }
                else
                {
                    HomeBannerDL.Ins.UpdateSubCategoryImageWithoutImage(Convert.ToInt32(ViewState["BId"].ToString()), txtImageName.Text, txtAltImage.Text, txtImageLink.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString());
                    lblMsg.Text = "SubCategory Image Updated Successfully";
                    lblMsg.Visible = true;
                    ClearData();

                }
                BindgvSubCategoriesImage();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void ClearData()
        {
            txtImageName.Text = "";
            txtAltImage.Text = "";
            txtImageLink.Text = "";
            ddlPriority.SelectedIndex = -1;
            btnUpdate.Visible = false;
            btnAdd.Visible = true;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (fupBannerImage.FileName != "")
                {
                    var fileExtension = Path.GetExtension(fupBannerImage.FileName);
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["BannerImagesPath"];
                        fupBannerImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtImageName.Text + fileExtension));
                        HomeBannerDL.Ins.SaveSubcategoryImage(txtImageName.Text, txtAltImage.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString(), txtImageName.Text + fileExtension, txtImageLink.Text);
                        lblMsg.Text = "New SubCategory Image Created Successfully";
                        lblMsg.Visible = true;
                        ClearData();
                        BindgvSubCategoriesImage();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                            "<script language='javascript' type='text/javascript' >alert('Upload Only .jpeg,.jpg,.gif Files');</script>",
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
        //protected void gvHomeBanner_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //    }
        //    catch (Exception ex)
        //    {
        //        Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
        //        Response.Redirect("ErrorMessage.aspx");
        //    }
        //}

        protected void gvSubCategoriesImage_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvSubCategoriesImage.PageIndex = e.NewPageIndex;
                BindgvSubCategoriesImage();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void gvSubCategoriesImage_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    var ImageId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["BId"] = ImageId.ToString(CultureInfo.InvariantCulture);
                    var ds = HomeBannerDL.Ins.SelectImageByImageId(ImageId);
                    txtImageName.Text = ds.Tables[0].Rows[0]["imageTitle"].ToString();
                    txtAltImage.Text = ds.Tables[0].Rows[0]["altImageTitle"].ToString();
                    txtImageLink.Text = ds.Tables[0].Rows[0]["imageLink"].ToString();
                    ddlPriority.SelectedValue = ds.Tables[0].Rows[0]["priority"].ToString();
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                }
                if (e.CommandName == "DeleteRow")
                {
                    lblMsg.Text = "";
                    var ImageId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["BId"] = ImageId.ToString(CultureInfo.InvariantCulture);
                    HomeBannerDL.Ins.DeleteImageByImageId(ImageId);
                    BindgvSubCategoriesImage();
                    lblMsg.Text = "Subcategory Image Deleted Successfully";
                    lblMsg.Visible = true;
                    ClearData();
                }
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    var ImageId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = HomeBannerDL.Ins.SelectAllSubCategoryImage();
                    var dr = ds.Tables[0].Select("ImageId='" + ImageId + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            HomeBannerDL.Ins.UpdateImageStatusByImageId(ImageId, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            HomeBannerDL.Ins.UpdateImageStatusByImageId(ImageId, status);
                        }
                    }
                    BindgvSubCategoriesImage();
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