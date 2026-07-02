using ProjectDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace CODashboard
{
    public partial class ManageCityContent : System.Web.UI.Page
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
                            Session["CityId"] = "";
                            Button1.Visible = false;
                            BindDdlCities();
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

        private void BindDdlCities()
        {
            try
            {
                var lCityDataSet = ManageCityBasedContentDL.Ins.SelectAllCities();
                if (lCityDataSet.Tables[0].Rows.Count != 0)
                {
                    ddlCityContent.DataSource = lCityDataSet;
                    ddlCityContent.DataTextField = "CityName";
                    ddlCityContent.DataValueField = "CityId";
                    ddlCityContent.DataBind();
                    ddlCityContent.Items.Insert(0, "Select CityName");
                }
                else
                {
                    ddlCityContent.Items.Insert(0, "Select CityName");
                }

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        public void Save(object sender, EventArgs e)
        {
            if (Session["CityId"].ToString() != null && Session["CityId"].ToString() != string.Empty)
            {

                foreach (RepeaterItem item in this.CityRepeater.Items)
                {
                    string Title = (item.FindControl("txtTitle") as TextBox).Text;
                    string MetaKeywords = (item.FindControl("txtMetaKeywords") as TextBox).Text;
                    string MetaDescription = (item.FindControl("txtMetaDescription") as TextBox).Text;
                    string FooterDescription = (item.FindControl("txtFooterDescription") as TextBox).Text;
                
                    this.SaveData(Convert.ToInt32(Session["CityId"]), Title, MetaKeywords, MetaDescription, FooterDescription);
                  }
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert(' Data Saved Successfully');</script>", false);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose City');</script>", false);

            }

        }

        private void SaveData(int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            ManageCityBasedContentDL.Ins.InsertContentByCity(CityId, Title, MetaKeywords, MetaDescription, FooterDescription);
        }

        protected void ddlCityContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlCityContent.SelectedIndex == 0) return;
                var dscitycontent = ManageCityBasedContentDL.Ins.SelectAllCities();
                if (dscitycontent.Tables[0].Rows.Count != 0)
                {
                    var datarow = dscitycontent.Tables[0].Select(("CityId='" + ddlCityContent.SelectedValue + "'"));
                    foreach (var r in datarow)
                    {
                        var CityId = r["CityId"].ToString();
                        Session["CityId"] = CityId.ToString();                      
                        Button1.Visible = true;
                    }
                }
                BindselectedCitydata();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void BindselectedCitydata()
        {
            try
            {
                var ds = ManageCityBasedContentDL.Ins.SelectCityWiseContent(Convert.ToInt32(Session["CityId"].ToString()));
                CityRepeater.DataSource = ds;
                CityRepeater.DataBind();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
    }
}