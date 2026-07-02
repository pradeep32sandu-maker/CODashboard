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
    public partial class ManageSubcategoryContent : System.Web.UI.Page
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
                            Session["SubCategoryId"] = "";
                           // txtSubcategoryName.Visible = false;
                            Button1.Visible = false;
                            Button2.Visible = false;
                            //txtSubcategoryName.Text = "";
                            //imgProduct.ImageUrl = "";
                            BindDDlSubCategories();
                            //BindAllCities();
                        }
                    }
                    else
                    {
                        Response.Redirect("/Signin.aspx", false);
                    }
                }
                else
                {
                    Response.Redirect("/Signin.aspx", false);
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void BindAllCities()
        {
            try
            {
                DataTable dt = CategoryDl.Ins.GetCitiesByPriority().Tables[0];
                //dt.Columns.AddRange(new DataColumn[1] { new DataColumn("CityName", typeof(string)) });
                Repeater1.DataSource = dt;
                Repeater1.DataBind();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void Save(object sender, EventArgs e)
        {
            if (Session["SubCategoryId"] != null && Session["SubCategoryId"].ToString() != string.Empty)
            {
                string InvalidCityNames = string.Empty;
                bool iscitySelected = false;
                foreach (RepeaterItem item in this.Repeater1.Items)
                {
                    CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                    if (chk.Checked)
                    {
                        iscitySelected = true;
                        if ((item.FindControl("txtTitle") as TextBox).Text == string.Empty && (item.FindControl("txtMetaKeywords") as TextBox).Text == string.Empty && (item.FindControl("txtMetaDescription") as TextBox).Text == string.Empty && (item.FindControl("txtFooterDescription") as TextBox).Text == string.Empty)
                        {
                            InvalidCityNames += (item.FindControl("lblCityName") as Label).Text + ",";
                        }
                    }
                }
                if (!iscitySelected)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Please Select Atleast One City')", true);
                }
                else if (string.IsNullOrEmpty(InvalidCityNames))
                {
                    foreach (RepeaterItem item in this.Repeater1.Items)
                    {
                        CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                        if (chk.Checked)
                        {
                            string Title = (item.FindControl("txtTitle") as TextBox).Text;
                            string MetaKeywords = (item.FindControl("txtMetaKeywords") as TextBox).Text;
                            string MetaDescription = (item.FindControl("txtMetaDescription") as TextBox).Text;
                            string FooterDescription = (item.FindControl("txtFooterDescription") as TextBox).Text;
                           // string Classification = (item.FindControl("txtClassification") as TextBox).Text;
                            string CityName = (item.FindControl("lblCityName") as Label).Text;
                            DataSet dscitycode = ProductDl.Ins.GetCityCodebycityName(CityName);
                            int CityId = Convert.ToInt32(dscitycode.Tables[0].Rows[0]["CityId"].ToString());
                            this.SaveData(Convert.ToInt32(Session["SubCategoryId"]), CityId, Title, MetaKeywords, MetaDescription, FooterDescription);
                            chk.Checked = false;
                        }
                    }
                    // txtSubcategoryName.Text = "";
                    //imgProduct.ImageUrl = "";
                    //Session["SubCategoryId"] = null;
                    // ddlSubCategroyName.SelectedItem.Text = "Select Sub Category";
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert(' Data Saved Successfully');</script>", false);
                }
                else
                {
                    string citieslist = "alert('Please fill Data for Cities : " + InvalidCityNames + "')";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", citieslist, true);

                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose Sub Category');</script>", false);

            }
        }

        private void SaveData(int SubCategoryId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            //insert or Update City wise Sub Category Content into contentbysubcategory Table
            SubCategoryDL.Ins.InsertContentBySubCategory(SubCategoryId, CityId, Title, MetaKeywords, MetaDescription, FooterDescription);

        }

        private void BindDDlSubCategories()
        {
            try
            {
                lblMsg.Text = "";
                var ds = SubCategoryDL.Ins.SelectAllSubCategoriesByStatus();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = ds;
                    ddlSubCategroyName.DataTextField = "SubCategoryName";
                    ddlSubCategroyName.DataValueField = "SubCategoryID";
                    ddlSubCategroyName.DataBind();
                    ddlSubCategroyName.Items.Insert(0, "Select Sub Category");
                }
                else
                {
                    ddlSubCategroyName.Items.Insert(0, "Select Sub Category");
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

               // txtSubcategoryName.Visible = true;
                //txtSubcategoryName.Text = ddlSubCategroyName.SelectedItem + "(" + ddlSubCategroyName.SelectedValue + ")";
                Session["SubCategoryId"] = ddlSubCategroyName.SelectedValue.ToString();
                Button1.Visible = true;
                Button2.Visible = true;
                BindSelectedSubCategoryData();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        protected void BindSelectedSubCategoryData()
        {
            try
            {
                var ds = CategoryDl.Ins.SelectCategoryWiseContentBySubCategoryId(Convert.ToInt32(Session["SubCategoryId"].ToString()));
                Repeater1.DataSource = ds;
                Repeater1.DataBind();

            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }



        }
    }
}