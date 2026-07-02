using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectDL;


namespace CODashboard
{
    public partial class Signin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                txtUserName.Attributes.Add("onkeydown", "javascript:if((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)){document.getElementById('" + LoginButton.ClientID + "').click();return false;}else return true;");
                txtPassword.Attributes.Add("onkeydown", "javascript:if((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)){document.getElementById('" + LoginButton.ClientID + "').click();return false;}else return true;");

                if (IsPostBack) return;
                Session.Abandon();
                Session.Clear();
            }
            catch (Exception ex)
            {
                Session["GagError"] = ex.Message + "<br>" + ex.StackTrace;
                Response.Redirect("ErrorMessage.aspx");
            }
        }
        protected void LoginButtonClick(object sender, EventArgs e)
        {
            try
            {
                var dsDashboardLogin = DashboardDL.Ins.DashboardUserLogin(txtUserName.Text, txtPassword.Text);
                if (dsDashboardLogin.Tables[0].Rows.Count >= 1 && dsDashboardLogin.Tables[0].Rows[0]["ActiveStatus"].ToString() != "InActive")
                {
                    Session["UserTypeId"] = dsDashboardLogin.Tables[0].Rows[0]["UserTypeId"].ToString();
                    Session["UserName"] = dsDashboardLogin.Tables[0].Rows[0]["UserName"].ToString();
                    Session["AdminName"] = dsDashboardLogin.Tables[0].Rows[0]["UserName"].ToString();
                    Session["UserType"] = dsDashboardLogin.Tables[0].Rows[0]["UserType"].ToString();
                    Session["PermissionString"] = dsDashboardLogin.Tables[0].Rows[0]["PermissionString"].ToString();
                    Session["Associate"] = dsDashboardLogin.Tables[0].Rows[0]["AssociateName"].ToString();
                    Session["AssociateId"] = dsDashboardLogin.Tables[0].Rows[0]["AssociateId"].ToString();

                    if (Session["UserType"].ToString() == "Vendor")
                    {
                        Response.Redirect("Vendor_Main.aspx", false);
                    }
                    else if (Session["UserType"].ToString() == "Admin User")
                    {
                        Response.Redirect("ManageProducts.aspx", false);
                    }
                    else if (Session["UserType"].ToString() == "SEO")
                    {
                        Response.Redirect("SEOManageProducts.aspx", false);
                    }

                    else if (Session["UserType"].ToString() == "BakeryWallet")
                    {

                        Response.Redirect("BakeryWallet.aspx", false);
                    }
                    else if (Session["UserType"].ToString() == "DeliveryPerson")
                    {

                        Response.Redirect("ManageDeliveryPerson.aspx", false);
                    }

                    else
                    {
                        Response.Redirect("Main.aspx", false);
                    }
                }
                else
                {
                    lblFailureText.Text = "Invalid Username or Password";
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