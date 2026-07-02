using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;

namespace CODashboard
{
    public partial class ManageProductPricebyCity : System.Web.UI.Page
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
                            txtProductId.Visible = false;
                            txtProductId.Text = "";
                            imgProduct.ImageUrl = "";
                            BindAllCities();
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
            if (!string.IsNullOrEmpty(txtProductId.Text))
            {
                string Productid = Session["ProductId"].ToString();
                DataSet GetSubCategoryId = ProductDl.Ins.SelectProductsByProductId(Productid);
                int SubCategoryId = Convert.ToInt32(GetSubCategoryId.Tables[0].Rows[0]["SubCategoryId"].ToString());
                string InvalidCityNames = string.Empty;
                bool iscitySelected = false;
                foreach (RepeaterItem item in this.Repeater1.Items)
                {
                    CheckBox chk = item.FindControl("chkCityName") as CheckBox;
                    if (chk.Checked)
                    {
                        iscitySelected = true;
                        if(((item.FindControl("txtINR") as TextBox).Text==string.Empty || (item.FindControl("txtUSD") as TextBox).Text==string.Empty || (item.FindControl("txtLeadTime") as TextBox).Text==string.Empty))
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
                            string INRPrice = (item.FindControl("txtINR") as TextBox).Text;
                            string USDPrice = (item.FindControl("txtUSD") as TextBox).Text;
                            string LeadTime = (item.FindControl("txtLeadTime") as TextBox).Text;
                            string CityName =(item.FindControl("lblCityName") as Label).Text;
                            DataSet dscitycode = ProductDl.Ins.GetCityCodebycityName(CityName);
                            int CityId = Convert.ToInt32(dscitycode.Tables[0].Rows[0]["CityId"].ToString());
                            //string CityCode = dscitycode.Tables[0].Rows[0]["CityCode"].ToString();
                            string CityCode = "";

                            this.SaveData(CityId, CityCode, Productid, SubCategoryId, Convert.ToDecimal(INRPrice), Convert.ToDecimal(USDPrice),Convert.ToInt32(LeadTime));
                        }
                    }
                    txtProductId.Text = "";
                    imgProduct.ImageUrl = "";
                    
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Saved Successfully');</script>", false);
                }
                else
                {
                    string citieslist = "alert('Please fill Data for Cities : " + InvalidCityNames + "')";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", citieslist, true);

                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Please Mention Product ID');</script>", false);

            }
        }

        private void SaveData(int CityId, string CityCode, string Productid, int SubCategoryId, Decimal INR, Decimal USD,int LeadTime)
        {
            //insert or Update City Base Products Price in CityBasedprices Table
            DashboardDL.Ins.InsertCityBasedProductsPrice(Productid, CityId, SubCategoryId, INR, USD,LeadTime, Session["UserName"].ToString());

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProductId.Text != string.Empty)
                {
                    var ds = ProductDl.Ins.SelectAdminProductsByProductId(txtSearchProductId.Text);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (txtSearchProductId.Text != string.Empty)
                        {
                            txtProductId.Visible = true;
                            Session["ProductId"] = txtSearchProductId.Text;
                            txtProductId.Text = "Product ID: " + Session["ProductId"].ToString();
                            imgProduct.ImageUrl = "../ProductImages/Big/" + ds.Tables[0].Rows[0]["ProductImage"].ToString() + ".jpg";
                        }
                        txtSearchProductId.Visible = true;
                        txtSearchProductId.Text = "";
                        lblMsg.Visible = false;
                    }

                    else
                    {
                        Session["ProductId"] = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('ProductId does not exists');</script>", false);

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as", "<script language='javascript' type='text/javascript' >alert('Enter ProductId');</script>", false);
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