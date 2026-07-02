using ProjectDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace CODashboard
{
    public partial class Updatexmlfile : System.Web.UI.Page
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
        protected void btnUpdate_Click(object sender, EventArgs e)
        {

            XmlDocument xdoc = new XmlDocument();
            if (ddlxml.SelectedIndex != 0)
            {
                // Update Category Xml

                if (ddlxml.SelectedValue == "1")
                {
                    string categorymenu = GetCategoryMenu();
                    xdoc.LoadXml(categorymenu);
                    xdoc.Save(Server.MapPath("/XmlCategoryMenu.xml"));
                    lblMsg.Text = " Category & Subcategory .Xml file has been Modified on  " + DateTime.Now + "";
                    lblMsg.Visible = true;
                }
                else if (ddlxml.SelectedValue == "2")
                {
                    string Ocassionmenu = GetOcassionmenu();
                    xdoc.LoadXml(Ocassionmenu);
                    xdoc.Save(Server.MapPath("/XmlOcassionMenu.xml"));
                    lblMsg.Text = " Ocassion Menu .Xml file has been Modified on  " + DateTime.Now + "";
                    lblMsg.Visible = true;
                }
            }
        }

        private string GetCategoryMenu()
        {
            string categories = "<xml>";
            DataSet dssubcategory = new DataSet();
            DataSet dscategorys = new DataSet();
            dscategorys = CategoryDl.Ins.SelectAllCategoriesStatus();
            foreach (DataRow mstdr in dscategorys.Tables[0].Rows)
            {
                string strCa = GetRouteUrl("SEOCategory", new { CName = mstdr["CategoryName"].ToString() });
                strCa = strCa.Replace("%20", "-");
                categories += "<Menu text='" + mstdr["CategoryName"].ToString() + "' url='" + strCa + "'>";
                dssubcategory = SubCategoryDL.Ins.SelectSubCategoriesByCategoryID(Convert.ToInt32(mstdr["CategoryId"].ToString()));
                foreach (DataRow dr in dssubcategory.Tables[0].Rows)
                {
                    string strSub = GetRouteUrl("SEOSubCategory", new { SCName = dr["SEOSubCategoryName"].ToString() });
                    categories += "<SubMenu text='" + dr["SubCategoryName"].ToString().Replace("&", "&amp;") + "' url='" + strSub + "'></SubMenu>";
                }
                categories += "</Menu>";
            }
            categories += "</xml>";
            return categories;
        }

        private string GetOcassionmenu()
        {
            string Occasion = "<xml>";
            DataSet dsOccasion = new DataSet();
            dsOccasion = ProductDl.Ins.GetOcassions();
            Occasion += "<Menu text='Gift by Occasion' url='#'>";
            {
                foreach (DataRow dr in dsOccasion.Tables[0].Rows)
                {
                    //Occasion += "<SubMenu text='" + GetRouteUrl("SEOOccassion", new { OccName = dr["SEOOccasionName"].ToString() }) + ">" + dr["OccasionName"].ToString() + "'></SubMenu>";
                    string strSub = GetRouteUrl("SEOOccassion", new { OccName = dr["SEOOccasionName"].ToString() });
                    Occasion += "<SubMenu text='" + dr["OccasionName"].ToString() + "' url='" + strSub + "'></SubMenu>";
                }

                Occasion += "</Menu>";
            }
            Occasion += "</xml>";
            return Occasion;
        }
    }
}