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
    public partial class ManageByFlavourContent : System.Web.UI.Page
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
                            BindddlFlavourPages();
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
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindddlFlavourPages()
        {
            try
            {
                var lFlavourpageDataset = ManageCityBasedContentDL.Ins.SelectAllFlavourPages();
                if (lFlavourpageDataset.Tables[0].Rows.Count > 0)
                {
                    ddlFlavourPages.DataSource = lFlavourpageDataset;
                    ddlFlavourPages.DataTextField = "FlavourName";
                    //ddlSpecialPages.DataValueField = "PageId";
                    ddlFlavourPages.DataBind();
                    ddlFlavourPages.Items.Insert(0, "Select FlavourName");
                    lblMsg.Visible = false;
                    lblMsg1.Visible = false;

                }

                else
                {
                    ddlFlavourPages.Items.Insert(0, "Select FlavourNames");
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
            if (Session["FlavourName"] != null && Session["FlavourName"].ToString() != String.Empty)
            {
                String InvalidFlavourNames = String.Empty;
                bool iscitySelected = false;
                foreach (RepeaterItem item in this.FlavourPageRepeater.Items)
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
                            InvalidFlavourNames += (item.FindControl("lblFlavourName") as Label).Text + ",";
                        }
                    }
                }

                if (!iscitySelected)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage",
                        "alert('Please Select Atleast One City')", true);
                }
                else if (string.IsNullOrEmpty(InvalidFlavourNames))
                {
                    foreach (RepeaterItem item in this.FlavourPageRepeater.Items)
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

                            Save(CityId, ddlFlavourPages.SelectedValue, Title, MetaKeywords, MetaDescription, FooterDescription);
                            chk.Checked = false;
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert(' Data Saved Successfully');</script>", false);

                }
                else
                {
                    string citieslist = "alert('Please fill Data for Cities : " + InvalidFlavourNames + "')";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", citieslist, true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose Flavour');</script>", false);
            }
        }

        private void Save(int CityId, string FlavourName, string Title, string MetaKeywords, string MetaDescription,
            string FooterDescription)
        {
            ManageCityBasedContentDL.Ins.InsertContentByFlavourPages(CityId, FlavourName, Title, MetaKeywords, MetaDescription, FooterDescription);
            
        }

        protected void ddlFlavourPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlFlavourPages.SelectedItem.Value != "Select Flavour")
                {
                    var lFlavourpageDataset = ManageCityBasedContentDL.Ins.SelectAllFlavourPages();
                    if (lFlavourpageDataset.Tables[0].Rows.Count != 0)
                    {
                        var datarow = lFlavourpageDataset.Tables[0].Select("FlavourName='" + ddlFlavourPages.SelectedValue + "'");
                        foreach (var r in datarow)
                        {
                            var FlavourName = r["FlavourName"].ToString();
                            // txtSpecialPage.Visible = true;
                            //txtSpecialPage.Text = ddlSpecialPages.SelectedValue + "(" + PageName + ")";
                            Session["FlavourName"] = FlavourName;
                            Button1.Visible = true;
                            Button2.Visible = true;
                            lblMsg.Visible = false;
                            lblMsg1.Visible = false;
                             }
                    }
                    BindSelectedFlavourPageData();
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindSelectedFlavourPageData()
        {
            try
            {
                var ds = ManageCityBasedContentDL.Ins.SelectFlavourWiseContent(Session["FlavourName"].ToString());
                FlavourPageRepeater.DataSource = ds;
                FlavourPageRepeater.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void ButtonAdd_Click(object sender, EventArgs e)
        {
            if (txtFlavourName.Text != string.Empty)
            {
                ManageCityBasedContentDL.Ins.InsertFlavourPage(txtFlavourName.Text);
                BindddlFlavourPages();
                txtFlavourName.Text = "";
                lblMsg1.Visible = true;
                lblMsg.Visible = false;
            }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "Please enter FlavourName";
            }
        }

     
       
    }
}






