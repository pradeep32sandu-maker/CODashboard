using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Data;

namespace CODashboard
{
    public partial class ManageSpecialContent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null )
                {
                    if (Session["PermissionString"].ToString().Length >= 20 &&
                        Session["PermissionString"].ToString().Substring(20 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                         {
                           BindddlSpecialPages();
                            Button1.Visible = false;
                            Button2.Visible = false;
                            lblMsg.Visible = false;
                            lblMsg1.Visible = false;
                            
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
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindddlSpecialPages()
        {
            try
            {
                var lSpecialpageDataset = ManageCityBasedContentDL.Ins.SelectAllSpecialPages();
                if (lSpecialpageDataset.Tables[0].Rows.Count > 0)
                {
                    ddlSpecialPages.DataSource = lSpecialpageDataset;
                    ddlSpecialPages.DataTextField = "PageName";
                    //ddlSpecialPages.DataValueField = "PageId";
                    ddlSpecialPages.DataBind();
                    ddlSpecialPages.Items.Insert(0, "Select PageNames");
                    lblMsg.Visible = false;
                    lblMsg1.Visible = false;
                    
                }

                else
                {
                    ddlSpecialPages.Items.Insert(0, "Select PageNames");
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Save(Object Sender, EventArgs e)
        {
            if (Session["PageName"] != null && Session["PageName"].ToString() != String.Empty)
            {
                String InvalidPageNames = String.Empty;
                bool iscitySelected = false;
                foreach (RepeaterItem item in this.SpecialPageRepeater.Items)
                {
                    CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                    if (chk.Checked)
                    {
                        iscitySelected = true;
                        if ((item.FindControl("txtTitle") as TextBox).Text == string.Empty &&
                            (item.FindControl("txtMetaKeywords") as TextBox).Text == string.Empty &&
                            (item.FindControl("txtMetaDescription") as TextBox).Text == string.Empty &&
                            (item.FindControl("txtFooterDescription") as TextBox).Text == string.Empty &&
                            (item.FindControl("txtClassification") as TextBox).Text == string.Empty)
                        {
                            InvalidPageNames += (item.FindControl("lblPageName") as Label).Text + ",";
                        }
                    }
                }

                if (!iscitySelected)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage",
                        "alert('Please Select Atleast One City')", true);
                }
                else if (string.IsNullOrEmpty(InvalidPageNames))
                {
                    foreach (RepeaterItem item in this.SpecialPageRepeater.Items)
                    {
                        CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                        if (chk.Checked)
                        {
                            string Title = (item.FindControl("txtTitle") as TextBox).Text;
                            string MetaKeywords = (item.FindControl("txtMetaKeywords") as TextBox).Text;
                            string MetaDescription = (item.FindControl("txtMetaDescription") as TextBox).Text;
                            string FooterDescription = (item.FindControl("txtFooterDescription") as TextBox).Text;
                            
                            string CityName = (item.FindControl("lblCityName") as Label).Text;
                            DataSet dscitycode = ProductDl.Ins.GetCityCodebycityName(CityName);
                            int CityId = Convert.ToInt32(dscitycode.Tables[0].Rows[0]["CityId"].ToString());
                           
                            Save(CityId, ddlSpecialPages.SelectedValue, Title, MetaKeywords, MetaDescription, FooterDescription);
                            chk.Checked = false;
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert(' Data Saved Successfully');</script>", false);

                }
                else
                {
                    string citieslist = "alert('Please fill Data for Cities : " + InvalidPageNames + "')";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", citieslist, true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose Occasion');</script>", false);
            }
        }

        private void Save(int CityId, string PageName, string Title, string MetaKeywords, string MetaDescription,
            string FooterDescription)
        {
            ManageCityBasedContentDL.Ins.InsertContentBySpecialPages(CityId, PageName, Title, MetaKeywords, MetaDescription, FooterDescription);

        }

        protected void ddlSpecialPages_SelectedIndexChanged(object sender, EventArgs e)
        {
             try
            {
                if (ddlSpecialPages.SelectedItem.Value != "Select Page")
                {
                    var lSpecialpageDataset = ManageCityBasedContentDL.Ins.SelectAllSpecialPages();
                    if (lSpecialpageDataset.Tables[0].Rows.Count != 0)
                    {
                        var datarow = lSpecialpageDataset.Tables[0].Select("PageName='" + ddlSpecialPages.SelectedValue + "'");
                        foreach (var r in datarow)
                        {
                            var PageName = r["PageName"].ToString();
                           // txtSpecialPage.Visible = true;
                            //txtSpecialPage.Text = ddlSpecialPages.SelectedValue + "(" + PageName + ")";
                            Session["PageName"] = PageName;
                            Button1.Visible = true;
                            Button2.Visible = true;
                            lblMsg.Visible = false;
                            lblMsg1.Visible = false;

                        }
                    }
                    BindSelectedSpecialPageData();
                }
                
          }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindSelectedSpecialPageData()
        {
            try
              {
                var ds = ManageCityBasedContentDL.Ins.SelectSpecialPageWiseContent(Session["PageName"].ToString());
                SpecialPageRepeater.DataSource = ds;
                SpecialPageRepeater.DataBind();
        }
            catch(Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ButtonAdd_Click(object sender, EventArgs e)
        {
            if(txtPageName.Text!=string.Empty)
            {
                ManageCityBasedContentDL.Ins.InsertSpecialPage(txtPageName.Text);
                BindddlSpecialPages();
                txtPageName.Text = "";
                lblMsg1.Visible = true;
                lblMsg.Visible = false;
              }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "Please enter PageName";
            }
        }
    }
}

        

    

   
