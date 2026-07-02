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
    public partial class HomePage_Banners : System.Web.UI.Page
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
                            BindcheckboxCitylist();
                            BindGvHomeBanner();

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
        private void BindGvHomeBanner()
        {

            try
            {
                var dsBanner = HomeBannerDL.Ins.SelectAllBanner();
                if (dsBanner.Tables[0].Rows.Count > 0)
                {
                    gvHomeBanner.DataSource = dsBanner;
                    gvHomeBanner.DataBind();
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
                   
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif" || fileExtension == ".png")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["BannerImagesPath"];
                        fupBannerImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtBannerName.Text + fileExtension));

                        HomeBannerDL.Ins.UpdateHomePageBanner(Convert.ToInt32(ViewState["BId"].ToString()), txtBannerName.Text, txtBannerName.Text + fileExtension, txtAltImage.Text, txtImageLink.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString());
                        lblMsg.Text = "Banner Updated Successfully";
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
                    HomeBannerDL.Ins.UpdateHomePageBannerWithoutImage(Convert.ToInt32(ViewState["BId"].ToString()), txtBannerName.Text, txtAltImage.Text, txtImageLink.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString());
                    lblMsg.Text = "Banner Updated Successfully";
                    lblMsg.Visible = true;
                    ClearData();

                }
                BindGvHomeBanner();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        private void ClearData()
        {
            txtBannerName.Text = "";
            txtAltImage.Text = "";
            txtImageLink.Text = "";
            ddlPriority.SelectedIndex = -1;
            chkCityList.ClearSelection();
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
                    var Citycheckboxlist = "";
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".gif" || fileExtension == ".png")
                    {
                        var ssavepath = ConfigurationManager.AppSettings["BannerImagesPath"];
                        fupBannerImage.PostedFile.SaveAs(
                                   Server.MapPath(ssavepath + txtBannerName.Text + fileExtension));
                        for (var i = 0; i <= chkCityList.Items.Count - 1; i++)
                        {
                            if (chkCityList.Items[i].Selected)
                            {
                                Citycheckboxlist = chkCityList.Items[i].Value;
                                HomeBannerDL.Ins.SaveHomePageBanner(Convert.ToInt32(Citycheckboxlist), txtBannerName.Text, txtAltImage.Text, ddlPriority.SelectedIndex, Session["UserName"].ToString(), txtBannerName.Text + fileExtension, txtImageLink.Text);
                               
                            }
                          
                        }
                        lblMsg.Text = "New Banner Created Successfully";
                        lblMsg.Visible = true;
                        ClearData();
                        BindGvHomeBanner();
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
        protected void gvHomeBanner_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvHomeBanner.PageIndex = e.NewPageIndex;
                BindGvHomeBanner();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }


        protected void gvHomeBanner_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditRow")
                {
                    lblMsg.Text = "";
                    var Citycheckboxlist = "";
                    var BannerId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["BId"] = BannerId.ToString(CultureInfo.InvariantCulture);
                    var ds = HomeBannerDL.Ins.SelectBannerByBannerId(BannerId);
                    txtBannerName.Text = ds.Tables[0].Rows[0]["imageTitle"].ToString();
                    txtAltImage.Text = ds.Tables[0].Rows[0]["altImageTitle"].ToString();
                    txtImageLink.Text = ds.Tables[0].Rows[0]["Href"].ToString();
                    ddlPriority.SelectedValue = ds.Tables[0].Rows[0]["priority"].ToString();
                    chkCityList.SelectedValue = ds.Tables[0].Rows[0]["CityId"].ToString();
                    for (var i = 0; i <= chkCityList.Items.Count - 1; i++)
                    {
                        if (chkCityList.Items[i].Selected)
                        {
                          Citycheckboxlist = chkCityList.Items[i].Value;
                           
                        }

                    }
                    btnUpdate.Visible = true;
                    btnAdd.Visible = false;
                }
                if (e.CommandName == "DeleteRow")
                {
                    lblMsg.Text = "";
                    var BannerId = Convert.ToInt32(e.CommandArgument.ToString());
                    ViewState["BId"] = BannerId.ToString(CultureInfo.InvariantCulture);
                    HomeBannerDL.Ins.DeleteBannerByBannerId(BannerId);
                    BindGvHomeBanner();
                    lblMsg.Text = "Banner Deleted Successfully";
                    lblMsg.Visible = true;
                    ClearData();
                }
                if (e.CommandName == "ViewStatus")
                {
                    lblMsg.Text = "";
                    var BannerId = Convert.ToInt32(e.CommandArgument.ToString());
                    var ds = HomeBannerDL.Ins.SelectAllBanner();
                    var dr = ds.Tables[0].Select("promotionID='" + BannerId + "'");
                    foreach (var r in dr)
                    {
                        if (Convert.ToInt32(r["Status"]) == 1)
                        {
                            const int status = 0;
                            HomeBannerDL.Ins.UpdateBannerStatusByBannerid(BannerId, status);
                        }
                        else if (Convert.ToInt32(r["Status"]) == 0)
                        {
                            const int status = 1;
                            HomeBannerDL.Ins.UpdateBannerStatusByBannerid(BannerId, status);
                        }
                    }
                    BindGvHomeBanner();
                }

            }

            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindcheckboxCitylist()
        {
            try
            {
                var chkCitybx = CategoryDl.Ins.GetCitiesByPriority();
                if (chkCitybx.Tables[0].Rows.Count > 0)
                {
                    chkCityList.DataSource = chkCitybx;
                    chkCityList.DataTextField = chkCitybx.Tables[0].Columns["CityName"].ToString();
                    chkCityList.DataValueField = chkCitybx.Tables[0].Columns["cityid"].ToString();
                    chkCityList.DataBind();
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void lnkAllCity_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCityList.Items)
            {
                li.Selected = true;
            }
            lnkAllCity.Visible = false;
            lnkRemoveCity.Visible = true;

        }
        protected void lnkRemoveCity_Click(object sender, EventArgs e)
        {
            foreach (ListItem li in chkCityList.Items)
            {
                li.Selected = false;
            }
            lnkRemoveCity.Visible = false;
            lnkAllCity.Visible = true;
        }
    }
}