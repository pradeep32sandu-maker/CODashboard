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
    public partial class ManageCategoryContent : System.Web.UI.Page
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
                            //txtSubcategoryName.Visible = false;
                            button2.Visible = false;
                            Button1.Visible = false;
                            //Repeater1.Visible = false;                        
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
                        if ((item.FindControl("txtTitle") as TextBox).Text == string.Empty && (item.FindControl("txtMetaKeywords") as TextBox).Text == string.Empty && (item.FindControl("txtMetaDescription") as TextBox).Text == string.Empty && (item.FindControl("txtFooterDescription") as TextBox).Text == string.Empty && (item.FindControl("txtClassification") as TextBox).Text == string.Empty)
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
                           
                            string CityName = (item.FindControl("lblCityName") as Label).Text;
                            DataSet dscitycode = ProductDl.Ins.GetCityCodebycityName(CityName);
                            int CityId = Convert.ToInt32(dscitycode.Tables[0].Rows[0]["CityId"].ToString());
                            this.SaveData(Convert.ToInt32(Session["SubCategoryId"]), CityId,Title,MetaKeywords,MetaDescription,FooterDescription);
                            chk.Checked = false;
                        }
                    }
                      //txtSubcategoryName.Text = "";
                    //imgProduct.ImageUrl = "";                   
                    //Session["SubCategoryId"] = null;
                    //ddlSubCategroyName.SelectedItem.Text = "Select SubCategory";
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
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Choose Category');</script>", false);

            }
        }

        private void SaveData(int SubCategoryId, int CityId, string Title, string MetaKeywords, string MetaDescription, string FooterDescription)
        {
            //insert or Update City wise Category Content into contentbycategory Table
            CategoryDl.Ins.InsertContentByCategory(SubCategoryId, CityId, Title, MetaKeywords, MetaDescription,FooterDescription);

        }

        private void BindDDlSubCategories()
        {
            try
            {
                lblMsg.Text = "";
                var ds = CategoryDl.Ins.SelectAllCategories();
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlSubCategroyName.DataSource = ds;
                    ddlSubCategroyName.DataTextField = "CategoryName";
                    ddlSubCategroyName.DataValueField = "CategoryId";
                    ddlSubCategroyName.DataBind();
                    ddlSubCategroyName.Items.Insert(0, "Select Category Name");
                }
                else
                {
                    ddlSubCategroyName.Items.Insert(0, "Select Category Name");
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
                if (ddlSubCategroyName.SelectedIndex == 0) return;
                var dsSubCategoryName = CategoryDl.Ins.SelectAllCategories();
                if (dsSubCategoryName.Tables[0].Rows.Count != 0)
                {
                    var datarow = dsSubCategoryName.Tables[0].Select("CategoryId='" + ddlSubCategroyName.SelectedValue + "'");
                    foreach (var r in datarow)
                    {
                        var Subcategoryid = r["CategoryId"].ToString();
                        //txtSubcategoryName.Visible = true;
                       // txtSubcategoryName.Text = ddlSubCategroyName.SelectedItem + "(" + Subcategoryid + ")";
                        Session["SubCategoryId"] = Subcategoryid.ToString();    
                        button2.Visible = true;
                        Button1.Visible = true;
                        //BindSelectedCategoryData(Convert.ToInt32(Subcategoryid));
                    }
                   
                }
                BindSelectedCategoryData();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }

        }

        protected void BindSelectedCategoryData()
        {
            try
            {
                var ds = CategoryDl.Ins.SelectCategoryWiseContent(Convert.ToInt32(Session["SubCategoryId"].ToString()));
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