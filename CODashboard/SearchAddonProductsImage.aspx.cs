using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace CODashboard
{
    public partial class SearchAddonProductsImage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PermissionString"] != null)
                {
                    if (Session["PermissionString"].ToString().Length >= 31 &&
                       Session["PermissionString"].ToString().Substring(31 - 1, 1) == "1")
                    {
                        if (!IsPostBack)
                        {
                            GVProducts.Visible = true;
                            //bindaddonproduct();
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

        private void bindaddonproduct()
        {
            try
            {

                DataSet dsAddon = ProductDl.Ins.BindAddonProductbyId(txtSearchProduct.Text);
                if (dsAddon.Tables[0].Rows.Count > 0)
                {
                    GVProducts.DataSource = dsAddon.Tables[0];
                    GVProducts.DataBind();
                    GVProducts.Visible = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                                       "<script language='javascript' type='text/javascript' >alert('Please Enter Correct ProductId');</script>",
                                                                       false);
                    GVProducts.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }

        protected void btnSeachProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSearchProduct.Text != string.Empty)
                {

                    bindaddonproduct();
                }

                else
                {
                    GVProducts.Visible = false;
                    txtSearchProduct.Text = "";
                    ScriptManager.RegisterStartupScript(this, GetType(), "as",
                                                        "<script language='javascript' type='text/javascript' >alert('Enter ProductId');</script>",
                                                        false);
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